using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BattleInfo;

public class AIEntity : MonoBehaviour
{
    private List<BaseAIAction> availableActions;
    private CharacterManager excutor;
    private SkillSetSO topAttackAbility;
    public SkillSetSO TopAttackAbility{
        get {
            var attackAction = availableActions.Find(x => x.ActionPattern == AIActionPattern.ATTACK);
            if (attackAction != null) {
                attackAction.Precalculate();
                topAttackAbility = attackAction.TopAbility;
                return topAttackAbility;
            }
            return null;
        }
        private set{
            TopAttackAbility = value;
        }
    }

    public enum AutoBattleType{
        NONE,
        AUTO_NORMAL,
        AUTO_WITH_MAX_DAMAGE,
        AUTO_WITH_TOP_SCORE,
        AUTO_WITH_TOP_PRIORITY
    }
    public AutoBattleType EnemyAutoBattleMode {get;set;}

    private void Start(){
        InitializeAIEntity();
    }

    public void InitializeAIEntity(){
        availableActions = new List<BaseAIAction>();
        excutor = GetComponentInParent<CharacterManager>();
        EnemyAutoBattleMode = AutoBattleType.AUTO_WITH_MAX_DAMAGE;
        foreach(BaseAIAction action in GetComponents<BaseAIAction>()){
            action.InitializeAction();
            if(action.CanExecute()){
                availableActions.Add(action);
            }
        }
    }

    public IEnumerator ExecuteAIAction(){
        AutoBattleType autoBattleMode = excutor.BaseProp.charaType == CharaType.ENEMY?EnemyAutoBattleMode:BattleManager.Instance.HeroAutoBattleMode;
        switch(autoBattleMode){
        case AutoBattleType.AUTO_NORMAL:
            yield return StartCoroutine(ExecuteRandomAIAction());
            break;
        case AutoBattleType.AUTO_WITH_MAX_DAMAGE:
            yield return StartCoroutine(ExecuteMaxDamageAIAction());
            break;
        case AutoBattleType.AUTO_WITH_TOP_PRIORITY:
            yield return StartCoroutine(ExecuteHighestPriorityAIAction());
            break;
        case AutoBattleType.AUTO_WITH_TOP_SCORE:
            yield return StartCoroutine(ExecuteHighestScoreAIAction());
            break;
        default:
            yield return StartCoroutine(ExecuteMaxDamageAIAction());
            break;
        }
    }

    private IEnumerator ExecuteHighestPriorityAIAction(){
        BaseAIAction highestPriorityAction = availableActions[0];
        foreach(BaseAIAction action in availableActions){
            if(action.priority > highestPriorityAction.priority){
                highestPriorityAction = action;
            }
        }
        highestPriorityAction.Execute();
        yield return new WaitForSeconds(0.1f);
    }

    private IEnumerator ExecuteRandomAIAction(){
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(availableActions[UnityEngine.Random.Range(0, availableActions.Count)].Execute());
    }

    private IEnumerator ExecuteMaxDamageAIAction(){
        //find attack action in availableActions and execute it
        var attackAction = availableActions.Find(x => x.ActionPattern == AIActionPattern.ATTACK);
        if(attackAction != null){
            attackAction.Precalculate();
            StartCoroutine(attackAction.Execute());
            yield return null;
        }
    }

     private IEnumerator ExecuteSkillAIAction()
    {
        yield return null;
    }

    private IEnumerator ExecuteHighestScoreAIAction()
    {
          //find attack action in availableActions and execute it
        var attackAction = availableActions.Find(x => x.ActionPattern == AIActionPattern.ATTACK);
        if(attackAction != null){
            attackAction.Precalculate();
        }
        var moveAction = availableActions.Find(x => x.ActionPattern == AIActionPattern.MOVE);
        if(moveAction != null){
            moveAction.Precalculate();
        }
        if(attackAction != null && moveAction != null && moveAction.DamageGap!= float.MaxValue){
            if(attackAction.MaxDamage >= moveAction.DamageGap){
                StartCoroutine(attackAction.Execute());
            }else{
                StartCoroutine(moveAction.Execute());
            }
        }
        else if(attackAction != null){
            StartCoroutine(attackAction.Execute());
        }
        yield return null;
    }
}
