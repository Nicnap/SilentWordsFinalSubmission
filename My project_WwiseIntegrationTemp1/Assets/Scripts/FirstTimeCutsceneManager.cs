using UnityEngine;
using Yarn.Unity;

public class FirstTimeCutsceneManager : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public PlayerMovement playerMovement; 
    public string firstCutsceneNode = "scene1";

    private bool cutscenePlayed = false;

    void Start()
    {
        // Only trigger first cutscene for new game
        if (!PlayerPrefs.HasKey("FirstGamePlayed"))
        {
            TriggerCutscene();
        }
    }

    void TriggerCutscene()
    {
        cutscenePlayed = true;

        // Freeze player
        if (playerMovement != null)
            playerMovement.SetMovementEnabled(false);

        // Unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Start dialogue
        dialogueRunner.StartDialogue(firstCutsceneNode);

        dialogueRunner.onDialogueComplete.AddListener(() =>
        {
            if (playerMovement != null)
                playerMovement.SetMovementEnabled(true);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            PlayerPrefs.SetInt("FirstGamePlayed", 1);
            PlayerPrefs.Save();

            dialogueRunner.onDialogueComplete.RemoveAllListeners();
        });
    }
}
