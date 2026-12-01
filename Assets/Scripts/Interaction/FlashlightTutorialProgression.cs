using UnityEngine;

public class FlashlightTutorialProgression : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private FlashlightBattery battery;

    private bool lightTurnedOn = false;
    private bool batteryDied = false;
    private bool batteryRecharged = false;

    private void Update()
    {
        // First light activation
        if (!lightTurnedOn && targetLight.enabled)
        {
            lightTurnedOn = true;

            DialogueManager.Instance.ClearObjective();

            DialogueManager.Instance.ShowDialogueThenObjective(
                "Let there be light.",
                3f,
                ""
            );
        }

        // First battery death
        if (!batteryDied && battery.GetBatteryLife() <= 0f)
        {
            batteryDied = true;

            DialogueManager.Instance.ClearObjective();

            DialogueManager.Instance.ShowDialogueThenObjective(
                "Dumb thing barely lasted ten seconds.",
                4f,
                "Using the left controller, crank the flashlight by using 'GRIP' and rotate the flashlight handle."
            );
        }

        // First recharge to 50%
        if (
            batteryDied &&
            !batteryRecharged &&
            battery.GetBatteryLife() >= (battery.GetMaxBatteryLife() * 0.5f)
        )
        {
            batteryRecharged = true;

            DialogueManager.Instance.ClearObjective();

            DialogueManager.Instance.ShowDialogueThenObjective(
                "Nice. Let's explore.",
                3f,
                ""
            );
        }
    }
}
