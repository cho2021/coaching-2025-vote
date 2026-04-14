using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;

public static class AntiCheatOperation
{
    public static ObscuredVector2Int OperationVector2IntAdd(ObscuredVector2Int a, ObscuredVector2Int b)
    {
        return new ObscuredVector2Int(a.x + b.x, a.y + b.y);
    }
}
