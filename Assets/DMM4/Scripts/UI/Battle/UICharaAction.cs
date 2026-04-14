using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class UICharaAction : UIBase
{
    public GameObject actionBtn;
    public static Action<int> OnSkillButtonClicked;
    public ToggleGroup toggleGroup;
    // Start is called before the first frame update
    void Start()
    {
        CameraManager.Instance.OnUserCommandStart += SetSkillBtns;
        UICharaSelector.OnUserCommandEnd += (SkillSetSO selectedSkillSet)=>{ SetSkillBtns(false);};
        toggleGroup = GetComponent<ToggleGroup>();
        SetVisible(false);
    }
    
    public void SetSkillBtns(bool isCommand){
        if(isCommand){
            DestoryAllChild(transform);
            GridManager.Instance.ShowAndResetAllGrids();
            foreach(var item in BattleManager.Instance.CharaOrderList[0].BaseProp.activeSkillSets)
            {
               

                GameObject btn = Instantiate(actionBtn);
                bool canExecute = item.CanExecute();
                //btn.GetComponentInChildren<Image>().sprite = item.icon;
                btn.name = item.id.ToString();

                //メモ　村上　デモ用　画像配置
                btn.GetComponentInChildren<Image>().sprite = BattleManager.Instance.skillSprites[item.id - 1];

                var toggleItem = btn.GetComponent<Toggle>();
                var skillText = btn.GetComponentInChildren<TMP_Text>(true);
                skillText.text = item.description;
                toggleItem.group = GetComponent<ToggleGroup>();
                toggleItem.onValueChanged.AddListener((isSlected)=>{
                    if(isSlected) {
                        BattleManager.Instance.subturnSkillSets.Add(item);
                        OnSkillButtonClicked?.Invoke(item.id);
                    }
                    else{
                        GridManager.Instance.ShowAndResetAllGrids();
                        UIBattleManager.Instance.charaSelector.HideSelector();
                    }
                });
                btn.transform.SetParent(gameObject.transform);


                //メモ　村上　デモ用　画像配置
                btn.transform.localScale = Vector3.one;

                SetAbilityButtonInteractable(btn,canExecute);
            }
            SetVisible(true);
        }
        else{
            SetVisible(false);
        }
    }

    private void SetAbilityButtonInteractable(GameObject button,bool isInteractable){
        button.GetComponent<Image>().raycastTarget = isInteractable;
        var toggle = button.GetComponent<Toggle>();
        toggle.isOn = false;
        toggle.interactable = isInteractable;
    }
}
