using UnityEngine;
using Yarn.Unity;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public PlayerMovement playerMovement;
    public PlayerInteract playerInteract;



    [Header("Player")]
    public PlayerCam playerCam;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void StartDialogue(DialogueRunner runner, string nodeName)
    {
        FreezePlayer(true);

        runner.onDialogueComplete.RemoveAllListeners();
        runner.onDialogueComplete.AddListener(() =>
        {
            FreezePlayer(false);
        });

        runner.StartDialogue(nodeName);
    }

void FreezePlayer(bool freeze)
{
    if (playerCam != null)
        playerCam.enabled = !freeze;

    if (playerMovement != null)
        playerMovement.SetMovementEnabled(!freeze);

    if (playerInteract != null)
        playerInteract.enabled = !freeze;

    Cursor.lockState = freeze ? CursorLockMode.None : CursorLockMode.Locked;
    Cursor.visible = freeze;
}


}
