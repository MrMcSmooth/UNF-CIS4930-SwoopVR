using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    private bool flashlightFound = false;
    private bool puzzleStarted = false;
    private bool puzzleFinished = false;

    [Header("Puzzle Stuff")]
    [SerializeField] private Collider nextAreaTrigger;

    public void OnFlashlightPickedUp(SelectEnterEventArgs args)
    {
        if (flashlightFound)
            return;

        flashlightFound = true;

        DialogueManager.Instance.ClearObjective();

        DialogueManager.Instance.ShowDialogueThenObjective(
            "This thing looks kinda janky. Might need cranking often.",
            6f,
            "Press 'Right Trigger' to turn it on."
        );
    }

    public void BeginPowerPuzzle()
    {
        if (puzzleStarted || puzzleFinished)
            return;

        DialogueManager.Instance.ClearObjective();

        DialogueManager.Instance.ShowDialogueThenObjective(
            "Looks like the power is out and the doors locked. I need to get this thing running.",
            6f,
            "Restore power by activating all the lights by using 'GRIP' on the switchbox"
        );
    }

    public void CompletedPowerPuzzle()
    {
        if(puzzleFinished)
            return;

        puzzleFinished = true;

        nextAreaTrigger.enabled = true;

        DialogueManager.Instance.ClearObjective();

            DialogueManager.Instance.ShowDialogueThenObjective(
        "That did it. I should be able to get through now.",
        5f,
        "Proceed to the next area."
        );

    StartCoroutine(ClearObjectiveAfterDelay(10f));
    }

    private IEnumerator ClearObjectiveAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        DialogueManager.Instance.ClearObjective();
    }
    
}