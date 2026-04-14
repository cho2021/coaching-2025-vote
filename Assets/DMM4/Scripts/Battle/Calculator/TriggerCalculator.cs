using CodeStage.AntiCheat.ObscuredTypes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static BattleInfo;

public class TriggerCalculator
{
    
    public static void TriggerRegister(BaseSkillSO skill,Action action = null)
    {
        switch (skill.triggerType)
        {
            case (int)TriggerType.ONSAMEATTRIBUTE:
                skill.SetTargetList(GetSameAttriuteCharaList(skill));
                break;
            case (int)TriggerType.ONHPPERCENT:
                action.Invoke();
                break;
        }
    }
    
    private static List<CharacterManager> GetSameGroupAlivedChara(BaseSkillSO skill)
    {
        return BattleManager.Instance.AllCharaList.Where(item => !item.Status.IsDead())
            .Where(item => item.BaseProp.charaType == skill.Excutor.BaseProp.charaType)
            .ToList();
    }

    private static List<CharacterManager> GetSameAttriuteCharaList(BaseSkillSO skill)
    {
        return BattleManager.Instance.AllCharaList.Where(item => !item.Status.IsDead())
            .Where(item => item.BaseProp.charaType == skill.Excutor.BaseProp.charaType)
            .Where(item => item.BaseProp.attributeType == skill.Excutor.BaseProp.attributeType)
            .ToList();
    }
}
