using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[Serializable]
public class EpisodePanelData
{
    [Tooltip("목록에는 남기고 길드 선택 대상에서는 제외합니다.")]
    public bool disabled;
    public string episodeId;
    public GameObject targetPanel;
    public StorySystem story;
    public EpisodeBattleData battleData;

    [Header("대사 진행")]
    public bool skipIntro;
    public bool skipVictoryStory;
    public bool skipDefeatStory;
    public string battleStartLabel;
    public string endingContinueLabel;
    public List<StoryData> victoryStory;
    public List<StoryData> defeatStory;

    [Header("종료 후 씬 이동")]
    [Tooltip("비워 두면 03_Guild로 돌아갑니다.")]
    public string victoryDestination;
    [Tooltip("비워 두면 03_Guild로 돌아갑니다.")]
    public string defeatDestination;

    public string GetSetupIssue()
    {
        if (string.IsNullOrWhiteSpace(episodeId))
            return "Episode Id를 입력하세요.";
        if (targetPanel == null)
            return "Target Panel을 연결하세요.";
        if (battleData == null || !battleData.IsConfigured)
            return "Battle Data의 Party 1~4명과 적의 HP·공격력, 커스텀 아군 이름을 확인하세요.";
        if (!string.Equals(battleData.EpisodeId, episodeId, StringComparison.Ordinal))
            return "Episode Id와 Battle Data의 Episode Id를 일치시키세요.";

        bool needsStory = !skipIntro || (!skipVictoryStory && victoryStory?.Count > 0) ||
            (!skipDefeatStory && defeatStory?.Count > 0);
        if (!needsStory)
            return null;
        if (story == null || !story.transform.IsChildOf(targetPanel.transform))
            return "Target Panel 아래의 StorySystem을 연결하세요.";

        DialogueBox box = story.storyDialogueBox;
        if (box == null || !box.transform.IsChildOf(targetPanel.transform) ||
            box.dialogueText == null || box.nextButton == null)
            return "같은 패널의 DialogueBox와 대사 텍스트, 다음 버튼을 확인하세요.";
        if (!skipIntro && (story.storyLines == null || story.storyLines.Count == 0))
            return "Story Lines를 추가하거나 Skip Intro를 선택하세요.";

        return null;
    }
}

/// <summary>선택된 에피소드의 스토리와 전투 진행을 연결한다.</summary>
public class BattleEpisodeReceiver : MonoBehaviour
{
    [Header("기본 연결")]
    [SerializeField] private BattleManager battle;
    [SerializeField] private EpisodePanelData[] episodePanels;

    [Header("에디터에서 씬 직접 재생")]
    [SerializeField] private bool enableEditorPreview;
    [SerializeField] private string previewEpisodeId;

    [Header("Inspector 이벤트")]
    [SerializeField] private UnityEvent onBattleStarted = new UnityEvent();
    [SerializeField] private UnityEvent onVictory = new UnityEvent();
    [SerializeField] private UnityEvent onDefeat = new UnityEvent();
    [SerializeField] private UnityEvent onEpisodeFinished = new UnityEvent();

    private EpisodePanelData selectedEpisode;
    private string endingDestination;

    public IReadOnlyList<EpisodePanelData> EpisodePanels => episodePanels;

    private void Awake()
    {
        string selectedId = EpisodeTransferData.SelectedEpisodeId;
        EpisodeTransferData.Clear();
#if UNITY_EDITOR
        if (string.IsNullOrEmpty(selectedId) && enableEditorPreview)
            selectedId = previewEpisodeId;
#endif

        // 빈 ID는 잘못 설정된 빈 Inspector 항목과도 일치해서는 안 된다.
        int matches = 0;
        if (episodePanels != null)
        {
            foreach (EpisodePanelData episode in episodePanels)
            {
                if (episode == null)
                    continue;

                if (episode.targetPanel != null)
                    episode.targetPanel.SetActive(false);

                if (!episode.disabled && !string.IsNullOrWhiteSpace(selectedId) &&
                    string.Equals(episode.episodeId, selectedId, StringComparison.Ordinal))
                {
                    matches++;
                    selectedEpisode = episode;
                }
            }
        }

        if (matches != 1)
        {
            selectedEpisode = null;
            Debug.LogError($"전달된 에피소드 ID에 해당하는 단일 에피소드가 없습니다: '{selectedId}'", this);
            return;
        }

        string issue = battle == null ? "BattleManager를 연결하세요." : selectedEpisode.GetSetupIssue();
        if (issue != null)
        {
            Debug.LogError($"에피소드 '{selectedId}' 설정 오류. {issue}", this);
            selectedEpisode = null;
            return;
        }

        selectedEpisode.targetPanel.SetActive(true);
    }

    private void Start()
    {
        if (selectedEpisode == null)
            return;

        if (selectedEpisode.skipIntro)
        {
            DialogueBox box = selectedEpisode.story != null ? selectedEpisode.story.storyDialogueBox : null;
            if (box != null && box.transform.IsChildOf(selectedEpisode.targetPanel.transform))
                box.gameObject.SetActive(false);
            BeginBattle();
            return;
        }

        string label = OrDefault(selectedEpisode.battleStartLabel, "전투 시작");
        if (!selectedEpisode.story.TryPlay(BeginBattle, label))
        {
            selectedEpisode.targetPanel.SetActive(false);
            Debug.LogError($"에피소드 '{selectedEpisode.episodeId}'의 전투 전 스토리를 시작할 수 없습니다.", this);
        }
    }

    private void BeginBattle()
    {
        if (battle.BeginBattle(selectedEpisode.battleData, OnBattleFinished))
            onBattleStarted?.Invoke();
    }

    private void OnBattleFinished(BattleResult result)
    {
        bool won = result == BattleResult.Victory;
        endingDestination = OrDefault(won ? selectedEpisode.victoryDestination : selectedEpisode.defeatDestination, SceneNames.Guild);
        (won ? onVictory : onDefeat)?.Invoke();

        bool skipStory = won ? selectedEpisode.skipVictoryStory : selectedEpisode.skipDefeatStory;
        List<StoryData> storyLines = won ? selectedEpisode.victoryStory : selectedEpisode.defeatStory;
        if (!skipStory && storyLines != null && storyLines.Count > 0)
        {
            string defaultLabel = endingDestination == SceneNames.Guild ? "길드로 이동" : "이동";
            string label = OrDefault(selectedEpisode.endingContinueLabel, defaultLabel);
            if (selectedEpisode.story.TryPlay(storyLines, FinishEpisode, label))
                return;

            Debug.LogError($"에피소드 '{selectedEpisode.episodeId}'의 {result} 후속 스토리를 시작할 수 없습니다.", this);
        }

        FinishEpisode();
    }

    private void FinishEpisode()
    {
        onEpisodeFinished?.Invoke();
        if (!Application.CanStreamedLevelBeLoaded(endingDestination))
        {
            Debug.LogError($"에피소드 종료 후 이동할 씬 '{endingDestination}'을 빌드 설정에서 찾을 수 없습니다.", this);
            return;
        }

        selectedEpisode.targetPanel.SetActive(false);
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene(endingDestination);
        else
            SceneManager.LoadScene(endingDestination);
    }

    private static string OrDefault(string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;
}
