using UnityEngine;
using System.Collections;

public class BatteryPuzzleManager : MonoBehaviour
{
    [Header("Ending")]
    [SerializeField] private GameObject blackScreen;

    private int batteriesPlaced = 0;
    private bool puzzleComplete = false;



    private void Start()
    {
        Debug.Log("PUZZLE MANAGER STARTED");

        StartCoroutine(PuzzleIntro());
    }

    public void BatteryRemoved()
    {
        if (puzzleComplete)
            return;

        batteriesPlaced = Mathf.Max(0, batteriesPlaced - 1);

        DialogueManager.Instance.SetObjective(
            $"Put away the battery packs [{batteriesPlaced}/4]"
        );
    }

    private IEnumerator PuzzleIntro()
    {
            DialogueManager.Instance.ShowDialogueThenObjective(
            "At least backup power is working...",
            3f,
            ""
        );

        yield return new WaitForSeconds(4f);

        DialogueManager.Instance.ShowDialogueThenObjective(
            "Is that a battery pack? Surely they aren't just laying around here.",
            5f,
            "Put away the battery packs [0/4]"
        );
    }

    public void BatteryPlaced()
    {
        if (puzzleComplete)
            return;

        batteriesPlaced++;

        DialogueManager.Instance.SetObjective(
            $"Put away the battery packs [{batteriesPlaced}/4]"
        );

        if (batteriesPlaced >= 4)
        {
            puzzleComplete = true;

            StartCoroutine(PuzzleComplete());
        }
    }

    private IEnumerator PuzzleComplete()
    {
        DialogueManager.Instance.ClearObjective();

        DialogueManager.Instance.ShowDialogueThenObjective(
            "Not so bad.",
            3f,
            ""
        );

        yield return new WaitForSeconds(5f);

        Loading.Instance.Show();

        DialogueManager.Instance.ClearDialogue();

        yield return new WaitForSeconds(2f);

        DialogueManager.Instance.SetDialogue("...");

        yield return new WaitForSeconds(2f);

        DialogueManager.Instance.SetDialogue("Ain't no wa-");
    }
}