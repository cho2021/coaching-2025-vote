using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using static BattleInfo;

public class UICharaQueue : UIBase
{
    public static Action OnSubTurnStart;
    [SerializeField] GameObject timebarIcon;
    [SerializeField] GameObject container;
    List<RectTransform> iconTransforms;
    float _sizeDeltaX;
    float endPoint;

    void Start(){
        InitializeQueueIcons();
        BindDeleteIcon();
        BattleManager.Instance.OnSubTurnEnd += StopCharaQueue;
        BattleManager.Instance.OnTurnStart += InitializeQueueIcons;
    }

    void FixedUpdate(){
        if(BattleManager.Instance.IsProgressPause) return;
        if(iconTransforms!=null){
            for(int i=0;i<iconTransforms.Count;i++){
                if(iconTransforms[i].gameObject.activeSelf) {
                    var tmpPos = iconTransforms[i].anchoredPosition;
                    tmpPos.x -= iconSpeed * battleTimeScale;
                    iconTransforms[i].anchoredPosition = tmpPos;
                    if (iconTransforms[i].anchoredPosition.x<= endPoint) OnSubTurnStart?.Invoke();
                }
            }
        }
    }

    void StopCharaQueue(int id){
        var iconTrans = iconTransforms.Find(x => x.name == id.ToString());
        iconTrans.gameObject.SetActive(false);
    }

    public void DelteCharaQueueAtId(int id){
        var iconTrans = iconTransforms.Find(x => x.name == id.ToString());
        Destroy(iconTrans.gameObject);
        iconTransforms.Remove(iconTrans);
        var chara = BattleManager.Instance.AllCharaList.Find(x=> x.BaseProp.charaId ==id);
        BattleManager.Instance.CharaOrderList.Remove(chara);
        switch (chara.BaseProp.charaType)
        {
            case CharaType.HERO:
                BattleManager.Instance.AliveHeroList.Remove(chara);
                break;
            case CharaType.ENEMY:
                BattleManager.Instance.AliveEnemyList.Remove(chara);
                break;
        }
    }

    public void InitializeQueueIcons(){
        iconTransforms = new List<RectTransform>();
        DestoryAllChild(container.gameObject.transform);
        _sizeDeltaX = GetComponent<RectTransform>().sizeDelta.x;
        endPoint = -_sizeDeltaX / 2;
        float xOffset = _sizeDeltaX / BattleManager.Instance.CharaOrderList.Count;
        for(int i=0; i<BattleManager.Instance.CharaOrderList.Count;i++){
            GameObject icon = Instantiate(timebarIcon);
            icon.transform.SetParent(container.transform);
            icon.name = BattleManager.Instance.CharaOrderList[i].BaseProp.charaId.ToString();
            //メモ　村上　アイコンを仮アイコン向けに調整
            icon.transform.Find("Icon").GetComponent<Image>().sprite = BattleManager.Instance.CharaOrderList[i].BaseProp.queueIcon;
            icon.transform.localPosition = new Vector3(endPoint + (i+1)*xOffset,0,0);
            iconTransforms.Add(icon.GetComponent<RectTransform>());
            
        }
    }

    void BindDeleteIcon(){
        for(int i=0;i<BattleManager.Instance.AllCharaList.Count;i++){
            BattleManager.Instance.CharaOrderList[i].Status.OnDead += DelteCharaQueueAtId;
        }
    }
}
