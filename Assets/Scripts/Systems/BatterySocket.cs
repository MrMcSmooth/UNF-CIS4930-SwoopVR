using UnityEngine;

public class BatterySocket : MonoBehaviour
{
    [SerializeField] private BatteryPuzzleManager puzzleManager;

    private bool occupied = false;

    public void BatteryInserted()
    {
        if (occupied)
            return;

        occupied = true;

        puzzleManager.BatteryPlaced();

        Debug.Log("Battery inserted into " + gameObject.name);
    }

    public void BatteryRemoved()
    {
        if (!occupied)
            return;

        occupied = false;

        puzzleManager.BatteryRemoved();

        Debug.Log("Battery removed from " + gameObject.name);
    }
}
