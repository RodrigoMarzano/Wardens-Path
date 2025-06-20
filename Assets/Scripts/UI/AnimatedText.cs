using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AnimatedText : MonoBehaviour
{
    public Color highlightColor = Color.yellow;
    public int sizeIncrease = 10;
    public float animationDuration = 0.3f;

    private Text uiText;
    private int originalFontSize;
    private Color originalColor;

    void Awake()
    {
        uiText = GetComponent<Text>();
        originalFontSize = uiText.fontSize;
        originalColor = uiText.color;
    }

    public void Animate()
    {
        StopAllCoroutines();
        StartCoroutine(FontSizeEffect());
    }

    IEnumerator FontSizeEffect()
    {
        float t = 0f;
        int targetSize = originalFontSize + sizeIncrease;

        uiText.color = highlightColor;

        while (t < animationDuration)
        {
            uiText.fontSize = (int)Mathf.Lerp(originalFontSize, targetSize, t / animationDuration);
            t += Time.deltaTime;
            yield return null;
        }

        uiText.fontSize = targetSize;

        t = 0f;
        while (t < animationDuration)
        {
            uiText.fontSize = (int)Mathf.Lerp(targetSize, originalFontSize, t / animationDuration);
            uiText.color = Color.Lerp(highlightColor, originalColor, t / animationDuration);
            t += Time.deltaTime;
            yield return null;
        }

        uiText.fontSize = originalFontSize;
        uiText.color = originalColor;
    }
}
