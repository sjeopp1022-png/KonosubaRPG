using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class EpisodePanelData
{
    public string episodeId;
    public GameObject targetPanel;
    public StorySystem story;
    public EpisodeBattleData battleData;
    public List<StoryData> victoryStory;
    public List<StoryData> defeatStory;
}

/// <summary>선택된 에피소드의 스토리와 전투 진행을 연결한다.</summary>
public class BattleEpisodeReceiver : MonoBehaviour
{
    [SerializeField] private BattleManager battle;
    [SerializeField] private EpisodePanelData[] episodePanels;

    private EpisodePanelData selectedEpisode;

    private void Awake()
    {
        string selectedId = EpisodeTransferData.SelectedEpisodeId;
        EpisodeTransferData.Clear();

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

                if (!string.IsNullOrWhiteSpace(selectedId) &&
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

        if (!HasValidConnections(selectedEpisode))
        {
            Debug.LogError($"에피소드 '{selectedId}'의 패널, StorySystem, DialogueBox 또는 전투 데이터를 확인하세요.", this);
            selectedEpisode = null;
            return;
        }

        selectedEpisode.targetPanel.SetActive(true);
    }

    private bool HasValidConnections(EpisodePanelData episode) =>
        battle != null && episode.targetPanel != null && episode.story != null &&
        episode.story.transform.IsChildOf(episode.targetPanel.transform) &&
        episode.story.storyDialogueBox != null &&
        episode.story.storyDialogueBox.transform.IsChildOf(episode.targetPanel.transform) &&
        episode.battleData != null && episode.battleData.IsConfigured &&
        string.Equals(episode.battleData.EpisodeId, episode.episodeId, StringComparison.Ordinal);

    private void Start()
    {
        if (selectedEpisode != null && !selectedEpisode.story.TryPlay(BeginBattle, "전투 시작"))
        {
            selectedEpisode.targetPanel.SetActive(false);
            Debug.LogError($"에피소드 '{selectedEpisode.episodeId}'의 전투 전 스토리를 시작할 수 없습니다.", this);
        }
    }

    private void BeginBattle()
    {
        battle.BeginBattle(selectedEpisode.battleData, OnBattleFinished);
    }

    private void OnBattleFinished(BattleResult result)
    {
        List<StoryData> storyLines = result == BattleResult.Victory
            ? selectedEpisode.victoryStory
            : selectedEpisode.defeatStory;

        if (storyLines != null && storyLines.Count > 0)
        {
            if (selectedEpisode.story.TryPlay(storyLines, FinishEpisode, "길드로 이동"))
                return;

            Debug.LogError($"에피소드 '{selectedEpisode.episodeId}'의 {result} 후속 스토리를 시작할 수 없습니다.", this);
        }

        FinishEpisode();
    }

    private void FinishEpisode()
    {
        selectedEpisode.targetPanel.SetActive(false);
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene(SceneNames.Guild);
        else
            SceneManager.LoadScene(SceneNames.Guild);
    }
}
