using UnityEngine;

/// <summary>
/// 싱글톤 공통 베이스.
/// - Persistent => true 이면 씬이 바뀌어도 유지된다. (Boot 씬의 매니저들)
/// - false 이면 해당 씬 안에서만 유지된다. (Home 씬의 Dialogue/Story 시스템 등)
/// 중복 인스턴스는 자기 GameObject 째로 제거된다.
/// </summary>
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T Instance { get; private set; }

    protected virtual bool Persistent => false;

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = (T)this;

        if (Persistent)
            DontDestroyOnLoad(gameObject);

        OnInitialize();
    }

    /// <summary>진짜 인스턴스로 확정된 경우에만 한 번 호출된다.</summary>
    protected virtual void OnInitialize() { }

    protected virtual void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
