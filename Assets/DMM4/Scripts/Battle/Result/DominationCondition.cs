using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DominationCondition : BattleEndCondition
{
    public override BattleResult CheckCondition()
    {
        if (BattleManager.Instance.AliveEnemyList.Count == 0) return new BattleResult(true, BattleManager.Instance.HeroList);
        else if (BattleManager.Instance.AliveHeroList.Count == 0) return new BattleResult(true, null);
        return new BattleResult(false, null);
    }
    public override void Initialize()
    {

    }
}
