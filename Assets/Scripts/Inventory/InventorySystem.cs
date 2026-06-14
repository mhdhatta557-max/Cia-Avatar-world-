using UnityEngine;
using System.Collections.Generic;

public class InventorySystem : MonoBehaviour {
    public static InventorySystem Instance { get; private set; }

    private List<Item> inventory = new List<Item>();
    private int gold = 0;

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    public void AddItem(Item item) {
        inventory.Add(item);
    }

    public void AddGold(int amount) {
        gold += amount;
    }

    public int GetGold() => gold;
}

[System.Serializable]
public class Item {
    public string itemId;
    public string itemName;
}
