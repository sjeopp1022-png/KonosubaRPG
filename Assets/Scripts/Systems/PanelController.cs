using UnityEngine;

/// <summary>버튼 OnClick 에 연결해서 패널을 열고 닫는 범용 컨트롤러.</summary>
public class PanelController : MonoBehaviour
{
    public GameObject targetPanel;

    public void OpenPanel() => SetPanel(true);

    public void ClosePanel() => SetPanel(false);

    public void TogglePanel()
    {
        if (targetPanel != null)
            SetPanel(!targetPanel.activeSelf);
    }

    private void SetPanel(bool active)
    {
        if (targetPanel != null)
            targetPanel.SetActive(active);
    }
}
