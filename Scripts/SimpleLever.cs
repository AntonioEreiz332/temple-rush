using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class SimpleLever : MonoBehaviour
{
    public TMP_Text messageText;
    public GameObject fImage;
    public AudioSource soundEffect;

    public string message = "Press E to use the lever";
    public string activatedMessage = "Lever Activated!";

    public float fadeDuration = 1f;

    private bool playerNear = false;
    private bool used = false;

    void Start()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);

        if (fImage != null)
            fImage.SetActive(false);
    }

    void Update()
    {
        if (playerNear && !used && Keyboard.current.eKey.wasPressedThisFrame)
        {
            used = true;

            if (messageText != null)
            {
                messageText.text = activatedMessage;
                messageText.gameObject.SetActive(true);
            }

            if (fImage != null)
                fImage.SetActive(false);

            if (soundEffect != null)
                soundEffect.Play();

            StartCoroutine(FadeText());
        }
    }

    IEnumerator FadeText()
    {
        yield return new WaitForSeconds(1f);

        Color color = messageText.color;
        float startAlpha = color.a;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            color.a = Mathf.Lerp(startAlpha, 0f, timer / fadeDuration);
            messageText.color = color;

            yield return null;
        }

        color.a = 0f;
        messageText.color = color;
        messageText.gameObject.SetActive(false);

        // Reset alpha for future use
        color.a = 1f;
        messageText.color = color;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !used)
        {
            playerNear = true;

            if (messageText != null)
            {
                messageText.text = message;
                messageText.gameObject.SetActive(true);
            }

            if (fImage != null)
                fImage.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;

            if (!used)
            {
                if (messageText != null)
                    messageText.gameObject.SetActive(false);

                if (fImage != null)
                    fImage.SetActive(false);
            }
        }
    }
}