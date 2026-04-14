using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaDestroyCondition : BattleEndCondition
{
    public CharacterManager target;
    public override BattleResult CheckCondition()
    {
        if (target == null || !BattleManager.Instance.AllCharaList.Contains(target)) 
            return new BattleResult(false, null);
        if (BattleManager.Instance.EnemyList.Contains(target))
        {
            if (target.Status.IsDead()) return new BattleResult(true, BattleManager.Instance.HeroList);
        }
        else if(BattleManager.Instance.HeroList.Contains(target))
        {
            if (target.Status.IsDead()) return new BattleResult(true, null);
        }
        return new BattleResult(false, null);
    }

    public override void Initialize()
    {
        
    }
}