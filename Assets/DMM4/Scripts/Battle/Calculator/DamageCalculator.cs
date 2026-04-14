using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public static class DamageCalculator
{
    public static ObscuredInt CalActiveSkillDamage(CharacterManager target, BaseSkillSO skill)
    {
        var damage = CommonTool.GetReferValueSum(skill.Excutor, skill.skillReferType1, skill.skillReferValue1, skill.skillReferType2, skill.skillReferValue2, skill.skillReferType3, skill.skillReferValue3)
        * skill.Excutor.Status.AttributeMaster
            * Attribute.GetMultiplier(skill.Excutor.BaseProp.attributeType, target.BaseProp.attributeType)
            * skill.Excutor.Status.DealCriticalRate()
            / target.Status.GetDefenceRate() 
            * target.Status.GetDefenceResistanceRate();
        return (ObscuredInt)damage;
        //return CutFloat(damage);
    }
    
    public static ObscuredFloat CalDenfenceSkillDamage(CharacterManager target,ObscuredFloat _damage)
    {
        var damage = _damage / target.Status.GetDefenceRate();
        return CutFloat(damage);
    }

    public static ObscuredFloat CalHealSkillValue(CharacterManager target, BaseSkillSO skill)
    {
        var value = CommonTool.GetReferValueSum(skill.Excutor, skill.skillReferType1, skill.skillReferValue1, skill.skillReferType2, skill.skillReferValue2, skill.skillReferType3, skill.skillReferValue3)
            * skill.Excutor.Status.GetAttrMasterRate();
        return CutFloat(value);
    }

    public static ObscuredFloat CalActiveEnergyRecoveryValue(BaseSkillSO skill)
    {
        var value = 150 * (1 + (skill.Excutor.Status.EnergyRecovery + skill.Excutor.BaseProp.level) / 1000);
        return CutFloat(value);
    }

    public static ObscuredFloat CalDefenceEnergyRecoveryValue(ObscuredFloat receivedDamage, CharacterManager target)
    {
        var value = 1000 * (receivedDamage / target.Status.HPMax) * (1 + target.Status.EnergyRecovery / 100);
        return CutFloat(value);
    }
    
    public static ObscuredFloat CalKillEnergyRecoveryValue(BaseSkillSO skill)
    {
        var value = 200 * (1 + skill.Excutor.Status.EnergyRecovery / 100);
        return CutFloat(value);
    }

    public static ObscuredFloat CalEnergyRecoverySkillValue(CharacterManager target, BaseSkillSO skill)
    {
        var value = CalActiveEnergyRecoveryValue(skill)
            * (1 + (skill.Excutor.Status.EnergyRecovery + skill.Excutor.Status.AttributeMaster + skill.Excutor.BaseProp.level) / 5000)
            * (1 + (target.Status.EnergyRecovery + target.BaseProp.level) / 1000);
        return CutFloat(value);
    }
    
    public static ObscuredFloat CutFloat(ObscuredFloat value)
    {
        return Mathf.Floor(value * 100) / 100f;
    }

}
