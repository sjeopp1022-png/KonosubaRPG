using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleView : MonoBehaviour
{
    [Serializable]
    private struct PartySlot
    {
        public Text health;
        public Image healthFill;
        public Image portrait;
        public Image border;
    }

    [SerializeField] private PartySlot[] party;
    [SerializeField] private Text roundText;
    [SerializeField] private Text enemyHealth;
    [SerializeField] private Image enemyHealthFill;
    [SerializeField] private Text logText;
    [SerializeField] private Text skillDetail;
    [SerializeField] private Text attackLabel;
    [SerializeField] private Text skillLabel;
    [SerializeField] private Button attackButton;
    [SerializeField] private Button skillButton;
    [SerializeField] private Button enemyButton;
    [SerializeField] private Button cancelButton;

    public bool IsConfigured =>
        party != null && party.Length == BattleDefs.PartySize &&
        Array.TrueForAll(party, slot => slot.health && slot.healthFill && slot.portrait && slot.border) &&
        roundText && enemyHealth && enemyHealthFill && logText && skillDetail && attackLabel && skillLabel &&
        attackButton && skillButton && enemyButton && cancelButton;

    public void Bind(BattleManager battle)
    {
        attackButton.onClick.AddListener(battle.ChooseAttack);
        skillButton.onClick.AddListener(battle.ChooseSkill);
        enemyButton.onClick.AddListener(battle.TargetEnemy);
        cancelButton.onClick.AddListener(battle.CancelSelection);
    }

    public void Unbind(BattleManager battle)
    {
        attackButton.onClick.RemoveListener(battle.ChooseAttack);
        skillButton.onClick.RemoveListener(battle.ChooseSkill);
        enemyButton.onClick.RemoveListener(battle.TargetEnemy);
        cancelButton.onClick.RemoveListener(battle.CancelSelection);
    }

    public void Render(BattleState state, string message)
    {
        logText.text = message;
        roundText.text = $"ROUND {state.round:00}";

        for (int i = 0; i < party.Length; i++)
        {
            PartySlot slot = party[i];
            bool down = state.hp[i] == 0;
            bool resting = i == BattleDefs.Megumin && state.IsMeguminResting;
            string status = down ? "  DOWN" : resting ? $"  휴식 {state.meguminRest}" : "";
            slot.health.text = $"{state.hp[i]} / {state.maxHp[i]} HP{status}";
            slot.healthFill.fillAmount = (float)state.hp[i] / state.maxHp[i];
            slot.portrait.canvasRenderer.SetAlpha(down || resting ? 0.45f : 1f);
            slot.border.enabled = !state.busy && !state.ended && i == state.current;
        }

        string debuff = state.enemyAttackDown > 0 ? "  ATK DOWN" : "";
        enemyHealth.text = $"{state.enemyHp} / {state.enemyMaxHp} HP{debuff}";
        enemyHealthFill.fillAmount = (float)state.enemyHp / state.enemyMaxHp;

        bool canChoose = !state.busy && !state.ended && !state.selecting;
        bool canTarget = !state.busy && !state.ended && state.selecting;
        int actor = state.current;
        bool hasActor = !state.ended && actor < party.Length;
        int cooldown = hasActor ? state.cooldown[actor] : 0;
        string cooldownLabel = cooldown > 0 ? $" ({cooldown}턴)" : "";
        attackLabel.text = hasActor ? BattleDefs.Attacks[actor] : "공격";
        skillLabel.text = hasActor ? BattleDefs.Skills[actor] + cooldownLabel : "스킬";
        skillDetail.text = hasActor
            ? $"{BattleDefs.Descriptions[actor]}  |  쿨타임 {BattleDefs.SkillCooldown}턴"
            : "";

        attackButton.interactable = canChoose && hasActor;
        skillButton.interactable = canChoose && hasActor && cooldown == 0;
        enemyButton.interactable = canTarget;
        cancelButton.gameObject.SetActive(canTarget);
    }
}
