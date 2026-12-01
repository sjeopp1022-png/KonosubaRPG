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

public class GameData : MonoBehaviour
{
    // 유니티 인스펙터 창에서 보기 쉽도록 미리 데이터를 채워둡니다.
    public Dictionary<string, CharacterData> partyMembers = new Dictionary<string, CharacterData>()
    {
        { "kazuma", new CharacterData { characterId = "kazuma", characterName = "카즈마", role = "어드벤처러", hp = 80, maxHp = 80, attack = 15, allowedStages = new List<string> { "stage_1", "stage_2" } } },
        { "aqua", new CharacterData { characterId = "aqua", characterName = "아쿠아", role = "아크 프리스트", hp = 120, maxHp = 120, attack = 10, allowedStages = new List<string> { "stage_1", "stage_3" } } },
        { "megumin", new CharacterData { characterId = "megumin", characterName = "메구밍", role = "아크 위저드", hp = 60, maxHp = 60, attack = 999, allowedStages = new List<string> { "stage_2", "stage_3" } } },
        { "darkness", new CharacterData { characterId = "darkness", characterName = "다크니스", role = "크루세이더", hp = 200, maxHp = 200, attack = 5, allowedStages = new List<string> { "stage_1", "stage_2", "stage_3" } } }
    };

    public EnemyData enemyToad = new EnemyData
    {
        enemyName = "거대 개구리",
        hp = 150,
        maxHp = 150,
        attack = 25,
        description = "습하고 끈적한 코노스바 마스코트 몬스터. 모험가를 삼키려 든다!"
    };
}