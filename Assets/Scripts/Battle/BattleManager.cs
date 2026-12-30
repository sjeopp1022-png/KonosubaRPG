using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 턴제 전투 진행 규칙.
/// 아군 4명이 순서대로 행동(공격/스킬) → 적 턴 → 다음 라운드.
/// UI 는 BattleView, 값은 BattleState, 상수/표시 데이터는 BattleDefs 에 있다.
/// </summary>
public class BattleManager : MonoBehaviour
{
    [SerializeField] private BattleView view;

    [SerializeField, Min(0)] private float resultDisplayDelay = 2.5f;

    private readonly BattleState state = new BattleState();
    private readonly int[] allyAttack = new int[BattleDefs.PartySize];
    private int enemyAttack;
    private Action<BattleResult> onFinished;
    private bool started;

    private void Awake()
    {
        if (view != null)
            view.gameObject.SetActive(false);
    }

    public void BeginBattle(EpisodeBattleData battleData, Action<BattleResult> finished)
    {
        if (started || !isActiveAndEnabled)
            return;

        if (view == null || !view.IsConfigured)
        {
            Debug.LogError("BattleManager의 BattleView와 UI 연결을 확인하세요.", this);
            return;
        }

        if (battleData == null || !battleData.IsConfigured)
        {
            Debug.LogError("BattleManager에 유효한 전투 데이터가 전달되지 않았습니다.", this);
            return;
        }

        InitState(battleData);
        onFinished = finished;
        started = true;
        view.Bind(this);
        Refresh("* 전투 시작! " + BattleDefs.Names[state.current] + "의 행동을 선택하세요.");
        view.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        if (started && view != null)
            view.Unbind(this);
    }

    private void InitState(EpisodeBattleData battleData)
    {
        for (int i = 0; i < BattleDefs.PartySize; i++)
        {
            state.maxHp[i] = battleData.GetAllyMaxHp(i);
            state.hp[i] = state.maxHp[i];
            allyAttack[i] = battleData.GetAllyAttack(i);
        }

        enemyAttack = battleData.EnemyAttack;
        state.enemyMaxHp = battleData.EnemyMaxHp;
        state.enemyHp = state.enemyMaxHp;
    }

    // ======================== 입력 ========================

    public void ChooseAttack() => Choose(false);
    public void ChooseSkill() => Choose(true);

    private void Choose(bool useSkill)
    {
        if (!started || !isActiveAndEnabled || state.busy || state.ended || state.selecting)
            return;

        if (useSkill && state.cooldown[state.current] > 0)
            return;

        state.chosenSkill = useSkill;

        // 일반 공격, 카즈마/메구밍 스킬은 적을 클릭해서 대상 지정
        bool needsTarget = !useSkill || state.current == BattleDefs.Kazuma || state.current == BattleDefs.Megumin;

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
        string message = BattleDefs.Names[actor] + "의 " + (useSkill ? BattleDefs.Skills[actor] : BattleDefs.Attacks[actor]) + "!";
        int damage = 0;

        if (useSkill)
            damage = UseSkill(actor, ref message);
        else if (actor == BattleDefs.Darkness)
            message += " MISS!"; // 다크니스의 공격은 항상 빗나간다.
        else
            damage = AttackPower(actor);

        state.enemyHp = Mathf.Max(0, state.enemyHp - damage);

        if (damage > 0)
            message += " " + damage + " 피해!";

        Refresh("* " + message);
        yield return new WaitForSecondsRealtime(BattleDefs.ActionDelay);

        if (CheckEnd())
            yield break;

        state.current++;
        yield return ResolveTurns();
    }

    /// <summary>스킬 효과를 적용하고, 적에게 준 피해량을 돌려준다.</summary>
    private int UseSkill(int actor, ref string message)
    {
        state.cooldown[actor] = BattleDefs.SkillCooldown;

        switch (actor)
        {
            case BattleDefs.Kazuma: // 스틸: 적 공격력 감소
                state.enemyAttackDown = BattleDefs.EffectTurns;
                message += " 적 공격력 감소!";
                return 0;

            case BattleDefs.Aqua: // 화조풍월: 전체 회복 + 공격력 증가
                state.attackBoost = BattleDefs.EffectTurns;
                HealParty(BattleDefs.AquaHealRate);
                message += " 전체 회복 및 공격력 증가!";
                return 0;

            case BattleDefs.Megumin: // 폭렬 마법: 사용할수록 강해지고, 이후 휴식
                state.meguminRest = BattleDefs.MeguminRestTurns;
                return AttackPower(actor) * (BattleDefs.ExplosionBaseRate + state.explosions++);

            case BattleDefs.Darkness: // 디코이: 도발 + 피해 감소
                state.taunt = BattleDefs.EffectTurns;
                message += " 방어 강화 및 도발!";
                return 0;
        }

        return 0;
    }

    private void HealParty(float rate)
    {
        for (int i = 0; i < BattleDefs.PartySize; i++)
        {
            if (state.hp[i] <= 0)
                continue;

            int heal = Mathf.RoundToInt(state.maxHp[i] * rate);
            state.hp[i] = Mathf.Min(state.maxHp[i], state.hp[i] + heal);
        }
    }

    private int AttackPower(int index)
    {
        int power = allyAttack[index];
        float boost = state.attackBoost > 0 ? BattleDefs.AttackBoostRate : 1f;
        return Mathf.RoundToInt(power * boost);
    }

    // ======================== 턴 진행 ========================

    /// <summary>다음 행동 가능한 아군에게 입력을 넘기거나, 아군이 모두 끝났으면 적 턴을 진행한다.</summary>
    private IEnumerator ResolveTurns()
    {
        while (true)
        {
            SkipUnavailableAllies();

            if (state.current < BattleDefs.PartySize)
            {
                state.busy = false;
                Refresh("* " + BattleDefs.Names[state.current] + "의 행동을 선택하세요.");
                yield break;
            }

            yield return EnemyTurn();

            if (state.ended)
                yield break;

            EndRound();
        }
    }

    // 쓰러졌거나(메구밍은 휴식 중) 행동할 수 없는 아군은 건너뛴다.
    private void SkipUnavailableAllies()
    {
        while (state.current < BattleDefs.PartySize && !CanAct(state.current))
            state.current++;
    }

    private bool CanAct(int index)
    {
        if (state.hp[index] <= 0)
            return false;

        return !(index == BattleDefs.Megumin && state.IsMeguminResting);
    }

    private IEnumerator EnemyTurn()
    {
        state.busy = true;
        Refresh("* 적의 턴!");
        yield return new WaitForSecondsRealtime(BattleDefs.EnemyTurnDelay);

        int target = PickEnemyTarget();

        if (target < 0) // 생존 아군 없음
        {
            CheckEnd();
            yield break;
        }

        int damage = EnemyDamage(target);
        state.hp[target] = Mathf.Max(0, state.hp[target] - damage);

        Refresh("* " + BattleDefs.Names[target] + "에게 " + damage + " 피해!");
        yield return new WaitForSecondsRealtime(BattleDefs.ActionDelay);

        CheckEnd();
    }

    // 도발 중이면 다크니스, 아니면 살아있는 아군 중 무작위. 없으면 -1
    private int PickEnemyTarget()
    {
        if (state.taunt > 0 && state.hp[BattleDefs.Darkness] > 0)
            return BattleDefs.Darkness;

        var alive = new List<int>();

        for (int i = 0; i < BattleDefs.PartySize; i++)
            if (state.hp[i] > 0)
                alive.Add(i);

        return alive.Count == 0 ? -1 : alive[UnityEngine.Random.Range(0, alive.Count)];
    }

    private int EnemyDamage(int target)
    {
        float damage = enemyAttack;

        if (state.enemyAttackDown > 0)
            damage *= BattleDefs.EnemyAttackDownRate;

        if (target == BattleDefs.Darkness && state.taunt > 0)
            damage *= BattleDefs.TauntDamageRate;

        return Mathf.Max(1, Mathf.RoundToInt(damage));
    }

    // 라운드 종료: 쿨타임/효과 턴 감소, 다음 라운드 시작
    private void EndRound()
    {
        for (int i = 0; i < BattleDefs.PartySize; i++)
            state.cooldown[i] = Mathf.Max(0, state.cooldown[i] - 1);

        state.enemyAttackDown = Mathf.Max(0, state.enemyAttackDown - 1);
        state.attackBoost = Mathf.Max(0, state.attackBoost - 1);
        state.taunt = Mathf.Max(0, state.taunt - 1);
        state.meguminRest = Mathf.Max(0, state.meguminRest - 1);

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
