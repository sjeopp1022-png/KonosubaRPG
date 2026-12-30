using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>홈 씬의 스토리, 튜토리얼, 메뉴 패널을 전환한다.</summary>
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
        SetPanels(showStory: true, showTutorial: false);
        if (story != null)
            story.StartStory();
        else
            EndStory();
    }

    public void EndStory()
    {
        SetPanels(showStory: false, showTutorial: true);

        if (TutorialSystem.Instance != null)
            TutorialSystem.Instance.StartTutorial();
        else
            EndTutorial();
    }

    public void EndTutorial() => SetPanels(showStory: false, showTutorial: false);

    private void SetPanels(bool showStory, bool showTutorial)
    {
        if (storyPanel != null)
            storyPanel.SetActive(showStory);
        if (tutorialPanel != null)
            tutorialPanel.SetActive(showTutorial);
        if (menuPanel != null)
            menuPanel.SetActive(!showStory && !showTutorial);
    }

    public void OnClickGuild()
    {
        if (leaving)
            return;

        leaving = true;
        StartCoroutine(LoadGuild());
    }

    private IEnumerator LoadGuild()
    {
        while (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
            yield return null;

        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene(SceneNames.Guild);
        else
            SceneManager.LoadScene(SceneNames.Guild);
    }
}
