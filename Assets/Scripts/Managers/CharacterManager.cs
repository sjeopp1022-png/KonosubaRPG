using UnityEngine;
using UnityEngine.UI;

/// <summary>스토리/튜토리얼의 좌우 캐릭터 이미지를 관리한다.</summary>
public class CharacterManager : Singleton<CharacterManager>
{
    [Header("캐릭터 이미지")]
    public Image leftCharacter;
    public Image rightCharacter;

    [Header("강조 설정")]
    [Range(0f, 1f)]
    public float dimAlpha = 0.4f;

    public void ShowLeft(Sprite sprite) => Show(leftCharacter, sprite);

    public void ShowRight(Sprite sprite) => Show(rightCharacter, sprite);

    public void HideAll()
    {
        SetVisible(leftCharacter, false);
        SetVisible(rightCharacter, false);
    }

    // 왼쪽 강조
    public void HighlightLeft() => Highlight(1f, dimAlpha);

    // 오른쪽 강조
    public void HighlightRight() => Highlight(dimAlpha, 1f);

    // 둘 다 강조 (나레이션용)
    public void HighlightBoth() => Highlight(1f, 1f);

    private void Show(Image image, Sprite sprite)
    {
        if (image == null)
            return;

        if (sprite == null)
        {
            SetVisible(image, false);
            return;
        }

        image.sprite = sprite;
        SetAlpha(image, 1f); // 이전에 어두워진 상태가 남지 않도록 초기화
        SetVisible(image, true);
    }

    private void Highlight(float leftAlpha, float rightAlpha)
    {
        if (IsVisible(leftCharacter))
            SetAlpha(leftCharacter, leftAlpha);

        if (IsVisible(rightCharacter))
            SetAlpha(rightCharacter, rightAlpha);
    }

    private static bool IsVisible(Image image) => image != null && image.gameObject.activeSelf;

    private static void SetVisible(Image image, bool visible)
    {
        if (image != null)
            image.gameObject.SetActive(visible);
    }

    private static void SetAlpha(Image image, float alpha)
    {
        Color c = image.color;
        c.a = alpha;
        image.color = c;
    }
}
