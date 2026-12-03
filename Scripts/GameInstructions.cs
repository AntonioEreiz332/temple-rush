using UnityEngine;
using TMPro;
using System.Collections;

public class GameInstructions : MonoBehaviour
{

    public TMP_Text text;

    [TextArea]
    public string[] messages =
    {
        "Collect 5 Crystals",
        "Find The Door",
        "Press F To Open The Door"
    };

    public float showTime = 3f;
    public float fadeTime = 1f;

    private void Start()
    {
        StartCoroutine(ShowMessages());
    }

    IEnumerator ShowMessages()
    {
        foreach (string message in messages)
        {
            text.text = message;

            // Fade In
            Color c = text.color;

            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                c.a = t / fadeTime;
                text.color = c;
                yield return null;
            }

            c.a = 1;
            text.color = c;

            // Wait
            yield return new WaitForSeconds(showTime);

            // Fade Out
            for (float t = fadeTime; t > 0; t -= Time.deltaTime)
            {
                c.a = t / fadeTime;
                text.color = c;
                yield return null;
            }

            c.a = 0;
            text.color = c;

            // 1 second before next
            yield return new WaitForSeconds(1f);
        }
    }
}