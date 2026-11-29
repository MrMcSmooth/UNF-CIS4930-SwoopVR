using UnityEngine;

public class FlashlightToggle : MonoBehaviour
{
    [SerializeField] private GameObject equippedFlashlight;

    private bool flashlightOut = false;

    public void ToggleFlashlight()
    {
        if (!FlashlightInventory.Instance.hasFlashlight)
            return;

        flashlightOut = !flashlightOut;

        equippedFlashlight.SetActive(flashlightOut);
    }

    public void TestEquip()
    {
        equippedFlashlight.SetActive(true);
    }
}