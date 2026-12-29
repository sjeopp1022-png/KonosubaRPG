using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    public GameData gameData; // GameData 연결용

    void Start()
    {
        // 예시: 스테이지 2를 골랐을 때 출전 가능한 캐릭터 확인해보기
        List<CharacterData> availableChars = GetPlayableCharactersForStage("stage_2");
        Debug.Log("--- 스테이지 2 출전 가능 캐릭터 ---");
        foreach (var character in availableChars)
        {
            Debug.Log(character.characterName);
        }
    }

    public List<CharacterData> GetPlayableCharactersForStage(string stageId)
    {
        List<CharacterData> playableList = new List<CharacterData>();

        foreach (var member in gameData.partyMembers.Values)
        {
            if (member.allowedStages.Contains(stageId))
            {
                playableList.Add(member);
            }
        }
        return playableList;
    }
}