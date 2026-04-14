using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnBattleInitState : TurnBattleBaseState
{
    public TurnBattleInitState(BattleManager currentContext,TurnBattleStateFactory characterStateFactory) 
    : base(currentContext,characterStateFactory){}

    public override void EnterState(){
        DebugLogger.Log("Enter Init State");
    }
    public override void UpdateState(){
        
    }
    public override void ExitState(){
    }
    
    public override void CheckSwitchState(){
       
    }
}

