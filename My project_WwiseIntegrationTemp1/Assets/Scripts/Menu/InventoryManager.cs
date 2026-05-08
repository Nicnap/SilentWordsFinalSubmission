using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<InventoryItem> items = new List<InventoryItem>();

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject); // Optional
    }

    public void AddItem(InventoryItem newItem)
    {
        InventoryItem existing = items.Find(i => i.itemName == newItem.itemName);
        if (existing != null)
        {
            existing.quantity += newItem.quantity;
        }
        else
        {
            items.Add(newItem);
        }

        Debug.Log("Added " + newItem.itemName + " to inventory");
    }

    public bool UseItem(string itemName)
    {
        InventoryItem item = items.Find(i => i.itemName == itemName);
        if (item != null && item.quantity > 0)
        {
            item.quantity--;

            if (item.quantity <= 0)
                items.Remove(item);

            Debug.Log("Used " + itemName);
            return true;
        }

        Debug.Log("No " + itemName + " in inventory!");
        return false;
    }

    public bool HasItem(string itemName)
    {
        InventoryItem item = items.Find(i => i.itemName == itemName);
        return item != null && item.quantity > 0;
    }
}
