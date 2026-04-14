using UnityEngine;

public abstract class BattleEndCondition : MonoBehaviour
{
    public abstract BattleResult CheckCondition();
    public abstract void Initialize();
}