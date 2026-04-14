using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MoveAIAction : BaseAIAction
{
    public override void InitializeAction()
    {
        priority = 1;
        Excutor = GetComponentInParent<CharacterManager>();
    }
    
    public override bool CanExecute()
    {
        //if(!Excutor.CharaProp.abilities.Exists(x => x.abilityType == BattleInfo.AbilityType.MOVE)) 
        //    return false;
        //if(Excutor.CharaProp.isSkillBan) 
        //    return false;
        return true;
    }

    public override void Precalculate()
    {
        //get all evalutors
        var evaluators = GetComponents<CellEvaluator>();
        List<(SkillSetSO ability, float score)> abilityScores = new List<(SkillSetSO ability, float score)>();
        foreach (var e in evaluators)
        {
            e.Precalculate(Excutor);
            abilityScores.Add((e.topAbility, e.Evaluate()));
        }
        var result = abilityScores.OrderBy(x => x.score).First();
        TopAbility = result.ability;
        DamageGap = result.score;
    }

    public override IEnumerator Execute()
    {
        BattleManager.Instance.SwitchState(BattleInfo.StateType.PERFORM, TopAbility);
        yield return null;
    }

    public override void CleanUp()
    {
        
    }

    public override void ShowDebugInfo()
    {
        
    }
}
