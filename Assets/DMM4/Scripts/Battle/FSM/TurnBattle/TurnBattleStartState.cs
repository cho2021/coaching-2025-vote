using UnityEngine;
using System.Linq;

public class TurnBattleStartState : TurnBattleBaseState
{
    public TurnBattleStartState(BattleManager currentContext,TurnBattleStateFactory characterStateFactory) 
    : base(currentContext,characterStateFactory){}
    
    public override void EnterState(){
        DebugLogger.Log("Enter TB Start State");
        //set new turn info
        CurrentContext.CurrentTurn++;
        CurrentContext.SortActiveCharaBySpeed();
        //update buff
        if(CurrentContext.CurrentTurn > 1 && CurrentContext.CharaOrderList!=null && CurrentContext.CharaOrderList.Count>0){
            for (int i = 0; i < CurrentContext.CharaOrderList.Count; i++)
            {
                CurrentContext.CharaOrderList[i].TryGetComponent<BuffManager>(out var tmp);
                if(tmp == null) continue;
                tmp.TurnCountBuff();
            }
        }
        CurrentContext.OnTurnStart?.Invoke();
        SwitchState(CurrentFactory.Wait());
    }

    public override void UpdateState(){

    }

    public override void ExitState(){
    }

    public override void CheckSwitchState(){

    }

    private void UpdateBuff(){
    }
}
