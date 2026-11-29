using UnityEngine;

public class StoryTrigger : MonoBehaviour
{
    [TextArea]
    public string dialogue;

    public float dialogueDuration = 4f;

    public string objective;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        if (!other.CompareTag("MainCamera"))
            return;

        triggered = true;

        DialogueManager.Instance.ClearObjective();

        DialogueManager.Instance.ShowDialogueThenObjective(
            dialogue,
            dialogueDuration,
            objective
        );
    }
}