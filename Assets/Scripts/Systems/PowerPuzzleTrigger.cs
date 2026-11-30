using UnityEngine;

public class PowerPuzzleTrigger : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialManager.BeginPowerPuzzle();
        }
    }
}
