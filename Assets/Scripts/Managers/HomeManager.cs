using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>게임을 시작하면 홈 스토리를 재생하고 길드로 이동한다.</summary>
public class HomeManager : MonoBehaviour
{
    [Header("패널")]
    public GameObject menuPanel;
    public GameObject storyPanel;
    public GameObject tutorialPanel;
    [SerializeField] private StorySystem story;

    private bool leaving;

    private void Start()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
        if (storyPanel != null)
            storyPanel.SetActive(true);

        if (story == null || !story.TryPlay(EndStory, "길드로 이동"))
        {
            Debug.LogWarning("홈 스토리를 재생할 수 없습니다. 대사와 대화창 연결을 확인하세요.", this);
            EndStory();
        }
    }

    public void EndStory() => OnClickGuild();
    public void EndTutorial() => OnClickGuild();

    public void OnClickGuild()
    {
        if (leaving)
            return;

        leaving = true;
        StartCoroutine(LoadGuild());
    }

    private IEnumerator LoadGuild()
    {
        // 스토리가 비어 있으면 홈 씬을 여는 로딩이 아직 진행 중일 수 있다.
        while (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
            yield return null;

        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene(SceneNames.Guild);
        else
            SceneManager.LoadScene(SceneNames.Guild);
    }
}
