using UnityEngine;
using Yarn.Unity;

public class NPCDialogue : MonoBehaviour, IInteractable
{
    [Header("Yarn")]
    public DialogueRunner dialogueRunner;
    public string startNode = "Start";

    bool hasSpoken = false;

    public void Interact()
    {
        if (hasSpoken) return;

        hasSpoken = true;

        DialogueManager.Instance.StartDialogue(dialogueRunner, startNode);
    }
}
