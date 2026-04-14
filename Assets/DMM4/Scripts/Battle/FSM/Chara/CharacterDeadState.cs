using UnityEngine;

public class CharacterDeadState : CharacterBaseState
{
    public CharacterDeadState(CharacterManager currentContext,ChatacterStateFactory characterStateFactory) 
    : base(currentContext,characterStateFactory){}

    public override void EnterState(){
        //ƒƒ‚@‘ºã@ƒƒCƒ“‚Ìtrack100İ’è‚É
        currentContext.SkeletonAnimation.AnimationState.SetAnimation(100, BattleInfo.AnimationState.DEAD.ToString(),false);
        //set all buff offline
    }

    public override void UpdateState(){
        CheckSwitchState();
    }

    public override void ExitState(){

    }

    public override void CheckSwitchState(){

    }
}
