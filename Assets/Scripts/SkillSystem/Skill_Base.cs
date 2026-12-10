using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    public Player_SkillManager skillManager {  get; private set; }
    public Player player {  get; private set; }

    public  DamageScaleData damageScaleData {  get; private set; }

    [Header("General deatils")]
    [SerializeField] protected SkillType skillType;
    [SerializeField] protected SkillUpgradeType upgradeType;
    [SerializeField] protected float cooldown;
    private float lastTimeUsed;

    protected virtual void Awake()
    {
        skillManager = GetComponentInParent<Player_SkillManager>();
        player = GetComponentInParent<Player>();
        lastTimeUsed -= cooldown;
        damageScaleData = new DamageScaleData();
    }
    public virtual void TryUseSkill()
    {

    }
    public void SetSkillUpgrade(upgradeData upgrade)
    {
        if (upgrade == null)
        {
            Debug.LogError($"[{name}] upgradeData 为 null，升级被忽略", this);
            return;
        }

        if (upgrade.upgradeType == SkillUpgradeType.None)
        {
            Debug.LogError($"[{name}] upgradeData 的 Upgrade Type 未配置（None），升级被忽略", this);
            return;
        }

        upgradeType = upgrade.upgradeType;
        cooldown = upgrade.cooldown;

        damageScaleData = upgrade.damageScaleData;
    }

    public virtual bool CanUseSkill()
    {
        if(upgradeType == SkillUpgradeType.None)
            return false;

        if (OnCooldown())
        {
            return false;
        }
        return true;
    }
    protected bool Unlocked(SkillUpgradeType upgradeToCheck) => upgradeType == upgradeToCheck;
    protected bool OnCooldown() => Time.time < lastTimeUsed + cooldown;
    public void SetSkillOnCooldown() => lastTimeUsed = Time.time;
    public void ResetCooldownBy(float cooldownReduction) => lastTimeUsed += cooldownReduction;
    public void ResetCooldown() => lastTimeUsed = Time.time;    
}
