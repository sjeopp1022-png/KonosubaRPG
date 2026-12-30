public sealed class BattleState
{
    public readonly BattleAllyData[] party;
    public readonly BattleSkill[] skills;
    public readonly int[] maxHp;
    public readonly int[] hp;
    public readonly int[] cooldown;
    public readonly int[] rest;
    public readonly int[] skillUses;

    public int enemyMaxHp;
    public int enemyHp;
    public int round = 1;
    public int current;

    public int enemyAttackDown;
    public float enemyAttackMultiplier;
    public int attackBoost;
    public float attackBoostMultiplier;
    public int taunt;
    public int tauntingAlly = -1;
    public float tauntDamageMultiplier;

    public bool busy;
    public bool ended;
    public bool selecting;
    public bool chosenSkill;

    public BattleState(BattleAllyData[] party, BattleRules rules, int enemyMaxHp)
    {
        this.party = party;
        this.enemyMaxHp = enemyMaxHp;
        enemyHp = enemyMaxHp;

        int count = party.Length;
        skills = new BattleSkill[count];
        maxHp = new int[count];
        hp = new int[count];
        cooldown = new int[count];
        rest = new int[count];
        skillUses = new int[count];

        for (int i = 0; i < count; i++)
        {
            maxHp[i] = hp[i] = party[i].maxHp;
            skills[i] = BattleSkillData.Resolve(party[i].skill, party[i].character, rules);
        }
    }

    public bool AnyAllyAlive() => System.Array.Exists(hp, value => value > 0);
}
