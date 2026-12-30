using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>선택한 에피소드의 파티와 적 데이터로 턴제 전투를 진행한다.</summary>
public class BattleManager : MonoBehaviour
{
    [SerializeField] private BattleView view;

    [SerializeField] private BattleRules rules = new BattleRules();
    [SerializeField, Min(0)] private float resultDisplayDelay = 2.5f;

    private BattleState state;
    private EpisodeBattleData encounter;
    private Action<BattleResult> onFinished;
    private bool started;

    private void Awake()
    {
        if (view != null)
            view.gameObject.SetActive(false);
    }

    public bool BeginBattle(EpisodeBattleData battleData, Action<BattleResult> finished)
    {
        if (started || !isActiveAndEnabled)
            return false;

        if (view == null || !view.IsConfigured)
        {
            Debug.LogError("BattleManager의 BattleView와 UI 연결을 확인하세요.", this);
            return false;
        }

        if (battleData == null || !battleData.IsConfigured)
        {
            Debug.LogError("BattleManager에 유효한 전투 데이터가 전달되지 않았습니다.", this);
            return false;
        }

        rules ??= new BattleRules();
        encounter = battleData;
        state = new BattleState(battleData.GetParty(), rules, battleData.EnemyMaxHp);
        view.SetParty(state.party);
        view.SetEnemy(battleData.EnemyName, battleData.EnemyPortrait);
        AudioManager.Instance?.PlayBGM(battleData.BattleBgm);
        onFinished = finished;
        started = true;
        view.Bind(this);
        Refresh("* 전투 시작! " + state.party[state.current].Name + "의 행동을 선택하세요.");
        view.gameObject.SetActive(true);
        return true;
    }

    private void OnDestroy()
    {
        if (started && view != null)
            view.Unbind(this);
    }

    // ======================== 입력 ========================

    public void ChooseAttack() => Choose(false);
    public void ChooseSkill() => Choose(true);

    private void Choose(bool useSkill)
    {
        if (!started || !isActiveAndEnabled || state.busy || state.ended || state.selecting)
            return;

        BattleSkill skill = state.skills[state.current];
        if (useSkill && (skill.Effect == BattleSkillEffect.None || state.cooldown[state.current] > 0))
            return;

        state.chosenSkill = useSkill;

        bool needsTarget = !useSkill || skill.TargetsEnemy;

        if (needsTarget)
        {
            state.selecting = true;
            Refresh("* 오른쪽 적을 클릭하세요.");
        }
        else
        {
            StartCoroutine(Act(useSkill));
        }
    }

    public void CancelSelection()
    {
        if (!started || !isActiveAndEnabled || !state.selecting)
            return;

        state.selecting = false;
        Refresh("* 행동을 선택하세요.");
    }

    public void TargetEnemy()
    {
        if (!started || !isActiveAndEnabled || !state.selecting || state.busy || state.ended)
            return;

        state.selecting = false;
        StartCoroutine(Act(state.chosenSkill));
    }

    // ======================== 아군 행동 ========================

    private IEnumerator Act(bool useSkill)
    {
        state.busy = true;

        int actor = state.current;
        BattleAllyData ally = state.party[actor];
        string message = $"{ally.Name}의 {(useSkill ? state.skills[actor].Name : ally.AttackName)}!";
        int damage = 0;

        if (useSkill)
            damage = UseSkill(actor, ref message);
        else if (ally.Misses(rules))
            message += " MISS!";
        else
            damage = AttackPower(actor);

        state.enemyHp = Mathf.Max(0, state.enemyHp - damage);

        if (damage > 0)
            message += " " + damage + " 피해!";

        Refresh("* " + message);
        yield return new WaitForSecondsRealtime(rules.actionDelay);

        if (CheckEnd())
            yield break;

        state.current++;
        yield return ResolveTurns();
    }

    /// <summary>스킬 효과를 적용하고, 적에게 준 피해량을 돌려준다.</summary>
    private int UseSkill(int actor, ref string message)
    {
        BattleSkill skill = state.skills[actor];
        state.cooldown[actor] = skill.Cooldown;

        switch (skill.Effect)
        {
            case BattleSkillEffect.WeakenEnemy:
                state.enemyAttackDown = skill.Turns;
                state.enemyAttackMultiplier = skill.Multiplier;
                message += " 적 공격력 감소!";
                return 0;

            case BattleSkillEffect.HealAndBoostParty:
                state.attackBoost = skill.Turns;
                state.attackBoostMultiplier = skill.Multiplier;
                HealParty(skill.HealRate);
                message += " 전체 회복 및 공격력 증가!";
                return 0;

            case BattleSkillEffect.DamageEnemy:
                state.rest[actor] = skill.RestRounds > 0 ? skill.RestRounds + 1 : 0;
                return Mathf.RoundToInt(AttackPower(actor) * (skill.Multiplier + skill.Growth * state.skillUses[actor]++));

            case BattleSkillEffect.Taunt:
                state.taunt = skill.Turns;
                state.tauntingAlly = actor;
                state.tauntDamageMultiplier = skill.Multiplier;
                message += " 방어 강화 및 도발!";
                return 0;

            default:
                return 0;
        }
    }

    private void HealParty(float rate)
    {
        for (int i = 0; i < state.party.Length; i++)
        {
            if (state.hp[i] <= 0)
                continue;

            int heal = Mathf.RoundToInt(state.maxHp[i] * rate);
            state.hp[i] = Mathf.Min(state.maxHp[i], state.hp[i] + heal);
        }
    }

    private int AttackPower(int index)
    {
        int power = state.party[index].attack;
        float boost = state.attackBoost > 0 ? state.attackBoostMultiplier : 1f;
        return Mathf.RoundToInt(power * boost);
    }

    // ======================== 턴 진행 ========================

    /// <summary>다음 행동 가능한 아군에게 입력을 넘기거나, 아군이 모두 끝났으면 적 턴을 진행한다.</summary>
    private IEnumerator ResolveTurns()
    {
        while (true)
        {
            SkipUnavailableAllies();

            if (state.current < state.party.Length)
            {
                state.busy = false;
                Refresh("* " + state.party[state.current].Name + "의 행동을 선택하세요.");
                yield break;
            }

            yield return EnemyTurn();

            if (state.ended)
                yield break;

            EndRound();
        }
    }

    // 쓰러졌거나 휴식 중인 아군은 건너뛴다.
    private void SkipUnavailableAllies()
    {
        while (state.current < state.party.Length && !CanAct(state.current))
            state.current++;
    }

    private bool CanAct(int index) => state.hp[index] > 0 && state.rest[index] == 0;

    private IEnumerator EnemyTurn()
    {
        state.busy = true;
        string attackName = encounter.EnemyAttackName;
        Refresh(string.IsNullOrWhiteSpace(attackName) ? "* 적의 턴!" : $"* {attackName}!");
        yield return new WaitForSecondsRealtime(rules.enemyTurnDelay);

        int target = PickEnemyTarget();

        if (target < 0) // 생존 아군 없음
        {
            CheckEnd();
            yield break;
        }

        int damage = EnemyDamage(target);
        state.hp[target] = Mathf.Max(0, state.hp[target] - damage);

        Refresh("* " + state.party[target].Name + "에게 " + damage + " 피해!");
        yield return new WaitForSecondsRealtime(rules.actionDelay);

        CheckEnd();
    }

    private int PickEnemyTarget()
    {
        if (state.taunt > 0 && state.hp[state.tauntingAlly] > 0)
            return state.tauntingAlly;

        var alive = new List<int>();
        for (int i = 0; i < state.party.Length; i++)
            if (state.hp[i] > 0)
                alive.Add(i);

        if (alive.Count == 0)
            return -1;

        return encounter.Targeting switch
        {
            EnemyTargeting.FirstLiving => alive[0],
            EnemyTargeting.LowestHp => FindLowestHp(alive),
            _ => alive[UnityEngine.Random.Range(0, alive.Count)]
        };
    }

    private int FindLowestHp(List<int> alive)
    {
        int target = alive[0];
        foreach (int candidate in alive)
            if (state.hp[candidate] < state.hp[target])
                target = candidate;
        return target;
    }

    private int EnemyDamage(int target)
    {
        float damage = encounter.EnemyAttack;

        if (state.enemyAttackDown > 0)
            damage *= state.enemyAttackMultiplier;

        if (state.taunt > 0 && target == state.tauntingAlly)
            damage *= state.tauntDamageMultiplier;

        return Mathf.Max(1, Mathf.RoundToInt(damage));
    }

    // 라운드 종료: 쿨타임/효과 턴 감소, 다음 라운드 시작
    private void EndRound()
    {
        for (int i = 0; i < state.party.Length; i++)
        {
            state.cooldown[i] = Mathf.Max(0, state.cooldown[i] - 1);
            state.rest[i] = Mathf.Max(0, state.rest[i] - 1);
        }

        state.enemyAttackDown = Mathf.Max(0, state.enemyAttackDown - 1);
        state.attackBoost = Mathf.Max(0, state.attackBoost - 1);
        state.taunt = Mathf.Max(0, state.taunt - 1);

        state.round++;
        state.current = 0;
    }

    // ======================== 종료 ========================

    private bool CheckEnd()
    {
        if (state.ended)
            return true;

        if (state.enemyHp > 0 && state.AnyAllyAlive())
            return false;

        state.ended = true;
        state.busy = false;
        state.selecting = false;

        BattleResult result = state.enemyHp == 0 ? BattleResult.Victory : BattleResult.Defeat;
        Refresh(result == BattleResult.Victory
            ? "* VICTORY! 전투에서 승리했습니다!"
            : "* DEFEAT! 전투에서 패배했습니다.");

        StartCoroutine(ReportResult(result));

        return true;
    }

    private IEnumerator ReportResult(BattleResult result)
    {
        yield return new WaitForSecondsRealtime(resultDisplayDelay);

        view.gameObject.SetActive(false);
        Action<BattleResult> finished = onFinished;
        onFinished = null;
        finished?.Invoke(result);
    }

    // ======================== 화면 ========================

    private void Refresh(string log) => view.Render(state, log);
}
