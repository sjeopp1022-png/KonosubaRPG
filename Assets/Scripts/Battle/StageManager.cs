using System.Collections.Generic;
using UnityEngine;

/// <summary>스테이지별 출전 가능 캐릭터 조회.</summary>
public class StageManager : MonoBehaviour
{
    public GameData gameData;

    [Header("디버그")]
    [Tooltip("비어 있지 않으면 시작 시 해당 스테이지의 출전 가능 캐릭터를 로그로 출력")]
    [SerializeField] private string debugStageId = "";

    private void Awake()
    {
        if (gameData == null)
            gameData = FindAnyObjectByType<GameData>();
    }

    private void Start()
    {
        if (string.IsNullOrEmpty(debugStageId))
            return;

        Debug.Log($"--- {debugStageId} 출전 가능 캐릭터 ---");

        foreach (CharacterData character in GetPlayableCharactersForStage(debugStageId))
            Debug.Log(character.characterName);
    }

    public List<CharacterData> GetPlayableCharactersForStage(string stageId)
    {
        if (gameData == null)
        {
            Debug.LogWarning("[StageManager] GameData 를 찾을 수 없습니다.");
            return new List<CharacterData>();
        }

        return gameData.GetPlayableCharactersForStage(stageId);
    }
}
