using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject settingsMenu;
    public GameObject inventoryMenu;
    public SaveSystem saveSystem;

    private bool settingsOpen = false;
    private bool inventoryOpen = false;

    void Start()
    {
        CloseAllMenus();
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (inventoryOpen)
            {
                ToggleInventory(false);
                return;
            }
            ToggleSettings(!settingsOpen);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!inventoryOpen && settingsOpen)
                ToggleSettings(false);
            ToggleInventory(!inventoryOpen);
        }
    }

    void ToggleSettings(bool open)
    {
        settingsOpen = open;
        settingsMenu.SetActive(open);
        UpdateGameState();
    }

    void ToggleInventory(bool open)
    {
        inventoryOpen = open;
        inventoryMenu.SetActive(open);
        UpdateGameState();
    }

    void CloseAllMenus()
    {
        settingsOpen = false;
        inventoryOpen = false;
        settingsMenu.SetActive(false);
        inventoryMenu.SetActive(false);
        UpdateGameState();
    }

    void UpdateGameState()
    {
        bool menuOpen = settingsOpen || inventoryOpen;
        Time.timeScale = menuOpen ? 0f : 1f;
        Cursor.lockState = menuOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = menuOpen;
    }

    // =================== BUTTON FUNCTIONS ===================
    public void SaveSlot1() => saveSystem.SaveSlot(1);
    public void SaveSlot2() => saveSystem.SaveSlot(2);
    public void SaveSlot3() => saveSystem.SaveSlot(3);

    public void LoadSlot1() => SaveSystem.LoadFromMainMenu(1);
    public void LoadSlot2() => SaveSystem.LoadFromMainMenu(2);
    public void LoadSlot3() => SaveSystem.LoadFromMainMenu(3);

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Main Menu");
    }
}
