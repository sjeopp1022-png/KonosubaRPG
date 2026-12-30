using System;
using UnityEngine;

public enum BattleCharacter
{
    Kazuma, Aqua, Megumin, Darkness, Custom
}

public enum BasicAttackBehavior
{
    CharacterDefault, Hit, AlwaysMiss
}

[Serializable]
public sealed class BattleAllyData
{
    public BattleCharacter character;
    public string displayName;
    public Sprite portrait;
    public string attackName;
    public BasicAttackBehavior basicAttack;
    [Min(1)] public int maxHp = 100;
    [Min(1)] public int attack = 20;
    public BattleSkillData skill = new BattleSkillData();

    private bool IsPreset => (int)character >= 0 && (int)character < BattleDefs.PartySize;

    public string Name => !string.IsNullOrWhiteSpace(displayName) ? displayName
        : IsPreset ? BattleDefs.Names[(int)character] : "아군";

    public string AttackName => !string.IsNullOrWhiteSpace(attackName) ? attackName
        : IsPreset ? BattleDefs.Attacks[(int)character] : "공격";

    public bool IsConfigured => Enum.IsDefined(typeof(BattleCharacter), character) &&
        (IsPreset || !string.IsNullOrWhiteSpace(displayName)) && maxHp > 0 && attack > 0 &&
        (skill == null || Enum.IsDefined(typeof(BattleSkillEffect), skill.effect));

    public bool Misses(BattleRules rules) => basicAttack == BasicAttackBehavior.AlwaysMiss ||
        (basicAttack == BasicAttackBehavior.CharacterDefault && character == BattleCharacter.Darkness && rules.darknessAlwaysMisses);
}
