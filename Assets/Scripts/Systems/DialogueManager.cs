using TMPro;
using UnityEngine;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    public TMP_Text dialogueText;
    public TMP_Text objectiveText;

    private Coroutine currentDialogue;

    [Header("Screen Effects")]
    [SerializeField] private GameObject blackScreen;

    public void SetBlackScreen(bool active)
    {
        if (blackScreen != null)
            blackScreen.SetActive(active);
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
{
    if (dialogueText == null)
    {
        GameObject obj = GameObject.Find("DialogueText");

        if (obj != null)
            dialogueText = obj.GetComponent<TMP_Text>();
    }

    if (objectiveText == null)
    {
        GameObject obj = GameObject.Find("ObjectiveText");

        if (obj != null)
            objectiveText = obj.GetComponent<TMP_Text>();
    }
}

    public void SetObjective(string objective)
    {
        if (string.IsNullOrEmpty(objective))
        {
            objectiveText.text = "";
            return;
        }

        objectiveText.text = "OBJECTIVE:\n" + objective;
    }

    public void SetDialogue(string dialogue)
    {
        StopCurrentDialogue();

        dialogueText.text = dialogue;
    }

    public void ClearDialogue()
    {
        StopCurrentDialogue();

        dialogueText.text = "";
    }

    public void ShowDialogueThenObjective(
        string dialogue,
        float duration,
        string objective)
    {
        StopCurrentDialogue();

        currentDialogue =
            StartCoroutine(DialogueThenObjectiveRoutine(
                dialogue,
                duration,
                objective));
    }

    private IEnumerator DialogueThenObjectiveRoutine(
        string dialogue,
        float duration,
        string objective)
    {
        dialogueText.text = dialogue;

        yield return new WaitForSeconds(duration);

        dialogueText.text = "";

        SetObjective(objective);

        currentDialogue = null;
    }

    public void ClearObjective()
    {
        objectiveText.text = "";
    }

    private void StopCurrentDialogue()
    {
        if (currentDialogue != null)
        {
            StopCoroutine(currentDialogue);

            currentDialogue = null;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}