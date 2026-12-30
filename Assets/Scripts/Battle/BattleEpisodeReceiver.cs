using UnityEngine;

[System.Serializable]
public class EpisodePanelData
{
    public string episodeId;
    public GameObject targetPanel;
}

public class BattleEpisodeReceiver : MonoBehaviour
{
    [SerializeField] private BattleManager battle;
    [SerializeField] private string previewEpisodeId = "episode_001";
    [SerializeField] private EpisodePanelData[] episodePanels;

    private GameObject activePanel;

    private void Awake()
    {
        string selectedId = EpisodeTransferData.SelectedEpisodeId;
        EpisodeTransferData.Clear();
        if (string.IsNullOrEmpty(selectedId))
            selectedId = previewEpisodeId;

        if (episodePanels == null)
            return;

        foreach (EpisodePanelData episode in episodePanels)
        {
            if (episode?.targetPanel == null)
                continue;

            if (activePanel == null && episode.episodeId == selectedId)
                activePanel = episode.targetPanel;
        }

        foreach (EpisodePanelData episode in episodePanels)
        {
            if (episode?.targetPanel != null)
                episode.targetPanel.SetActive(episode.targetPanel == activePanel);
        }

        if (activePanel == null)
            Debug.LogWarning($"해당 에피소드의 패널을 찾지 못했습니다: {selectedId}", this);
    }

    private void Start()
    {
        if (battle == null)
        {
            Debug.LogError("BattleEpisodeReceiver에 BattleManager를 연결하세요.", this);
            return;
        }

        StorySystem story = activePanel != null ? activePanel.GetComponentInChildren<StorySystem>(true) : null;
        if (story != null && story.TryPlay(battle.BeginBattle, "전투 시작"))
            return;

        if (story != null && story.storyDialogueBox != null)
            story.storyDialogueBox.gameObject.SetActive(false);

        battle.BeginBattle();
    }
}
