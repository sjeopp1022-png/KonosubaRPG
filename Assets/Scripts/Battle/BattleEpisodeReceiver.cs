
using UnityEngine;

[System.Serializable]
public class EpisodePanelData
{
    public string episodeId;
    public GameObject targetPanel;
}

public class BattleEpisodeReceiver : MonoBehaviour
{
    [Header("에피소드별 패널 연결")]
    [SerializeField]
    private EpisodePanelData[] episodePanels;

    private void Awake()
    {
        // 모든 에피소드 패널 비활성화
        foreach (EpisodePanelData data in episodePanels)
        {
            if (data.targetPanel != null)
            {
                data.targetPanel.SetActive(false);
            }
        }

        // 길드에서 전달받은 에피소드 ID
        string selectedId = EpisodeTransferData.SelectedEpisodeId;

        Debug.Log("전달받은 에피소드 ID: " + selectedId);

        // ID에 맞는 패널 활성화
        foreach (EpisodePanelData data in episodePanels)
        {
            if (data.episodeId == selectedId)
            {
                if (data.targetPanel != null)
                {
                    data.targetPanel.SetActive(true);
                    Debug.Log("에피소드 패널 활성화: " + data.episodeId);
                }

                return;
            }
        }

        Debug.LogWarning("해당 에피소드의 패널을 찾지 못했습니다: " + selectedId);
    }
}
