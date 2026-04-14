using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[CreateAssetMenu(fileName = "SpeedBuff", menuName = "DMM4/Buff/SpeedBuff")]
public class SpeedBuff : BaseBuffSO
{
    //speed
    public ObscuredInt speedFactor;
    public ObscuredFloat speedFactorRate;

    public override bool Check()
    {
        //return !chara.CharaProp.speedResistance;
        return true;
    }

    public override void Start()
    {
        //chara.CharaProp.currentSpeed += Mathf.FloorToInt(chara.CharaProp.currentSpeed * speedFactorRate + speedFactor);
    }

    public override void Doing()
    {
        
    }

    public override void End()
    {
        //chara.CharaProp.currentSpeed -= Mathf.FloorToInt(chara.CharaProp.currentSpeed * speedFactorRate + speedFactor);
        //chara.CharaProp.currentSpeed = chara.CharaProp.currentSpeed <= 0 ? 0: chara.CharaProp.currentSpeed;
        //stackCount = 0;
    }

    public override BaseBuffSO GetBuffNewInstance()
    {
        var _newInstance = SetNewInstancePara(this,ScriptableObject.CreateInstance<SpeedBuff>());
        SpeedBuff newInstance = (SpeedBuff) _newInstance;
        newInstance.speedFactor = this.speedFactor;
        newInstance.speedFactorRate = this.speedFactorRate;
        return newInstance;
    }
}
