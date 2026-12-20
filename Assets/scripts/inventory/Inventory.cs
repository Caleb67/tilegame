using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class Inventory {

    [field: SerializeField]
    public uint capacityUnits {
        get; set;
    }

    [field: SerializeField]
    public uint occupiedUnits {
        get; private set;
    }
    public List<Item> contents = new();

    public bool CanFit(uint units) {
        return
        this.occupiedUnits + units
                <=
        this.capacityUnits;
    }

    public bool CanFit(Item item) {
        var definition = GlobalItemInfo.s_instance.itemDefinitions[item.id];

        var totalUnits = definition.sizeUnits * item.count;
        return CanFit(totalUnits);
    }

    public bool TryPut(Item item) {
        var definition = GlobalItemInfo.s_instance.itemDefinitions[item.id];

        var totalUnits = definition.sizeUnits * item.count;

        if (!CanFit(totalUnits)) return false;

        AddItem(item);
        this.occupiedUnits += totalUnits;

        return true;
    }

    public bool TryTake(Item item) {
        var definition = GlobalItemInfo.s_instance.itemDefinitions[item.id];

        var idx = this.contents.FindIndex(it => it.id == item.id);
        if (idx == -1) return false;

        var storedItem = this.contents[idx];

        if (item.count > storedItem.count) return false;

        this.occupiedUnits -= item.count * definition.sizeUnits;
        storedItem.count -= item.count;

        if (storedItem.count == 0) this.contents.RemoveAt(idx);
        else this.contents[idx] = storedItem;

        return true;
    }

    public bool Has(int itemId)
        => this.contents.Any(
            it => it.id == itemId
        );

    private void AddItem(Item item) {
        var idx = this.contents.FindIndex(it => it.id == item.id);
        if (idx == -1) {
            this.contents.Add(new Item { id = item.id, count = 0 });
            idx = this.contents.Count - 1;
        }
        var storedItem = this.contents[idx];
        storedItem.count += item.count;
        this.contents[idx] = storedItem;
    }

    public Inventory Clone() {
        var newInventory = new Inventory {
            capacityUnits = this.capacityUnits,
            occupiedUnits = this.occupiedUnits,
            contents = new List<Item>(this.contents)
        };
        return newInventory;
    }

    public void ReplaceWith(Inventory other) {
        this.contents = other.contents;
        this.capacityUnits = other.capacityUnits;
        this.occupiedUnits = other.occupiedUnits;
    }

    public (NetworkInventoryData metadata, Item[] contents) AsNetworkSerializable() {
        var metadata = new NetworkInventoryData {
            capacityUnits = this.capacityUnits,
            occupiedUnits = this.occupiedUnits
        };
        return (metadata, this.contents.ToArray());
    }

    public static Inventory FromNetworkSerializable(NetworkInventoryData metadata, Item[] contents) {
        return new Inventory {
            capacityUnits = metadata.capacityUnits,
            occupiedUnits = metadata.occupiedUnits,
            contents = contents.ToList()
        };
    }

    public override bool Equals(object obj) {
        if (obj is null) return false;
        if (obj is not Inventory other) return false;

        return other.capacityUnits == this.capacityUnits
            && other.occupiedUnits == this.occupiedUnits
            && other.contents.SequenceEqual(this.contents);
    }

    public override int GetHashCode() {
        return (
            this.capacityUnits,
            this.occupiedUnits,
            this.contents
        ).GetHashCode();
    }
}
