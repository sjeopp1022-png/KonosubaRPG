using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Guild 에서 고른 에피소드를 배틀 씬에 전달한다.</summary>
public class EpisodeSelectionManager : MonoBehaviour
{
    [SerializeField] private string battleSceneName = SceneNames.Battle;

    private bool openingEpisode;

    public void OnClickEpisode(string episodeId)
    {
        SceneLoader loader = SceneLoader.Instance;
        if (openingEpisode || (loader != null && loader.IsLoading))
            return;

        if (string.IsNullOrWhiteSpace(episodeId) || !Application.CanStreamedLevelBeLoaded(battleSceneName))
        {
            Debug.LogWarning("에피소드 ID와 배틀 씬 연결을 확인하세요.", this);
            return;
        }

        openingEpisode = true;
        EpisodeTransferData.SetEpisode(episodeId);

        if (loader != null)
            loader.LoadScene(battleSceneName);
        else
            SceneManager.LoadScene(battleSceneName);
    }
}
