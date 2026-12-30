using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleView : MonoBehaviour
{
    [Serializable]
    private struct PartySlot
    {
        public GameObject root;
        public Text name;
        public Text health;
        public Image healthFill;
        public Image portrait;
        public Image border;
    }

    [SerializeField] private PartySlot[] party;
    [Tooltip("카즈마, 아쿠아, 메구밍, 다크니스의 기본 초상화")]
    [SerializeField] private Sprite[] presetPortraits;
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
    [SerializeField] private Text enemyNameLabel;
    [SerializeField] private Image enemyPortrait;

    public bool IsConfigured =>
        party != null && party.Length == BattleDefs.PartySize &&
        Array.TrueForAll(party, slot => slot.root && slot.name && slot.health && slot.healthFill && slot.portrait && slot.border) &&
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

    public void SetEnemy(string displayName, Sprite portrait)
    {
        if (enemyNameLabel != null && !string.IsNullOrWhiteSpace(displayName))
            enemyNameLabel.text = displayName;

        if (enemyPortrait != null && portrait != null)
        {
            enemyPortrait.overrideSprite = portrait;
            enemyPortrait.color = Color.white;
            enemyPortrait.preserveAspect = true;
        }
    }

    public void SetParty(BattleAllyData[] members)
    {
        for (int i = 0; i < party.Length; i++)
        {
            PartySlot slot = party[i];
            bool occupied = i < members.Length;
            slot.root.SetActive(occupied);
            if (!occupied)
                continue;

            BattleAllyData ally = members[i];
            int preset = (int)ally.character;
            Sprite portrait = ally.portrait;
            if (portrait == null && presetPortraits != null && preset >= 0 && preset < presetPortraits.Length)
                portrait = presetPortraits[preset];

            slot.name.text = ally.Name;
            slot.portrait.sprite = portrait;
            slot.portrait.enabled = portrait != null;
        }
    }

    public void Render(BattleState state, string message)
    {
        logText.text = message;
        roundText.text = $"ROUND {state.round:00}";

        for (int i = 0; i < state.party.Length; i++)
        {
            PartySlot slot = party[i];
            bool down = state.hp[i] == 0;
            bool resting = state.rest[i] > 0;
            string status = down ? "  DOWN" : resting ? $"  휴식 {state.rest[i]}" : "";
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
        bool hasActor = !state.ended && actor < state.party.Length;
        BattleSkill skill = hasActor ? state.skills[actor] : default;
        int cooldown = hasActor ? state.cooldown[actor] : 0;
        string cooldownLabel = cooldown > 0 ? $" ({cooldown}턴)" : "";
        attackLabel.text = hasActor ? state.party[actor].AttackName : "공격";
        skillLabel.text = hasActor ? skill.Name + cooldownLabel : "스킬";
        bool hasSkill = hasActor && skill.Effect != BattleSkillEffect.None;
        skillDetail.text = hasSkill
            ? $"{skill.Description()}  |  쿨타임 {skill.Cooldown}턴"
            : "";

        attackButton.interactable = canChoose && hasActor;
        skillButton.interactable = canChoose && hasSkill && cooldown == 0;
        enemyButton.interactable = canTarget;
        cancelButton.gameObject.SetActive(canTarget);
    }
}
