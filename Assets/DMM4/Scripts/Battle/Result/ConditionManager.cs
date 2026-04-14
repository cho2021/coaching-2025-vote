using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConditionManager : MonoBehaviour
{
    List<BattleResult> battleResults = new List<BattleResult>();
    public static ConditionManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;
    }

    public BattleResult CheckCondition()
    {
        battleResults = GetComponents<BattleEndCondition>().Select(x => x.CheckCondition()).ToList();
        foreach (var result in battleResults)
        {
            if (!result.IsFinished) continue;
            return result;

        }
        return new BattleResult(false, null);
    }

    public void InitializeCondition()
    {
        var conditions = GetComponents<BattleEndCondition>();
        foreach (var condition in conditions)
        {
            condition.Initialize();
        }
    }

    public T GetCondition<T>() where T : BattleEndCondition
    {
        return GetComponents<T>().FirstOrDefault();
    } 
}
