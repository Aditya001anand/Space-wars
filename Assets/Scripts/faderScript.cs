using UnityEngine;
using UnityEngine.UI;

public class faderScript : MonoBehaviour
{
    public CanvasGroup skipGroup;
    public float fadeDuration = 1f;
    public float delay = 3f;

    void Start()
    {
        StartCoroutine(FadeInSkipButton());
    }

    System.Collections.IEnumerator FadeInSkipButton()
    {
        yield return new WaitForSeconds(delay);

        skipGroup.interactable = true;
        skipGroup.blocksRaycasts = true;

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            skipGroup.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            yield return null;
        }

        skipGroup.alpha = 1;
    }
}
