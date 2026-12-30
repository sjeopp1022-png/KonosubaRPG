using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CharacterData
{
    public string characterId;
    public string characterName;
    public string role;
    public int hp;
    public int maxHp;
    public int attack;
    public List<string> allowedStages;
}

[System.Serializable]
public class EnemyData
{
    public string enemyName;
    public int hp;
    public int maxHp;
    public int attack;
    public string description;
}

/// <summary>
/// 캐릭터/적 기본 데이터.
/// 파티 목록은 List 로 직렬화되어 Inspector 에서 수정할 수 있다. (Dictionary 는 Unity 가 직렬화하지 못함)
/// 기본 수치는 04_Battle 씬의 BattleManager 값과 맞춰 두었다.
/// </summary>
public class GameData : MonoBehaviour
{
    public List<CharacterData> partyMembers = new List<CharacterData>
    {
        new CharacterData { characterId = "kazuma",   characterName = "카즈마",  role = "어드벤처러",  hp = 100, maxHp = 100, attack = 30, allowedStages = new List<string> { "stage_1", "stage_2" } },
        new CharacterData { characterId = "aqua",     characterName = "아쿠아",  role = "아크 프리스트", hp = 150, maxHp = 150, attack = 20, allowedStages = new List<string> { "stage_1", "stage_3" } },
        new CharacterData { characterId = "megumin",  characterName = "메구밍",  role = "아크 위저드",  hp = 125, maxHp = 125, attack = 35, allowedStages = new List<string> { "stage_2", "stage_3" } },
        new CharacterData { characterId = "darkness", characterName = "다크니스", role = "크루세이더",  hp = 200, maxHp = 200, attack = 25, allowedStages = new List<string> { "stage_1", "stage_2", "stage_3" } }
    };

    public EnemyData enemyToad = new EnemyData
    {
        enemyName = "거대 개구리",
        hp = 150,
        maxHp = 150,
        attack = 25,
        description = "습하고 끈적한 코노스바 마스코트 몬스터. 모험가를 삼키려 든다!"
    };

    public CharacterData GetCharacter(string characterId)
    {
        return partyMembers.Find(member => member.characterId == characterId);
    }

    public List<CharacterData> GetPlayableCharactersForStage(string stageId)
    {
        return partyMembers.FindAll(member => member.allowedStages != null && member.allowedStages.Contains(stageId));
    }
}
