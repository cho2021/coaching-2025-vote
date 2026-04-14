using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[CreateAssetMenu(fileName ="AttackBuff",menuName ="DMM4/Buff/AttackBuff")]
public class AttackUpBuff :BaseBuffSO
{
    //pAtk
    public ObscuredInt pAtkFactor;
    public ObscuredFloat pAtkFactorRate;

    public override bool Check()
    {
        //return !chara.CharaProp.pAtkResistance;
        return true;
    }

    public override void Start()
    {
        //chara.CharaProp.currentAtk +=  Mathf.FloorToInt(chara.CharaProp.attack * pAtkFactorRate + pAtkFactor);
    }

    public override void Doing()
    {
       
    }

    public override void End()
    {
        //chara.CharaProp.currentAtk -= Mathf.FloorToInt(chara.CharaProp.attack * pAtkFactorRate + pAtkFactor) * stackCount;
        //chara.CharaProp.currentAtk = chara.CharaProp.currentAtk <= 0 ? 0: chara.CharaProp.currentAtk;
        //stackCount = 0;
    }

    public override BaseBuffSO GetBuffNewInstance()
    {
        var _newInstance = SetNewInstancePara(this,CreateInstance<AttackUpBuff>());
        AttackUpBuff newInstance = (AttackUpBuff) _newInstance;
        newInstance.pAtkFactor = this.pAtkFactor;
        newInstance.pAtkFactorRate = this.pAtkFactorRate;
        return newInstance;
    }
}
