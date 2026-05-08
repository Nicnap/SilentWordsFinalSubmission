using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button slot1Button;
    public Button slot2Button;
    public Button slot3Button;

    void Start()
    {
        slot1Button.interactable = PlayerPrefs.HasKey("S1_Exists");
        slot2Button.interactable = PlayerPrefs.HasKey("S2_Exists");
        slot3Button.interactable = PlayerPrefs.HasKey("S3_Exists");
    }

    public void NewGame()
    {
        SaveSystem.ActiveSlot = -1;
        SceneManager.LoadScene("GamePlay");
    }

    public void LoadSlot(int slot)
    {
        SaveSystem.ActiveSlot = slot;
        SceneManager.LoadScene("GamePlay");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
