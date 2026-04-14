using CodeStage.AntiCheat.ObscuredTypes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BattleInfo;


public class BaseSkillSO :ScriptableObject
{
    public CharacterManager Excutor { get; protected set; }
    //public CharacterManager MainTarget { get; protected set; }
    public List<CharacterManager> TargetList { get; protected set; }
    
    public ObscuredInt skillType;
    public ObscuredInt skillReferType1;
    public ObscuredFloat skillReferValue1;
    public ObscuredInt skillReferType2;
    public ObscuredFloat skillReferValue2;
    public ObscuredInt skillReferType3;
    public ObscuredFloat skillReferValue3;

    public ObscuredInt triggerType;
    public ObscuredInt triggerCalc;
    public ObscuredInt triggerValue;


    public ObscuredInt targetType;
    public ObscuredVector2Int[] skillRange;
    
    public bool IsSkillExecuteEnd { get; protected set; }

    //Predict
    //private ObscuredFloat totalDamage;
    //public List<CharacterManager> PrecalInflictedCharaList;
    //public List<CharacterManager> InflictedCharasList;
    //public ObscuredVector2Int PrecalTargetDir;

    #region Action
    public virtual void Init(CharacterManager chara)
    {
        Excutor = chara;
    }

    public virtual IEnumerator ExecuteSkill(List<CharacterManager> targetList)
    {
        IsSkillExecuteEnd = false;
        //MainTarget = maintarget;
        TargetList = targetList;
        //Excutor.StartCoroutine(BeforeCoroutine());
        yield return Excutor.StartCoroutine(BeforeCoroutine());
    }

    protected virtual void Start()
    {
        
    }

    protected virtual void Doing()
    {
        foreach (var target in TargetList)
        {
            if (target.Status.IsDead()) continue;
            //EffectObjPool.Instance.LoadEffect(target.transform, inflictedCharaEffect);
            target.ReceiveDamage(DamageCalculator.CalActiveSkillDamage(target, this));
        }
    }

    protected virtual void End()
    {
        if (Excutor.CurrentState != null)
        {
            Excutor.CurrentState.SwitchState(Excutor.States.Idle());
        }
        IsSkillExecuteEnd = true;
    }

    protected virtual void UnExecute()
    {
           
    }

    protected virtual void OnTriggerAct(ObscuredFloat amount)
    {
        
    }

    protected IEnumerator BeforeCoroutine()
    {
        //Excutor.CurrentState.SwitchState(Excutor.States.Walk(SkillPos));
        Start();
        //while (!Excutor.IsStateEnd) yield return null;
        Excutor.StartCoroutine(DoingCoroutine());
        yield return null;
    }
    //メモ　村上

    protected IEnumerator DoingCoroutine()
    {
        //デモ対応　Hero側だけ対応
        if (BattleManager.Instance.HeroList.Contains(Excutor))
        {
            //とりあえずキャラにタイムライン持ってもらう　デモ対応 アクセス位置を強制的に変更

            TimelineManager.TimelineAllocation allocation = new TimelineManager.TimelineAllocation();
            allocation.baseObj = Excutor.gameObject;
            allocation.targetObjs = new List<GameObject>();
            allocation.Reactions = new List<Action>();
            int i = Excutor.gameObject.GetComponent<SpineController>().accessTimelineIndex;
            List<int> testDamage = new List<int>() { 100, 125, 200 };
            foreach (var target in TargetList)
            {
                allocation.targetObjs.Add(target.gameObject);
                allocation.Reactions.Add(
                    
                    () => {
                        //ダメージ表示
                        //3回目の攻撃で死ぬように
                        //→終わり時点でOK
                        //if (i == 2)
                        //{
                        //    //target.gameObject.GetComponent<SpineController>().PlayAnimation(0, "DEAD", false);
                        //    //target.SkeletonAnimation.AnimationState.SetAnimation(100, "DEAD", false);
                        //    target.GetComponent<SpineController>().PlayAnimation(100, "DEAD", false);
                        //}
                        //else
                        {
                            //target.gameObject.GetComponent<SpineController>().PlayAnimation(0, "DAMAGE", false);
                            //target.SkeletonAnimation.AnimationState.SetAnimation(100, "DAMAGE", false);
                            target.GetComponent<SpineController>().PlayAnimation(100, "DAMAGE", false);
                        }
                        //仮ダメ処理
                        var obj = Instantiate(BattleManager.Instance.timelineManager.damageUI);
                        obj.gameObject.SetActive(true);
                        obj.Play(target.gameObject, testDamage[i]);

                    }

                    );
            }
           
            allocation.spineAnimation = Excutor.gameObject.GetComponent<Spine.Unity.SkeletonAnimation>();
            BattleManager.Instance.timelineManager.OnPlayTimeline(Excutor.gameObject.GetComponent<SpineController>().timelines[Excutor.gameObject.GetComponent<SpineController>().accessTimelineIndex++],allocation,()=> {
                Excutor.StartCoroutine(AfterCoroutine());
                //if (i == 2)
                {
                    foreach (var target in TargetList)
                    {
                        //だめーじが入ったらキャラが反応しているので、このタイミングでは演出だけ、先に内部処理だけという形にしたい（実際はダメージ表示周り反映は演出中）
                        target.Status.DealHPDamage(20);
                        //target.Status.DealHPDamage(50000);
                    }
                }
                });

        }
        else
        {
            Excutor.CurrentState.SwitchState(Excutor.States.Attack(this));
            while (!Excutor.IsStateEnd) yield return null;
            Doing();
            foreach (var target in TargetList)
            {
                //target.gameObject.GetComponent<SpineController>().PlayAnimation(0, "DAMAGE", false);

                //仮ダメージ
                target.GetComponent<SpineController>().PlayAnimation(100, "DAMAGE", false);
                var obj = Instantiate(BattleManager.Instance.timelineManager.damageUI);
                obj.gameObject.SetActive(true);
                obj.Play(target.gameObject, 100);
                target.Status.DealHPDamage(20);

            }
            Excutor.StartCoroutine(AfterCoroutine());
        }
        


       
    }

    protected IEnumerator AfterCoroutine()
    {
        //Excutor.CurrentState.SwitchState(Excutor.States.Walk(Excutor.StartPos));
        //while (!Excutor.IsStateEnd) yield return null;
        End();
        yield return null;
    }
    #endregion

    #region Get Fun

    #endregion

    #region SetFuc
    public void SetExcutor(CharacterManager _excutor)
    {
        Excutor = _excutor;
    }

    public void SetTargetList(List<CharacterManager> _targetList)
    {
        TargetList = _targetList;
    }

    //public void SetPreTargetDirection(Vector2Int _preTargetDir)
    //{
    //    PrecalTargetDir = _preTargetDir;
    //}
    
    #endregion

    #region Condition
    public virtual void OnUnitClicked() { }
    public virtual void OnUnitHighlighted() { }
    public virtual void OnUnitDehighlighted() { }
    public virtual void OnUnitDestroyed() { }
    public virtual void OnCellClicked() { }
    public virtual void OnCellSelected() { }
    public virtual void OnCellDeselected() { }
    public virtual void Display() { }
    public virtual void CleanUp() { }
    public virtual void OnAbilitySelected() { }
    public virtual void OnAbilityDeselected() { }
    public virtual void OnTurnStart() { }
    public virtual void OnTurnEnd() { }
    #endregion

    #region Calculate(deprecated)
    public virtual float PrecalculateDamage()
    {
        //totalDamage = 0f;
        //if(PrecalInflictedCharaList!=null && PrecalInflictedCharaList.Count>0 && abilityDamageType != AbilityDamageType.HEAL){
        //    foreach (var target in PrecalInflictedCharaList)
        //    {
        //        if(target.Status.IsDead()) continue;
        //        totalDamage += CalculateDamge(target);
        //    }
        //}
        return 0f;
    }

    //public virtual List<CharacterManager> CalInflictedCharas(CharacterManager target, bool isPreCal = false)
    //{
    //    if (abilityRange != null && abilityRange.Length != 0)
    //    {
    //        var charas = new List<CharacterManager>();
    //        Vector2Int targetCood;
    //        foreach (var range in abilityRange)
    //        {
    //            if (isPreCal) targetCood = AntiCheatOperation.OperationVector2IntAdd(PrecalTargetDir, range);
    //            else targetCood = AntiCheatOperation.OperationVector2IntAdd(target.CharaProp.Coord, range);
    //            if (GridManager.Instance.IsGridCellLegal(targetCood))
    //            {
    //                var targetChara = GridManager.Instance.GetCharaByTargetCoord(target, targetCood);
    //                if (targetChara == null) continue;
    //                if (targetType == TargetType.SELF && targetChara.Status.IsDead()) continue;
    //                charas.Add(targetChara);
    //            }
    //        }
    //        //add do not contain self add self
    //        if (!charas.Contains(target)) charas.Add(target);
    //        return charas;
    //    }
    //    else
    //    {
    //        return new List<CharacterManager> { target };
    //    }
    //}
    #endregion
}
