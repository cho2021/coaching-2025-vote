using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BattleInfo;

public abstract class BaseAIAction : MonoBehaviour
{
    public int priority;
    protected CharacterManager Excutor{get;set;}
    public SkillSetSO TopAbility{get;set;}
    public float MaxDamage{get;set;}
    public float DamageGap{get;set;}
    public abstract void InitializeAction();
    public abstract bool CanExecute();
    public abstract void Precalculate();
    public abstract IEnumerator Execute();
    public abstract void CleanUp();
    public abstract void ShowDebugInfo();
    public AIActionPattern ActionPattern;
}
