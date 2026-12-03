using UnityEngine;
using JUTPS.InteractionSystem.Interactables;
using JUTPS.InteractionSystem;

public class CrystalDoor : MonoBehaviour
{
    [Min(0)]
    public int requiredCrystals = 3;

    public JUSimpleDoor doorToOpen;

    public void TryOpenDoor()
    {
        if (CrystalManager.Instance == null)
        {
            Debug.LogError("CrystalManager was not found in this scene.");
            return;
        }

        int collectedCrystals = CrystalManager.Instance.CrystalsCollected;

        if (collectedCrystals < requiredCrystals)
        {
            Debug.Log(
                "Not enough crystals: " +
                collectedCrystals + "/" + requiredCrystals
            );

            return;
        }

        if (doorToOpen == null)
        {
            Debug.LogError("Door To Open is not assigned.");
            return;
        }

        doorToOpen.OpenDoor();
    }
}
