using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    [Tooltip("Assign the UI Image (full screen black overlay)")]
    public Image blackOverlay;

    [Tooltip("How long it takes to fade in (seconds)")]
    public float fadeDuration = 2f;

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        Color c = blackOverlay.color;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
            blackOverlay.color = c;
            yield return null;
        }

        
        c.a = 0f;
        blackOverlay.color = c;
    }
}
