using UnityEngine;

public abstract class CharaEvaluator : MonoBehaviour
{
    public SkillSetSO topAbility;
    public float maxDamage;
    public abstract void Precalculate(CharacterManager excutor);
    public abstract float Evaluate();
}