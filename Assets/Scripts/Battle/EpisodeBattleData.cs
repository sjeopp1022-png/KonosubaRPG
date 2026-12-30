using System;
using System.Linq;
using UnityEngine;

[Serializable]
public sealed class EpisodeBattleData
{
    [SerializeField] private string episodeId;
    [SerializeField] private int[] allyMaxHp;
    [SerializeField] private int[] allyAttack;
    [SerializeField] private int enemyMaxHp;
    [SerializeField] private int enemyAttack;

    public string EpisodeId => episodeId;
    public int EnemyMaxHp => enemyMaxHp;
    public int EnemyAttack => enemyAttack;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(episodeId) &&
        HasPartyStats(allyMaxHp) && HasPartyStats(allyAttack) &&
        enemyMaxHp > 0 && enemyAttack > 0;

    public int GetAllyMaxHp(int index) => allyMaxHp[index];
    public int GetAllyAttack(int index) => allyAttack[index];

    private static bool HasPartyStats(int[] stats) =>
        stats != null && stats.Length == BattleDefs.PartySize && stats.All(value => value > 0);
}

public enum BattleResult
{
    Victory,
    Defeat
}
