using System;
using UnityEngine;

public enum BattleSkillEffect
{
    CharacterDefault, None, WeakenEnemy, HealAndBoostParty, DamageEnemy, Taunt
}

[Serializable]
public sealed class BattleSkillData
{
    public BattleSkillEffect effect;
    public string displayName;

    [Header("스킬 수치 직접 설정")]
    public bool overrideValues;
    [Min(0)] public int cooldown = 3;
    [Tooltip("사용 라운드를 포함한 약화, 강화 또는 도발 지속 턴")]
    [Min(0)] public int effectTurns = 2;
    [Tooltip("피해 또는 공격·방어 배율. 약화와 도발은 0~1, 피해와 강화는 0 이상")]
    [Min(0)] public float multiplier = 1f;
    [Range(0, 1)] public float healRate = .2f;
    [Min(0)] public float growthPerUse;
    [Tooltip("공격 스킬 사용 후 건너뛸 라운드 수")]
    [Min(0)] public int restRounds;

    public static BattleSkill Resolve(BattleSkillData data, BattleCharacter character, BattleRules rules)
    {
        BattleSkillEffect effect = data?.effect ?? BattleSkillEffect.CharacterDefault;
        if (effect == BattleSkillEffect.CharacterDefault)
        {
            effect = character switch
            {
                BattleCharacter.Kazuma => BattleSkillEffect.WeakenEnemy,
                BattleCharacter.Aqua => BattleSkillEffect.HealAndBoostParty,
                BattleCharacter.Megumin => BattleSkillEffect.DamageEnemy,
                BattleCharacter.Darkness => BattleSkillEffect.Taunt,
                _ => BattleSkillEffect.None
            };
        }

        var defaults = effect switch
        {
            BattleSkillEffect.WeakenEnemy => new BattleSkill(effect, BattleDefs.Skills[BattleDefs.Kazuma],
                rules.skillCooldown, rules.stealTurns, rules.enemyAttackMultiplier),
            BattleSkillEffect.HealAndBoostParty => new BattleSkill(effect, BattleDefs.Skills[BattleDefs.Aqua],
                rules.skillCooldown, rules.partyBoostTurns, rules.partyAttackMultiplier, healRate: rules.partyHealRate),
            BattleSkillEffect.DamageEnemy => new BattleSkill(effect, BattleDefs.Skills[BattleDefs.Megumin],
                rules.skillCooldown, 0, rules.explosionMultiplier, growth: rules.explosionGrowth,
                restRounds: Mathf.Max(0, rules.meguminRestTurns - 1)),
            BattleSkillEffect.Taunt => new BattleSkill(effect, BattleDefs.Skills[BattleDefs.Darkness],
                rules.skillCooldown, rules.tauntTurns, rules.tauntDamageMultiplier),
            _ => new BattleSkill(BattleSkillEffect.None, "스킬 없음", 0, 0, 1f)
        };

        if (data == null || defaults.Effect == BattleSkillEffect.None)
            return defaults;

        string name = string.IsNullOrWhiteSpace(data.displayName) ? defaults.Name : data.displayName;
        return data.overrideValues
            ? new BattleSkill(effect, name, data.cooldown, data.effectTurns, data.multiplier,
                data.healRate, data.growthPerUse, data.restRounds)
            : new BattleSkill(effect, name, defaults.Cooldown, defaults.Turns, defaults.Multiplier,
                defaults.HealRate, defaults.Growth, defaults.RestRounds);
    }
}

public readonly struct BattleSkill
{
    public readonly BattleSkillEffect Effect;
    public readonly string Name;
    public readonly int Cooldown, Turns, RestRounds;
    public readonly float Multiplier, HealRate, Growth;

    public BattleSkill(BattleSkillEffect effect, string name, int cooldown, int turns, float multiplier,
        float healRate = 0, float growth = 0, int restRounds = 0)
    {
        Effect = effect;
        Name = name;
        Cooldown = Mathf.Max(0, cooldown);
        Turns = Mathf.Max(0, turns);
        RestRounds = Mathf.Clamp(restRounds, 0, int.MaxValue - 1);
        Multiplier = effect == BattleSkillEffect.WeakenEnemy || effect == BattleSkillEffect.Taunt
            ? Mathf.Clamp01(multiplier) : Mathf.Max(0, multiplier);
        HealRate = Mathf.Clamp01(healRate);
        Growth = Mathf.Max(0, growth);
    }

    public bool TargetsEnemy => Effect == BattleSkillEffect.WeakenEnemy || Effect == BattleSkillEffect.DamageEnemy;

    public string Description() => Effect switch
    {
        BattleSkillEffect.WeakenEnemy => $"적 공격력 x{Multiplier:0.##} ({Turns}턴)",
        BattleSkillEffect.HealAndBoostParty => $"전체 HP {HealRate:P0} 회복 / 공격력 x{Multiplier:0.##} ({Turns}턴)",
        BattleSkillEffect.DamageEnemy => $"피해 x{Multiplier:0.##} + 사용마다 x{Growth:0.##} / {RestRounds}턴 휴식",
        BattleSkillEffect.Taunt => $"도발 / 받는 피해 x{Multiplier:0.##} ({Turns}턴)",
        _ => string.Empty
    };
}
