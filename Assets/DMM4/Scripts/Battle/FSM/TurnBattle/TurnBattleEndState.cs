using UnityEngine;
using System;

public class TurnBattleEndState : TurnBattleBaseState
{
    public bool isWin;
    public TurnBattleEndState(BattleManager currentContext,TurnBattleStateFactory characterStateFactory,bool _isWin)
    : base(currentContext,characterStateFactory){
        isWin = _isWin;
    }

    public override void EnterState(){
        DebugLogger.Log("Enter TB End State");
        CurrentContext.IsProgressPause = true;
        //メモ　村上　デモ用　勝利モーションループに変更
        //CurrentContext.ResultScreen.SetActive(true);
       
        foreach (var chara in BattleManager.Instance.AllCharaList)
        {
            if (!chara.Status.IsDead())
            {
                chara.gameObject.GetComponent<SpineController>().PlayAnimation(100, "VICTORY", true);
            }
        }
    }

    public override void UpdateState(){

    }

    public override void ExitState(){
    }

    public override void CheckSwitchState(){

    }
}
