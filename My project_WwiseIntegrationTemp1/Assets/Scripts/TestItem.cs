using UnityEngine;

public class TestItem : MonoBehaviour, IInteractable
{
    public string itemName = "Item";

    public void Interact()
    {
        InventoryItem item = new InventoryItem(itemName);
        InventoryManager.Instance.AddItem(item);

        Destroy(gameObject);
    }
}
