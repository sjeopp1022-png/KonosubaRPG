using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    [Header("Loading Canvas")]
    public GameObject loadingCanvas;
    public Slider loadingSlider;
    public TMP_Text loadingText;

    [Header("Popup")]
    public GameObject popupPanel;

    protected override bool Persistent => true;

    protected override void OnInitialize() => ResetUI();

    public void ShowLoading()
    {
        if (loadingCanvas == null)
        {
            Debug.LogWarning("[UIManager] LoadingCanvas 가 연결되지 않았습니다.");
            return;
        }

        loadingCanvas.SetActive(true);
        SetLoadingProgress(0f);

        Canvas.ForceUpdateCanvases();
    }

    public void SetLoadingProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);

        if (loadingSlider != null)
            loadingSlider.value = progress;

        if (loadingText != null)
            loadingText.text = $"Loading... {(int)(progress * 100)}%";
    }

    public void HideLoading()
    {
        if (loadingCanvas != null)
            loadingCanvas.SetActive(false);
    }

    public void SetPopup(bool on)
    {
        if (popupPanel != null)
            popupPanel.SetActive(on);
    }

    public void ResetUI()
    {
        HideLoading();
        SetPopup(false);
    }
}
