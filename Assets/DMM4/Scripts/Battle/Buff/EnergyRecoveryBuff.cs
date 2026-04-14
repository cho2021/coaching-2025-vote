using CodeStage.AntiCheat.ObscuredTypes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnergyRecoveyBuff", menuName = "DMM4/Buff/EnergyRecoveyBuff")]
public class EnergyRecoveryBuff : BaseBuffSO
{
    private ObscuredFloat energyRecovery;
    public override bool Check()
    {
        return true;
    }

    public override bool Activate(CharacterManager _target)
    {
        return base.Activate(_target);
    }

    public override void Start()
    {
        energyRecovery = CommonTool.GetReferValueSum(chara, buffReferType1, buffReferValue1, buffReferType2, buffReferValue2, buffReferType3, buffReferValue3);
        chara.Status.HealEnergy((int)energyRecovery);
    }

    public override void Doing()
    {
        chara.Status.HealEnergy((int)energyRecovery);
    }

    public override void End()
    {
        
    }

    public override BaseBuffSO GetBuffNewInstance()
    {
        return this;
    }
}
