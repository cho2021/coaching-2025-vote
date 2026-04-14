using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MoveCellEvaluator : CellEvaluator
{
    public override float Evaluate()
    {
        return damageGap;
    }

    public override void Precalculate(CharacterManager excutor)
    {
        ////get enemy list
        //var enemyList = GridManager.Instance.GetEnemyInfo(excutor);
        ////get top AI action from each enemy AIEntity
        //var topAbilities = enemyList.Select(x => x.Value.GetComponentInChildren<AIEntity>().TopAttackAbility).ToList();
        //if (topAbilities == null || topAbilities.Count == 0)
        //{
        //    damageGap = float.MaxValue;
        //    topAbility = null;
        //    return;
        //}
        //AbilitySO topDamageSkill = null;
        //foreach (var item in topAbilities)
        //{
        //    //if top ability target is excutor, then excutor should move
        //    if (item != null
        //    && item.Target == excutor
        //    && excutor.CharaProp.abilities.Exists(x => x.abilityType == BattleInfo.AbilityType.MOVE))
        //    {
        //        var moveAbility = excutor.CharaProp.abilities.Find(x => x.abilityType == BattleInfo.AbilityType.MOVE);
        //        foreach (var direction in moveAbility.abilityRange)
        //        {
        //            var simulateCoord = AntiCheatOperation.OperationVector2IntAdd(excutor.CharaProp.Coord, direction);
        //            //check if this gird is legal
        //            if (!GridManager.Instance.IsGridCellLegal(simulateCoord)) continue;
        //            CharacterManager existedChara;
        //            //if already a chara stands on the goal
        //            if (GridManager.Instance.GetGirdCharaInfos(excutor).TryGetValue(simulateCoord, out existedChara)) continue;
        //            //calculate damage if excutor move to this coord
        //            item.SetPreTargetDirection(simulateCoord);
        //            item.SetPreInflictedCharas(item.CalInflictedCharas(excutor, true));
        //            var tmpDamage = item.PrecalculateDamage();
        //            if (tmpDamage < minDamage)
        //            {
        //                minDamage = tmpDamage;
        //                minCood = simulateCoord;
        //                topAbility = moveAbility;
        //                topDamageSkill = item;
        //                moveAbility.SetExcutor(excutor);
        //                moveAbility.goalXY = simulateCoord;
        //            }
        //        }
        //    }
        //}
        //if (minCood == excutor.CharaProp.Coord || topDamageSkill == null){
        //    damageGap = 0;
        //    topAbility = null;
        //}
        //else{
        //    topDamageSkill.SetPreInflictedCharas(topDamageSkill.CalInflictedCharas(excutor));
        //    damageGap = topDamageSkill.PrecalculateDamage() - minDamage;
        //}
    }
}
