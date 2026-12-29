
public static class EpisodeTransferData
{
    // 현재 선택된 에피소드 ID
    public static string SelectedEpisodeId { get; private set; }

    // 에피소드 선택 시 ID 저장
    public static void SetEpisode(string episodeId)
    {
        SelectedEpisodeId = episodeId;
    }
}
