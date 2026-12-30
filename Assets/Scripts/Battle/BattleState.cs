/// <summary>한 번의 전투 동안 변하는 값들. (규칙은 BattleManager, 표시는 BattleView)</summary>
public class BattleState
{
    // 아군
    public readonly int[] maxHp = new int[BattleDefs.PartySize];
    public readonly int[] hp = new int[BattleDefs.PartySize];
    public readonly int[] cooldown = new int[BattleDefs.PartySize];

    // 적
    public int enemyMaxHp;
    public int enemyHp;

    // 진행
    public int round = 1;
    public int current;           // 지금 행동할 아군 인덱스 (4 이상이면 적 차례)

    // 상태 효과 (남은 턴)
    public int enemyAttackDown;   // 카즈마 스틸
    public int attackBoost;       // 아쿠아 화조풍월
    public int taunt;             // 다크니스 디코이
    public int meguminRest;       // 메구밍 휴식
    public int explosions;        // 폭렬 사용 횟수 (누적 배율)

    // 입력 상태
    public bool busy;             // 연출/적 턴 진행 중
    public bool ended;            // 전투 종료
    public bool selecting;        // 적 클릭 대기
    public bool chosenSkill;      // 대기 중인 행동이 스킬인지

    public bool IsMeguminResting => meguminRest > 0;

    public bool AnyAllyAlive()
    {
        foreach (int value in hp)
            if (value > 0) return true;

        return false;
    }
}
