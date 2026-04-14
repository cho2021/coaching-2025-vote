using UnityEngine;
using System;
using Naninovel;
using System.Collections.Generic;

public class TurnBattlePerformState : TurnBattleBaseState
{
    SkillSetSO selectedSkillSet;
    CharacterManager chara;
    
    public TurnBattlePerformState(BattleManager currentContext,TurnBattleStateFactory characterStateFactory,SkillSetSO _ability) 
    : base(currentContext,characterStateFactory){
        selectedSkillSet = _ability;
    }
    
    public override void EnterState(){
        DebugLogger.Log("Enter TB Perform State");
        selectedSkillSet.OnSkillSetExecuteEnd += CheckSwitchState;
        ExecuteSkillSet();
    }

    public override void UpdateState(){ }

    public override void ExitState(){
        CurrentContext.IsProgressPause = false;
    }

    public override void CheckSwitchState(){

        selectedSkillSet.OnSkillSetExecuteEnd -= CheckSwitchState;
        if (CurrentContext.subturnSkillSets.Count > 0)
        {
            selectedSkillSet = CurrentContext.subturnSkillSets[0];
            selectedSkillSet.OnSkillSetExecuteEnd += CheckSwitchState;
            ExecuteSkillSet();
            return;
        }

        var battleResult = ConditionManager.Instance.CheckCondition();
        if (battleResult.IsFinished)
        {
            SwitchState(CurrentFactory.End(battleResult.IsWin));
        }
        else
        {
            CurrentContext.OnSubTurnEnd?.Invoke(CurrentContext.CharaOrderList[0].BaseProp.charaId);
            CurrentContext.CharaOrderList.RemoveAt(0);
            if (CurrentContext.CharaOrderList.Count > 0)
            {
                SwitchState(CurrentFactory.Wait());
            }
            else
            {
                SwitchState(CurrentFactory.Start());
            }
        }
    }

    void ExecuteSkillSet(){
        selectedSkillSet.Excutor.StartCoroutine(selectedSkillSet.Execute());
    }
}
