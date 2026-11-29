using UnityEngine;

public class FlashlightInventory : MonoBehaviour
{
    public static FlashlightInventory Instance;

    public bool hasFlashlight = false;

    private void Awake()
    {
        Instance = this;
    }

    public void PickUpFlashlight()
    {
        hasFlashlight = true;
    }
}