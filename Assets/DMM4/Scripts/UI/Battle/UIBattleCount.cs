using UnityEngine;
using TMPro;

public class UIBattleCount : UIBase
{
    [SerializeField] TMP_Text currentWave;
    [SerializeField] TMP_Text totalWave;
    [SerializeField] TMP_Text currentTurn;
    [SerializeField] TMP_Text totalTurn;

    // Start is called before the first frame update
    void Start()
    {
        currentWave.text = BattleManager.Instance.CurrentWave.ToString();
        totalWave.text = BattleManager.Instance.TotalWave.ToString();
        currentTurn.text = BattleManager.Instance.CurrentTurn.ToString();
        totalTurn.text = BattleManager.Instance.TotalTurn.ToString();
        BattleManager.Instance.OnTurnStart += UpdateCount;
    }

    public void UpdateCount(){
        currentWave.text = BattleManager.Instance.CurrentWave.ToString();
        currentTurn.text = BattleManager.Instance.CurrentTurn.ToString();
    }
}
