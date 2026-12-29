using UnityEngine;

public class BattleEpisodeReceiver : MonoBehaviour
{
    public string CurrentEpisodeId { get; private set; }

    private void Awake()
    {
        CurrentEpisodeId = EpisodeTransferData.SelectedEpisodeId;

        if (string.IsNullOrEmpty(CurrentEpisodeId))
        {
            Debug.LogWarning("전달받은 에피소드 ID가 없습니다.");
            return;
        }

        Debug.Log("배틀 씬 진입!");
        Debug.Log("불러온 에피소드: " + CurrentEpisodeId);
    }
}