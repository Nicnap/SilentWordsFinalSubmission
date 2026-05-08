using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;
using System.Collections;

public class CutsceneManager : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement; // assign PlayerMovement
    public PlayerCam playerCam;           // assign PlayerCam
    public DialogueRunner dialogueRunner; // assign DialogueRunner

    [Header("First Cutscene Node")]
    public string firstNode = "scene1";

    private bool triggered = false;

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (triggered) return;
        if (scene.name != "GamePlay") return;

        int slot = SaveSystem.slotToLoad;

        // Trigger cutscene only if new slot or New Game
        if (!PlayerPrefs.HasKey($"Slot_{slot}_Exists") || slot == -1)
        {
            triggered = true;
            StartCoroutine(RunCutscene());
        }
    }

    IEnumerator RunCutscene()
    {
        // Freeze player & camera
        if (playerMovement != null) playerMovement.SetMovementEnabled(false);
        if (playerCam != null) playerCam.enabled = false;

        // Unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        yield return null; // wait one frame to ensure DialogueRunner is active

        // Start dialogue
        dialogueRunner.StartDialogue(firstNode);

        // Listen for dialogue completion
        dialogueRunner.onDialogueComplete.AddListener(() =>
        {
            // Mark slot as used if new game
            if (SaveSystem.slotToLoad == -1) SaveSystem.slotToLoad = 0;
            PlayerPrefs.SetInt($"Slot_{SaveSystem.slotToLoad}_Exists", 1);
            PlayerPrefs.Save();

            // Unfreeze player & camera
            if (playerMovement != null) playerMovement.SetMovementEnabled(true);
            if (playerCam != null) playerCam.enabled = true;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // Remove listener to prevent duplicates
            dialogueRunner.onDialogueComplete.RemoveAllListeners();
        });
    }
}
