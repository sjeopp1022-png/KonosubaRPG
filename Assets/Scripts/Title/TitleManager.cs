using UnityEngine;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [Header("이동할 씬")]
    public string nextSceneName = SceneNames.Home;

    [Header("버튼")]
    public Button touchToStartButton;
    public Button resetButton;

    [Header("초기화 확인 패널")]
    public GameObject resetConfirmPanel;
    public Button yesButton;
    public Button noButton;

    private void Start()
    {
        Bind(touchToStartButton, StartGame);
        Bind(resetButton, OpenResetPanel);
        Bind(yesButton, ResetData);
        Bind(noButton, CloseResetPanel);

        SetResetPanel(false);
    }

    private static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.AddListener(action);
    }

    private void StartGame()
    {
        EpisodeTransferData.Clear();
        Debug.Log($"{nextSceneName} 이동");

        // BGM 정지는 SceneLoader 가 로딩 시작 시 처리한다.
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene(nextSceneName);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName); // Title 씬 단독 테스트용
    }

    private void OpenResetPanel() => SetResetPanel(true);

    private void CloseResetPanel() => SetResetPanel(false);

    private void SetResetPanel(bool active)
    {
        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(active);
    }

    private void ResetData()
    {
        Debug.Log("데이터 초기화");

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.ClearAll();
        }
        else
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }

        EpisodeTransferData.Clear();

        SetResetPanel(false);
    }
}
