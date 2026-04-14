using System.Collections.Generic;
using UnityEngine;

public class BattleResult : MonoBehaviour
{
    public BattleResult(bool isFinished, List<CharacterManager> winningCharas)
    {
        IsFinished = isFinished;
        WinningCharas = winningCharas;
    }

    public bool IsFinished { get; private set; }
    public bool IsWin => WinningCharas != null;
    public List<CharacterManager> WinningCharas { get; private set; }
}
