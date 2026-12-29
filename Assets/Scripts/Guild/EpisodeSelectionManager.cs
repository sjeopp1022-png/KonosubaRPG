
using UnityEngine;

public class EpisodeSelectionManager : MonoBehaviour
{
    [Header("배틀 씬 설정")]
    [SerializeField]
    private string battleSceneName = "04_Battle";

    // 에피소드 버튼에서 호출할 함수
    public void OnClickEpisode(string episodeId)
    {
        // ID 확인
        if (string.IsNullOrEmpty(episodeId))
        {
            Debug.LogWarning("에피소드 ID가 비어 있습니다.");
            return;
        }

        // SceneLoader 확인
        if (SceneLoader.Instance == null)
        {
            Debug.LogError("SceneLoader를 찾을 수 없습니다.");
            return;
        }

        // 선택한 에피소드 저장
        EpisodeTransferData.SetEpisode(episodeId);

        Debug.Log("선택된 에피소드: " + episodeId);

        // 배틀 씬 이동
        SceneLoader.Instance.LoadScene(battleSceneName);
    }
}
