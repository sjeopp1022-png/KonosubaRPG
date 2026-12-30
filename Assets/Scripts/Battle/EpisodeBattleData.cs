using System;
using System.Linq;
using UnityEngine;

public enum EnemyTargeting
{
    Random, FirstLiving, LowestHp
}

[Serializable]
public sealed class EpisodeBattleData
{
    [SerializeField] private string episodeId;
    [Tooltip("목록 순서가 화면 배치와 행동 순서입니다. 1~4명을 등록하세요.")]
    [SerializeField] private BattleAllyData[] party;
    [SerializeField, HideInInspector] private int[] allyMaxHp;
    [SerializeField, HideInInspector] private int[] allyAttack;

    [Header("적 설정")]
    [SerializeField, Min(1)] private int enemyMaxHp;
    [SerializeField, Min(1)] private int enemyAttack;
    [SerializeField] private string enemyName;
    [SerializeField] private Sprite enemyPortrait;
    [SerializeField] private string enemyAttackName;
    [SerializeField] private EnemyTargeting enemyTargeting;

    [Header("전투 음악")]
    [SerializeField] private AudioClip battleBgm;

    public string EpisodeId => episodeId;
    public int EnemyMaxHp => enemyMaxHp;
    public int EnemyAttack => enemyAttack;
    public string EnemyName => enemyName;
    public Sprite EnemyPortrait => enemyPortrait;
    public string EnemyAttackName => enemyAttackName;
    public EnemyTargeting Targeting => enemyTargeting;
    public AudioClip BattleBgm => battleBgm;

    private bool HasLegacyParty => HasLegacyStats(allyMaxHp) && HasLegacyStats(allyAttack);

    public bool IsConfigured => !string.IsNullOrWhiteSpace(episodeId) &&
        (party?.Length > 0
            ? party.Length <= BattleDefs.PartySize && party.All(ally => ally != null && ally.IsConfigured)
            : HasLegacyParty) &&
        enemyMaxHp > 0 && enemyAttack > 0 && Enum.IsDefined(typeof(EnemyTargeting), enemyTargeting);

    public BattleAllyData[] GetParty()
    {
        if (party?.Length > 0)
            return party;

        if (!HasLegacyParty)
            return Array.Empty<BattleAllyData>();

        return Enumerable.Range(0, BattleDefs.PartySize).Select(index => new BattleAllyData
        {
            character = (BattleCharacter)index,
            maxHp = allyMaxHp[index],
            attack = allyAttack[index]
        }).ToArray();
    }

    private static bool HasLegacyStats(int[] stats) =>
        stats != null && stats.Length == BattleDefs.PartySize && stats.All(value => value > 0);
}

public enum BattleResult
{
    Victory,
    Defeat
}
