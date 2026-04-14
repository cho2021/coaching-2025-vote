using UnityEngine;
using static BattleInfo;
using CodeStage.AntiCheat.ObscuredTypes;

public abstract class BaseBuffSO : ScriptableObject
{
    public ObscuredInt buffId;
    public ObscuredString buffName;
    public ObscuredString buffDescription;
    public Sprite buffIcon;
    public ObscuredBool isDurationStacked;
    public ObscuredBool isEffectStacked;
    public ObscuredBool isFinished;
    public ObscuredInt duration;
    public ObscuredInt durationCount;
    public ObscuredInt stackCount;
    //public Vector2Int[] buffRange;
    public BuffType buffType;

    public ObscuredInt buffReferType1;
    public ObscuredFloat buffReferValue1;
    public ObscuredInt buffReferType2;
    public ObscuredFloat buffReferValue2;
    public ObscuredInt buffReferType3;
    public ObscuredFloat buffReferValue3;

    public abstract bool Check();
    public abstract void Start();
    public abstract void Doing();
    public abstract void End();
    public abstract BaseBuffSO GetBuffNewInstance();
    protected CharacterManager chara;

    public virtual void Tick()
    {
        Doing();
        durationCount--;
        if (durationCount <= 0)
        {
            End();
            isFinished = true;
        }
    }

    public virtual bool Activate(CharacterManager _target)
    {
        chara = _target;
        if(Check()){
            //reset or init buff
            isFinished = false;
            if (isEffectStacked || durationCount <= 0)
            {
                stackCount++;
            }
            
            if (isDurationStacked || durationCount <= 0)
            {
                durationCount += duration;
            }
            Start();
            return true;
        }
        else
            return false;
    }

    public virtual BaseBuffSO SetNewInstancePara(BaseBuffSO template,BaseBuffSO newValue){
        newValue.buffId = template.buffId;
        newValue.buffName = template.buffName;
        newValue.buffType = template.buffType;
        newValue.buffDescription = template.buffDescription;
        newValue.isDurationStacked = template.isDurationStacked;
        newValue.isEffectStacked = template.isEffectStacked;
        newValue.isFinished = template.isFinished;
        newValue.duration = template.duration;
        newValue.stackCount = template.stackCount;
        //newValue.buffRange = template.buffRange;
        return newValue;
    }
}
