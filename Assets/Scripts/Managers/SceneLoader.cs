using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>로딩 화면을 보여주며 씬을 비동기로 이동한다.</summary>
public class SceneLoader : Singleton<SceneLoader>
{
    // LoadSceneAsync 는 allowSceneActivation=false 일 때 0.9 에서 멈춘다.
    private const float ReadyProgress = 0.9f;
    private const float FinishDelay = 0.2f;

    public float minimumLoadingTime = 2f;

    private bool isLoading;
    public bool IsLoading => isLoading;

    protected override bool Persistent => true;

    public void LoadScene(string sceneName)
    {
        if (isLoading)
            return;

        if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[SceneLoader] 이동할 수 없는 씬: '{sceneName}' (Build Settings 확인)");
            return;
        }

        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        isLoading = true;

        ShowLoading();

        // 로딩 시작과 동시에 BGM 정지
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopBGM();

        // 로딩 UI 가 먼저 그려지도록 한 프레임 대기
        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        if (operation == null)
        {
            Debug.LogError($"[SceneLoader] 씬 로드 실패: '{sceneName}'");
            HideLoading();
            isLoading = false;
            yield break;
        }

        operation.allowSceneActivation = false;

        float timer = 0f;

        // 실제 로딩 완료 + 최소 로딩 시간을 모두 채울 때까지 진행률 표시
        while (operation.progress < ReadyProgress || timer < minimumLoadingTime)
        {
            timer += Time.unscaledDeltaTime;

            float loaded = Mathf.Clamp01(operation.progress / ReadyProgress);
            float timed = minimumLoadingTime > 0f ? timer / minimumLoadingTime : 1f;

            SetProgress(Mathf.Min(loaded, timed));

            yield return null;
        }

        SetProgress(1f);
        yield return new WaitForSecondsRealtime(FinishDelay);

        operation.allowSceneActivation = true;

        while (!operation.isDone)
            yield return null;

        HideLoading();
        isLoading = false;
    }

    private static void ShowLoading()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowLoading();
    }

    private static void SetProgress(float value)
    {
        if (UIManager.Instance != null)
            UIManager.Instance.SetLoadingProgress(value);
    }

    private static void HideLoading()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.HideLoading();
    }
}
