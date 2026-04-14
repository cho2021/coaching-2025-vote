using System.Collections;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using static BattleInfo;

public static class CommonTool 
{
    public static ObscuredFloat GetReferValueSum(CharacterManager chara, ObscuredInt referType1, ObscuredFloat referValue1, ObscuredInt referType2, ObscuredFloat referValue2, ObscuredInt referType3, ObscuredFloat referValue3)
    {
        ObscuredFloat sum = 0;
        sum += GetReferValue(chara, referType1) * referValue1;
        sum += GetReferValue(chara, referType2) * referValue2;
        sum += GetReferValue(chara, referType3) * referValue3;
        return sum;
    }
    
    public static ObscuredFloat GetReferValue(CharacterManager chara,ObscuredInt referType)
    {
        switch (referType)
        {
            case (int)SkillReferType.HP:
                return chara.Status.HP;
            case (int)SkillReferType.ENERGYRECOVERY:
                return chara.Status.EnergyRecovery;
            case (int)SkillReferType.ATTACK:
                return chara.Status.Attack;
            case (int)SkillReferType.DEFENCE:
                return chara.Status.Defence;
            case (int)SkillReferType.ATTRIBUTEMASTER:
                return chara.Status.AttributeMaster;
            case (int)SkillReferType.DEFENCERESISTANCE:
                return chara.Status.GetDefenceResistanceRate();
            case (int)SkillReferType.SPEED:
                return chara.Status.Speed;
            case (int)SkillReferType.ENERGYMAX:
                return chara.Status.EnergyMax;
            case (int)SkillReferType.HPMAX:
                return chara.Status.HPMax;
            default:
                return chara.Status.Attack;
        }
    }
}
