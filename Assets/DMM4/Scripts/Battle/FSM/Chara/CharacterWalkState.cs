using UnityEngine;
using DG.Tweening;

public class CharacterWalkState : CharacterBaseState
{
    public CharacterWalkState(CharacterManager currentContext,ChatacterStateFactory characterStateFactory,Vector3 _targetPos) 
    : base(currentContext,characterStateFactory){
        targetPos = _targetPos;
    }
    Vector3 targetPos;
    public override void EnterState(){
        DebugLogger.Log("Enter Chara Walk State");
        currentContext.IsStateEnd = false;
        //ƒƒ‚@‘ºã@ƒƒCƒ“‚Ìtrack100Ý’è‚É
        currentContext.SkeletonAnimation.AnimationState.SetAnimation(100, BattleInfo.AnimationState.WALK.ToString(),true);
        currentContext.transform.DOMove(targetPos,1f).OnComplete(()=>currentContext.IsStateEnd = true);
    }
    
    public override void UpdateState(){
        CheckSwitchState();
    }

    public override void CheckSwitchState(){

    }

    public override void ExitState(){

    }
}
