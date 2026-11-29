using UnityEngine;
using System.Collections;

public class MonsterSceneIntro : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(IntroSequence());
    }

    private IEnumerator IntroSequence()
    {
        yield return new WaitForSeconds(1f);

        DialogueManager.Instance.ShowDialogueThenObjective(
            "What is that?",
            3f,
            ""
        );

        yield return new WaitForSeconds(4f);

        DialogueManager.Instance.ShowDialogueThenObjective(
            "Whatever that thing is, it doesn't seem to like the light. Works for me.",
            5f,
            "Find a way out."
        );
    }
}