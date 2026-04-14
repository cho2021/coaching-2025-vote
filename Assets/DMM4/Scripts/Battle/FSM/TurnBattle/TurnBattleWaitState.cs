using UnityEngine;

public class TurnBattleWaitState : TurnBattleBaseState
{
    public TurnBattleWaitState(BattleManager currentContext,TurnBattleStateFactory characterStateFactory) 
    : base(currentContext,characterStateFactory){}

    public override void EnterState(){
        DebugLogger.Log("Enter TB Wait State");
    }
    public override void UpdateState(){

    }

    public override void ExitState(){
    }
    
    public override void CheckSwitchState(){

    }
}
