using CodeStage.AntiCheat.ObscuredTypes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HPRecoveyBuff", menuName = "DMM4/Buff/HPRecoveyBuff")]
public class HPRecoveryBuff : BaseBuffSO
{
    private ObscuredFloat hpRecovery;
    public override bool Check()
    {
        return true;
    }

    public override void Start()
    {
        hpRecovery = CommonTool.GetReferValueSum(chara, buffReferType1, buffReferValue1, buffReferType2, buffReferValue2, buffReferType3, buffReferValue3);
        chara.Status.HealHP((int)hpRecovery);
    }

    public override void Doing()
    {
        chara.Status.HealEnergy((int)hpRecovery);
    }

    public override void End()
    {

    }

    public override BaseBuffSO GetBuffNewInstance()
    {
        return this;
    }
}

