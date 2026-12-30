/// <summary>Guild → Battle 씬으로 선택한 에피소드를 전달하는 정적 저장소.</summary>
public static class EpisodeTransferData
{
    public static string SelectedEpisodeId { get; private set; }

    public static void SetEpisode(string episodeId) => SelectedEpisodeId = episodeId;

    public static void Clear() => SelectedEpisodeId = null;
}
