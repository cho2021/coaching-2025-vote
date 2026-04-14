using UnityEngine;
using static BattleInfo;

public class TurnBattleActionState : TurnBattleBaseState
{
    public TurnBattleActionState(BattleManager currentContext,TurnBattleStateFactory characterStateFactory) 
    : base(currentContext,characterStateFactory){}
    
    private AIEntity aiEntity;
    private bool isAIActionSet = false;
    public override void EnterState(){
        DebugLogger.Log("Enter TB Action State");
        isAIActionSet = false;
        CurrentContext.IsProgressPause = true;
        switch(CurrentContext.CharaOrderList[0].BaseProp.charaType){
            case CharaType.ENEMY:
                PerformAutoBattle();
                break;
            case CharaType.HERO:
                if(CurrentContext.HeroAutoBattleMode == AIEntity.AutoBattleType.NONE)
                    CameraManager.Instance.SwitchToCommandVM(true);
                break;
            default:
                PerformAutoBattle();
                break;
        }
    }

    public override void UpdateState(){
        CheckSwitchState();
    }

    public override void ExitState(){
    }

    public override void CheckSwitchState(){
        if (isAIActionSet) return;
        //if auto battle mode is on
        if (CurrentContext.CharaOrderList[0].BaseProp.charaType == CharaType.HERO && CurrentContext.HeroAutoBattleMode != AIEntity.AutoBattleType.NONE)
        {
            GridManager.Instance.HideAllGrids();
            //set camera to normal view
            CameraManager.Instance.SetCurrentVMToNormal();
            PerformAutoBattle();
            isAIActionSet = true;
        }
    }

    void PerformAutoBattle(){
        aiEntity = BattleManager.Instance.CharaOrderList[0].GetComponentInChildren<AIEntity>();
        aiEntity.StartCoroutine(aiEntity.ExecuteAIAction());
    }
}
