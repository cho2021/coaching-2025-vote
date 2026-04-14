using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[CreateAssetMenu(fileName = "PoisonBuff", menuName = "DMM4/Buff/PoisonBuff")]
public class PoisonBuff : BaseBuffSO
{
    //poison
    public ObscuredFloat posionFactor;
    public ObscuredFloat posionFactorRate;

    public override bool Check()
    {
        //return !chara.CharaProp.poisonResistance;
        return true;
    }

    public override void Start()
    {
        
    }

    public override void Doing()
    {
        //chara.Status.DealHPDamage(posionFactor + chara.CharaProp.hp * posionFactorRate);
    }

    public override void End()
    {
        
    }

    public override BaseBuffSO GetBuffNewInstance()
    {
        var _newInstance = SetNewInstancePara(this,ScriptableObject.CreateInstance<PoisonBuff>());
        PoisonBuff newInstance = (PoisonBuff) _newInstance;
        newInstance.posionFactor = this.posionFactor;
        newInstance.posionFactorRate = this.posionFactorRate;
        return newInstance;
    }
}