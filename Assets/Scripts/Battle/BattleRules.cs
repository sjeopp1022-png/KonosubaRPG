using System;
using UnityEngine;

[Serializable]
public sealed class BattleRules
{
    [Header("전투 속도")]
    [Min(0)] public float actionDelay = 0.8f;
    [Min(0)] public float enemyTurnDelay = 0.6f;

    [Header("스킬과 상태 효과")]
    [Tooltip("사용 라운드를 포함합니다.")]
    [Min(0)] public int skillCooldown = 3;
    [Min(0)] public int stealTurns = 2;
    [Range(0, 1)] public float enemyAttackMultiplier = 0.7f;
    [Range(0, 1)] public float partyHealRate = 0.2f;
    [Min(0)] public int partyBoostTurns = 2;
    [Min(0)] public float partyAttackMultiplier = 1.2f;
    [Min(0)] public float explosionMultiplier = 5f;
    [Min(0)] public float explosionGrowth = 1f;
    [Tooltip("시전 라운드를 포함합니다. 3이면 다음 두 라운드 동안 행동을 건너뜁니다.")]
    [Min(0)] public int meguminRestTurns = 3;
    [Min(0)] public int tauntTurns = 2;
    [Range(0, 1)] public float tauntDamageMultiplier = 0.5f;
    public bool darknessAlwaysMisses = true;
}
