using UnityEngine;

public abstract class CellEvaluator : MonoBehaviour
{
    public SkillSetSO topAbility;
    public Vector2Int minCood;
    protected float minDamage = float.MaxValue;
    public float damageGap = 0f;
    public abstract void Precalculate(CharacterManager excutor);
    public abstract float Evaluate();
}
