
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TickManager : MonoBehaviour {
    [SerializeField] Grid grid;

    [SerializeField] List<TileBehaviour> behavioursToTick;
    [Header("Random Ticks")]
    [SerializeField] int timeBetweenRandomTicksMS;

    static TickManager _s_instance;
    public static TickManager s_instance {
        get {
            if (_s_instance == null) {
                _s_instance = FindAnyObjectByType<TickManager>();
            }
            return _s_instance;
        }
    }

    void Awake() {
        StartTileBehaviours();
        StartRandomlyTicking();
    }

    void StartTileBehaviours() {
        foreach (var behaviour in this.behavioursToTick) {
            StartCoroutine(behaviour.Ticker());
        }
    }

    void StartRandomlyTicking() => StartCoroutine(RandomlyTick());

    public void CleanTickers() {
        foreach (var behaviour in this.behavioursToTick) {
            StopCoroutine(behaviour.Ticker());
            behaviour.QuitTicking();
        }
    }

    IEnumerator RandomlyTick() {
        while (true) {
            yield return new WaitForSeconds(
                (float)TimeSpan.FromMilliseconds(this.timeBetweenRandomTicksMS)
                                .TotalSeconds
            );
            PerformRandomTick();
        }
    }

    System.Random random = new();
    void PerformRandomTick() {
        var chunks = ServerChunkManager.s_instance.GetLoadedChunks();

        var next = chunks.OrderBy(c => this.random.NextDouble())
            .FirstOrDefault(c => c.canPerformBehaviours);

        if (next == null) return;
        if (!next.canPerformBehaviours) return;
        else RandomlyTick(next);
    }

    void RandomlyTick(Chunk chunk) {
        var x = this.random.Next(0, 8);
        var y = this.random.Next(0, 8);
        var pos = new Chunk.TileChunkPos(x, y);
        _RandomlyTick(chunk, pos, isBackground: true);
        _RandomlyTick(chunk, pos, isBackground: false);
    }
    void _RandomlyTick(Chunk chunk, Chunk.TileChunkPos posInChunk, bool isBackground) {
        var tile = chunk.GetTile(posInChunk, isBackground);

        TileBehaviour.PerformOnRandomlyTick(
            new TileLocation(
                chunk,
                posInChunk,
                (Vector2Int)posInChunk.ToVector() + (chunk.position * Chunk.CHUNK_SIZE),
                isBackground
            ),
            tile
        );
    }
}