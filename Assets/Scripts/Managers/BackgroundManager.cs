using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>배경 이미지를 페이드로 전환한다.</summary>
public class BackgroundManager : Singleton<BackgroundManager>
{
    [Header("배경")]
    public Image backgroundImage;

    [Header("페이드")]
    public Image fadeImage;
    public float fadeTime = 0.4f;

    private Sprite targetBackground;
    private Coroutine fadeRoutine;

    protected override void OnInitialize()
    {
        if (backgroundImage != null)
            targetBackground = backgroundImage.sprite;
    }

    public void ChangeBackground(Sprite background)
    {
        if (background == null || background == targetBackground)
            return;

        targetBackground = background;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeBackground(background));
    }

    private IEnumerator FadeBackground(Sprite next)
    {
        // 전환 도중 새 요청이 와도 현재 알파에서 이어서 어두워진다.
        yield return Fade(GetFadeAlpha(), 1f);

        if (backgroundImage != null)
            backgroundImage.sprite = next;

        yield return Fade(1f, 0f);

        fadeRoutine = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            SetFadeAlpha(Mathf.Lerp(from, to, t / fadeTime));
            yield return null;
        }

        SetFadeAlpha(to);
    }

    private float GetFadeAlpha() => fadeImage != null ? fadeImage.color.a : 0f;

    private void SetFadeAlpha(float alpha)
    {
        if (fadeImage == null)
            return;

        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }
}
