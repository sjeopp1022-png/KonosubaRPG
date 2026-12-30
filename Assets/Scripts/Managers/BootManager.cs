using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>게임 시작 시 필수 매니저를 확인하고 타이틀로 이동한다.</summary>
public class BootManager : MonoBehaviour
{
    private const float TitleDelay = 0.5f;

    private void Start()
    {
        Debug.Log("Boot 시작");

        if (CheckSystems())
            Invoke(nameof(LoadTitle), TitleDelay); // 잠깐 대기 후 이동 (초기화 안정성)
    }

    private static bool CheckSystems()
    {
        bool ok = true;

        ok &= Require(GameManager.Instance, nameof(GameManager));
        ok &= Require(UIManager.Instance, nameof(UIManager));
        ok &= Require(AudioManager.Instance, nameof(AudioManager));
        ok &= Require(SaveManager.Instance, nameof(SaveManager));
        ok &= Require(SceneLoader.Instance, nameof(SceneLoader));

        return ok;
    }

    private static bool Require(Object system, string name)
    {
        if (system != null)
            return true;

        Debug.LogError($"[Boot] {name} 가 Boot 씬에 없습니다.");
        return false;
    }

    private void LoadTitle()
    {
        Debug.Log("Title 씬 이동");
        SceneManager.LoadScene(SceneNames.Title);
    }
}
