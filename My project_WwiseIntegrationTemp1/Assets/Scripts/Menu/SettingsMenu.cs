using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    [Header("Save System")]
    public SaveSystem saveSystem;

    public void SaveSlot1() => saveSystem.SaveSlot(1);
    public void SaveSlot2() => saveSystem.SaveSlot(2);
    public void SaveSlot3() => saveSystem.SaveSlot(3);
}
