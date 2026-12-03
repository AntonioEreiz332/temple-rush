using UnityEngine;
using TMPro;

public class CrystalCollect : MonoBehaviour
{
    public int scoreValue = 10;
    public AudioClip collectSound;
    public TMP_Text scoreText;

    [Header("Collect Animation")]
    public float animationTime = 0.5f;
    public float scaleMultiplier = 1.5f;

    private bool collected = false;

    private static int score = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;

        collected = true;

        // SCORE
        score += scoreValue;

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }

        // CRYSTAL COUNT
        if (CrystalManager.Instance != null)
        {
            CrystalManager.Instance.CollectCrystal();
        }

        // SOUND
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(
                collectSound,
                transform.position
            );
        }

        // ANIMATION
        StartCoroutine(CollectAnimation());
    }

    private System.Collections.IEnumerator CollectAnimation()
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = startScale * scaleMultiplier;

        float timer = 0f;

        // Scale Up
        while (timer < animationTime / 2f)
        {
            timer += Time.deltaTime;

            float t = timer / (animationTime / 2f);

            transform.localScale = Vector3.Lerp(
                startScale,
                targetScale,
                t
            );

            transform.Rotate(
                0f,
                360f * Time.deltaTime,
                0f
            );

            yield return null;
        }

        timer = 0f;

        // Scale Down
        while (timer < animationTime / 2f)
        {
            timer += Time.deltaTime;

            float t = timer / (animationTime / 2f);

            transform.localScale = Vector3.Lerp(
                targetScale,
                Vector3.zero,
                t
            );

            transform.Rotate(
                0f,
                360f * Time.deltaTime,
                0f
            );

            yield return null;
        }

        Destroy(gameObject);
    }
}