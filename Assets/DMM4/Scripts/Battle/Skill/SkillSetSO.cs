using UnityEngine;
using static BattleInfo;
using CodeStage.AntiCheat.ObscuredTypes;
using System.Collections.Generic;
using System;
using System.Collections;

[CreateAssetMenu(fileName = "SKillSet", menuName = "DMM4/Skill/SKillSet")]
public class SkillSetSO : ScriptableObject
{
    public ObscuredInt id;
    public string icon;
    public string skillName;
    public string description;
    public string extraDescription;
    public ObscuredInt skillSetType;
    public ObscuredInt cd;
    public ObscuredInt cdCount;
    public ObscuredInt costType;
    public ObscuredInt costValue;
    public List<BaseSkillSO> skills;


    public CharacterManager Excutor { get; private set; }
    //public CharacterManager MainTarget { get; private set; }
    public List<CharacterManager> SelectedTargetList { get; private set; }
    public Action OnSkillSetExecuteEnd;


    public int MainActionTargetType
    {
        get { return skills[0].targetType; }
    }

    public ObscuredVector2Int[] MainSkillRange
    {
        get { return skills[0].skillRange; }
    }

    public virtual void Init(CharacterManager chara)
    {
        SelectedTargetList = new List<CharacterManager>();
        Excutor = chara;
        cdCount = 0;
        foreach (var skill in skills)
        {
            skill.Init(chara);
        }
    }
    
    public virtual IEnumerator Execute()
    {
        TakeSkillCost();
        
        foreach (var skill in skills)
        {
            skill.Excutor.StartCoroutine(skill.ExecuteSkill(SelectedTargetList));
            while (skill.IsSkillExecuteEnd == false)
            {
                yield return null;
            }
        }
        
        BattleManager.Instance.subturnSkillSets.Remove(this);
        cdCount = cd;
        OnSkillSetExecuteEnd?.Invoke();
    }

    public virtual bool CanExecute()
    {
        if (cdCount > 0 || costValue >= GetCheckSkillExecute())
            return false;
        return true;
    }

    public virtual void CDTick()
    {
        if (cdCount > 0)
            cdCount--;
    }

    public virtual void TakeSkillCost()
    {
        if (costValue == 0) return;
        switch (costType)
        {
            case (int)CostType.HP:
                Excutor.Status.DealHPDamage(costValue);
                break;
            case (int)CostType.ENERGY:
                Excutor.Status.DealEnergyCost(costValue);
                break;
            default:
                Excutor.Status.DealEnergyCost(costValue);
                break;
        }
    }
    
    #region Get Func
    public virtual ObscuredInt GetCheckSkillExecute()
    {
        switch (costType)
        {
            case (int)CostType.HP:
                return Excutor.Status.HP;
            case (int)CostType.ENERGY:
                return Excutor.Status.Energy;
            default:
                return int.MaxValue;
        }
    }
    #endregion

    #region Set Fuc
    //public void SetMainTarget(CharacterManager target)
    //{
    //    MainTarget = target;
    //}

    public void SetTargetList(List<CharacterManager> charas)
    {
        SelectedTargetList = charas;
    }
    #endregion


    //public SkillSO SetNewInstancePara(MasterActiveSkillMode template, SkillSO newValue)
    //{
    //    return newValue;
    //}
}
