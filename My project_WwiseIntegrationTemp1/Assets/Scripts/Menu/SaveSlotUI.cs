using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SaveSlotUI : MonoBehaviour
{
    public int slotNumber;

    public Button loadButton;
    public TextMeshProUGUI timestampText;
    public Image overlayImage;

    void Start()
    {
        RefreshSlot();
    }

    public void RefreshSlot()
    {
        if (!PlayerPrefs.HasKey($"Slot_{slotNumber}_Exists"))
        {
            timestampText.text = "Empty";
            loadButton.interactable = false;
            overlayImage.color = new Color(0, 0, 0, 0.5f);
            return;
        }

        loadButton.interactable = true;

        timestampText.text = PlayerPrefs.GetString($"Slot_{slotNumber}_DisplayTime");

        float r = PlayerPrefs.GetFloat($"Slot_{slotNumber}_ColorR");
        float g = PlayerPrefs.GetFloat($"Slot_{slotNumber}_ColorG");
        float b = PlayerPrefs.GetFloat($"Slot_{slotNumber}_ColorB");

        overlayImage.color = new Color(r, g, b, 0.5f);
    }
}
