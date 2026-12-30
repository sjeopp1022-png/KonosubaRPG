using UnityEngine;

/// <summary>게임 전체 상태를 관리하는 핵심 매니저.</summary>
public class GameManager : Singleton<GameManager>
{
    [Header("게임 상태")]
    public bool isGameStarted = false;

    protected override bool Persistent => true;

    public void StartGame()
    {
        isGameStarted = true;
        Debug.Log("게임 시작!");
    }

    public void EndGame()
    {
        isGameStarted = false;
        Debug.Log("게임 종료!");
    }
}
