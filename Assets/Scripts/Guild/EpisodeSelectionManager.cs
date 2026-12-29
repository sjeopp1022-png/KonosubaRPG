
using UnityEngine;

public class EpisodeSelectionManager : MonoBehaviour
{
    [Header("배틀 씬 설정")]
    [SerializeField] private string battleSceneName = "04_Battle";

    public void OnClickEpisode(string episodeId)
    {
        if (string.IsNullOrEmpty(episodeId))
        {
            Debug.LogWarning("에피소드 ID가 비어 있습니다.");
            return;
        }

        if (SceneLoader.Instance == null)
        {
            Debug.LogError("SceneLoader를 찾을 수 없습니다.");
            return;
        }

        // 선택한 에피소드 ID 전달
        EpisodeTransferData.SetEpisode(episodeId);

        Debug.Log("선택한 에피소드: " + episodeId);
        Debug.Log("SceneLoader 직접 호출");

        // SceneLoader를 통해 배틀 씬 이동
        SceneLoader.Instance.LoadScene(battleSceneName);
    }
}
