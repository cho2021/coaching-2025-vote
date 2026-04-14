using Naninovel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageCharaEvaluator : CharaEvaluator
{
    public override float Evaluate()
    {
        return maxDamage;
    }

    public override void Precalculate(CharacterManager excutor)
    {
        //var attackAbilities = excutor.CharaProp.abilities.FindAll(x => x.abilityType == BattleInfo.AbilityType.ATTACK).ToArray();

        //// if there is no attack ability, return null
        //if(attackAbilities == null || attackAbilities.Length == 0){
        //    maxDamage = 0f;
        //    topAbility = null;
        //    return;
        //}

        ////for each ability, calculate the damage
        //maxDamage = 0f;
        //foreach (var attackAbility in attackAbilities)
        //{
        //    attackAbility.SetExcutor(excutor);
        //    foreach(var enemyInfo in GridManager.Instance.GetEnemyInfo(excutor)){
        //        var validatedEnemies = attackAbility.CalInflictedCharas(enemyInfo.Value);
        //        attackAbility.SetPreInflictedCharas(validatedEnemies);
        //        float tmpDamage = attackAbility.PrecalculateDamage();
        //        if(tmpDamage >= maxDamage){
        //            maxDamage = tmpDamage;
        //            attackAbility.SetInflictedCharas(validatedEnemies);
        //            attackAbility.SetTarget(enemyInfo.Value);
        //            topAbility = attackAbility;
        //        }

        //    }
        //}

        topAbility = excutor.BaseProp.activeSkillSets[0];
        topAbility.Init(excutor);
        //topAbility.SetMainTarget(BattleManager.Instance.HeroList.Random());
        topAbility.SetTargetList(new List<CharacterManager>() { BattleManager.Instance.HeroList.Random()});
    }
}
