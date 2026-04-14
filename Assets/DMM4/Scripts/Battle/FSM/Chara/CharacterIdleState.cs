using UnityEngine;
using System;

public class CharacterIdleState : CharacterBaseState
{
    public CharacterIdleState(CharacterManager currentContext,ChatacterStateFactory characterStateFactory) 
    : base(currentContext,characterStateFactory){

    }
    
    public override void EnterState(){
        //currentContext.SkeletonAnimation.AnimationState.SetAnimation(0,BattleInfo.AnimationState.IDLE.ToString(),true);
        //メモ　村上　とりあえずSpineController経由にしてみる（やっていることはほぼ同じ）
        currentContext.GetComponent<SpineController>().PlayAnimation(100, "IDLE", true);
    }

    public override void UpdateState(){
        CheckSwitchState();
    }

    public override void ExitState(){
        
    }

    public override void CheckSwitchState(){

    }

}
