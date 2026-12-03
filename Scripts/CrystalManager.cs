using UnityEngine;
using TMPro;
using System.Collections;

public class CrystalManager : MonoBehaviour
{
    public static CrystalManager Instance;

    [Header("Crystal")]
    public int requiredCrystals = 5;
    public TMP_Text crystalText;

    [Header("Door")]
    public DoorLevelComplete door;

    [Header("Door Effects")]
    public GameObject doorParticles;

    [Header("Messages")]
    public TMP_Text messageText;
    public float messageTime = 3f;

    private int crystalsCollected = 0;

    public int CrystalsCollected => crystalsCollected;

    private void Awake()
    {
        Instance = this;

        crystalsCollected = 0;

        if (door != null)
            door.SetLocked(true);

        if (doorParticles != null)
            doorParticles.SetActive(false);

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        UpdateCrystalUI();
    }

    public void CollectCrystal()
    {
        crystalsCollected++;

        UpdateCrystalUI();

        if (door != null && crystalsCollected >= requiredCrystals)
        {
            UnlockDoor();
        }
    }

    private void UpdateCrystalUI()
    {
        if (crystalText != null)
        {
            crystalText.text =
                "Crystals: " +
                crystalsCollected +
                "/" +
                requiredCrystals;
        }
    }

    private void UnlockDoor()
    {
        Debug.Log(
            crystalsCollected + "/" + requiredCrystals +
            " - DOOR UNLOCKED!"
        );

        // Door unlock
        if (door != null)
            door.SetLocked(false);

        // Door particle ON
        if (doorParticles != null)
            doorParticles.SetActive(true);

        // Message
        StartCoroutine(ShowDoorMessage());
    }

    private IEnumerator ShowDoorMessage()
    {
        if (messageText == null)
            yield break;

        messageText.gameObject.SetActive(true);

        messageText.text = "DOOR UNLOCKED!\nGO THIS DIRECTION →";

        yield return new WaitForSeconds(messageTime);

        messageText.gameObject.SetActive(false);
    }
}