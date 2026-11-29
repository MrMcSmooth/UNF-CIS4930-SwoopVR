using UnityEngine;
using System.Collections;

public class IntroSequence : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(IntroFlow());
    }

    private IEnumerator IntroFlow()
    {
        // intro dialogue
        DialogueManager.Instance.ShowDialogueThenObjective(
            "Up and at em. Need to stretch my legs.",
            5f,
            "Move around using the left joystick."
        );

        // 5s dialogue
        // 8s objective
        yield return new WaitForSeconds(13f);

        DialogueManager.Instance.ClearObjective();

        // flashlight sequence
        DialogueManager.Instance.ShowDialogueThenObjective(
            "A bit dark in here, innit?",
            5f,
            "Find the flashlight."
        );
    }
}