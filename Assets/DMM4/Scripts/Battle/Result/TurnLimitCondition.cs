using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnLimitCondition : BattleEndCondition
{
    public int turnLimit;
    public override BattleResult CheckCondition()
    {
        var isFinished = BattleManager.Instance.CurrentTurn > turnLimit;
        if (isFinished) return new BattleResult(true, BattleManager.Instance.HeroList);
        return new BattleResult(false, null);
    }
    public override void Initialize()
    {

    }
}
