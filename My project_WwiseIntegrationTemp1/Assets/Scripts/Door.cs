using UnityEngine; 
public class Door : MonoBehaviour, IInteractable
{
    public string requiredItem = "Key";

    public void Interact()
    {
        if (InventoryManager.Instance.UseItem(requiredItem))
        {
            Debug.Log("Door unlocked!");
            // Open the door
        }
        else
        {
            Debug.Log("You need a " + requiredItem);
        }
    }
}
