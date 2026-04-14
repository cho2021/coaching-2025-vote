using UnityEngine;
public class TurnBattleCheckState : TurnBattleBaseState
{
    public TurnBattleCheckState(BattleManager currentContext,TurnBattleStateFactory characterStateFactory) 
    : base(currentContext,characterStateFactory){}

    public override void EnterState(){
        DebugLogger.Log("Enter Check State");
        CurrentContext.ResultScreen.SetActive(true);
    }
    public override void UpdateState(){

    }
    public override void ExitState(){
    }
    
    public override void CheckSwitchState(){

    }
}
