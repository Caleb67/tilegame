
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class ClimateDisplay : VisualElement {
    [UxmlAttribute("padding")]
    public float padding = 4f;

    [UxmlAttribute("image-resolution")]
    public uint imageResolution;

    public ClimateDisplay() {
        this.generateVisualContent += MakeDisplay;
    }

    void MakeDisplay(MeshGenerationContext ctx) {
        var height = this.resolvedStyle.height;
        var width = this.resolvedStyle.width;

        height -= this.padding * 2;
        width -= this.padding * 2;

        var size = Mathf.Min(width, height);

        if (size < 0) return;

        var halfWidth = width / 2;
        var halfSize = size / 2;
        var center = this.padding + halfWidth;
        var originOffsetX = center - halfSize;

        var origin = new Vector2(
            x: originOffsetX,
            y: 0 + this.padding
        );

        var xAxisEnd = new Vector2(
            x: origin.x + size,
            y: origin.y
        );

        var yAxisEnd = new Vector2(
            x: origin.x,
            y: origin.y + size
        );

        var painter = ctx.painter2D;

        DrawAxes(painter, origin, xAxisEnd, yAxisEnd);
    }

    void DrawAxes(Painter2D painter, Vector2 origin, Vector2 xAxisEnd, Vector2 yAxisEnd) {
        painter.strokeColor = Color.white;
        painter.lineJoin = LineJoin.Miter;
        painter.lineCap = LineCap.Butt;
        painter.lineWidth = 5.0f;

        painter.BeginPath();

        painter.MoveTo(xAxisEnd);
        painter.LineTo(origin);
        painter.LineTo(yAxisEnd);

        painter.Stroke();
    }

    public Image GetDisplay() => this.Q<Image>("display");

    public async Task Update(BiomesByVariant info) {
        var size = this.imageResolution;

        var biomes = info.biomes.ToList();
        if (biomes.Count == 0) {
            GetDisplay().image = null;
        }

        await Awaitable.BackgroundThreadAsync();


        Color[,] pixelData = new Color[size, size];

        foreach (var (_, x, y) in pixelData.MDWithIndices()) {
            var color = GetClosest(
                new Vector2(x, y) / size,
                biomes
            );
            pixelData[size - 1 - y, x] = color;
        }

        await Awaitable.MainThreadAsync();

        var texture = new Texture2D((int)size, (int)size);
        texture.filterMode = FilterMode.Point;

        var pixelsFlat = pixelData.Cast<Color>().ToArray();
        texture.SetPixels(pixelsFlat);
        texture.Apply();
        var display = GetDisplay();
        display.image = texture;
    }

    Color GetClosest(Vector2 position, List<BiomeDefinition> biomes) {
        var lowest = biomes.FirstOrDefault();
        var lowestDistance = Vector2.Distance(
            new Vector2(lowest.temperature, lowest.humidity),
            position
        );

        foreach (var biome in biomes) {
            var chartPos = new Vector2(biome.temperature, biome.humidity);
            var distance = Vector2.Distance(position, chartPos);
            if (distance < lowestDistance) {
                lowestDistance = distance;
                lowest = biome;
            }
        }

        return lowest.color;
    }
}