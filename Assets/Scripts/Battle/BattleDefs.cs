using UnityEngine;

/// <summary>전투 규칙 상수와 캐릭터 표시 데이터.</summary>
public static class BattleDefs
{
    // ---- 파티 인덱스 ----
    public const int PartySize = 4;
    public const int Kazuma = 0;
    public const int Aqua = 1;
    public const int Megumin = 2;
    public const int Darkness = 3;

    // ---- 규칙 ----
    public const int SkillCooldown = 3;          // 스킬 쿨타임(턴)
    public const int EffectTurns = 2;            // 버프/디버프 지속 턴
    public const int MeguminRestTurns = 3;       // 폭렬 마법 후 휴식 (실제 행동 불가는 2턴)
    public const int ExplosionBaseRate = 5;      // 폭렬 기본 배율 (500%)
    public const float AttackBoostRate = 1.2f;   // 아쿠아: 공격력 +20%
    public const float AquaHealRate = 0.2f;      // 아쿠아: 최대 HP 20% 회복
    public const float EnemyAttackDownRate = 0.7f; // 카즈마: 적 공격력 -30%
    public const float TauntDamageRate = 0.5f;   // 다크니스: 받는 피해 -50%

    // ---- 연출 시간 ----
    public const float ActionDelay = 0.8f;
    public const float EnemyTurnDelay = 0.6f;

    // ---- 표시 데이터 ----
    public static readonly string[] Names = { "카즈마", "아쿠아", "메구밍", "다크니스" };
    public static readonly string[] Attacks = { "저격", "크리에이트 워터", "강타", "베기" };
    public static readonly string[] Skills = { "스틸", "화조풍월", "폭렬 마법", "디코이" };

    public static readonly string[] Descriptions =
    {
        "적 공격력 30% 감소 (2턴)",
        "전체 HP 20% 회복 / 공격력 20% 증가 (2턴)",
        "광역 피해 500% + 사용마다 100% 증가 / 2턴 행동 불가",
        "받는 피해 50% 감소 / 도발 (2턴)"
    };

    public static readonly Color[] Colors =
    {
        new Color(.45f, .85f, .4f),
        new Color(.35f, .75f, 1f),
        new Color(1f, .35f, .35f),
        new Color(1f, .8f, .3f)
    };
}
