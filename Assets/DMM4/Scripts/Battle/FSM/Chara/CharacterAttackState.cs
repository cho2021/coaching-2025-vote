using UnityEngine;
using Spine;
using System.Collections;

public class CharacterAttackState : CharacterBaseState
{
    BaseSkillSO selectedSkill;
    public CharacterAttackState(CharacterManager currentContext,ChatacterStateFactory characterStateFactory,BaseSkillSO _ability) 
    : base(currentContext,characterStateFactory){
        selectedSkill = _ability;
    }

    public override void EnterState(){
        DebugLogger.Log("Enter Chara Attack State");
        currentContext.IsStateEnd =false;
        CameraManager.Instance.SetCurrentVMToAim(selectedSkill.Excutor.transform);
        currentContext.SkeletonAnimation.AnimationState.Interrupt += OnAttackStart;
        //ÉÅÉÇÅ@ë∫è„Å@ÉÅÉCÉìÇÃtrack100ê›íËÇ…
        currentContext.SkeletonAnimation.AnimationState.SetAnimation(100, BattleInfo.AnimationState.ATTACK.ToString(),false).Complete += OnAttackComplete;
    }
    
    public override void UpdateState(){
        CheckSwitchState();
    }   

    public override void CheckSwitchState(){

    }

    public override void ExitState(){
    
    }
    
    void OnAttackStart(TrackEntry trackEntry){
        //EffectObjPool.Instance.LoadEffect(currentContext.transform,chosenAbility.excutorEffect);
        currentContext.SkeletonAnimation.AnimationState.Interrupt -= OnAttackStart;
    }

    void OnAttackComplete(TrackEntry trackEntry){
        CameraManager.Instance.SetCurrentVMToNormal();
        currentContext.IsStateEnd = true;
        trackEntry.Complete -= OnAttackComplete;
    }
}
