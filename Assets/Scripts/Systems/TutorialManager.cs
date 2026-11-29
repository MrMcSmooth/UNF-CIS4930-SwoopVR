using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TutorialManager : MonoBehaviour
{
    private bool flashlightFound = false;

    public void OnFlashlightPickedUp(SelectEnterEventArgs args)
    {
        if (flashlightFound)
            return;

        flashlightFound = true;

        DialogueManager.Instance.ClearObjective();

        DialogueManager.Instance.ShowDialogueThenObjective(
            "This thing looks kinda janky. Might need cranking often.",
            6f,
            "Press '[FILL THIS IN, MICHAEL]' to turn it on."
        );
    }
}