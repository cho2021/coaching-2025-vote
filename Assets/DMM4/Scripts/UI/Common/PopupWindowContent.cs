using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PopupWindowContent : UIBase
{

    [SerializeField]
    CanvasGroup cgBlackBack;

    [SerializeField]
    Text textmesh;

    [SerializeField]
    GameObject NormalButton;

    [SerializeField]
    GameObject TitleButton;

    [SerializeField]
    GameObject CancelButton;

    [SerializeField]
    GameObject PopupTitle;


    //アイテム使用タイプ
    [SerializeField]
    GameObject ItemUse;

    [SerializeField]
    Text ItemUseText;

    [SerializeField]
    ItemUse[] ItemNums;


    //ボタン同梱タイプ
    [SerializeField]
    GameObject ButtonIn;

    [SerializeField]
    Text ButtonInText;

    [SerializeField]
    Dictionary<string,Action> ButtonInAction;

    [SerializeField]
    GameObject[] ButtonInButtons;


    private const string DefLabelNormal = "OK";
    private const string DefLabelTitle = "タイトルへ戻る";
    private const string DefLabelCancel = "NO";

    public UnityEvent OnCompleteAction;

    public enum POPUP_CASE
    {
        NORMAL,
        TITLE,
        YESNO,
        ITEMUSE,
        BUTTONIN,
    }

    private CanvasStateController _canvasState;
    public CanvasStateController canvasState
    {
        get
        {
            if (_canvasState == null) _canvasState = GetComponent<CanvasStateController>();
            return _canvasState;
        }
    }

    private void init()
    {
        cgBlackBack.alpha = 1f;
        textmesh.text = "";
        textmesh.gameObject.SetActive(false);
        textmesh.alignment = TextAnchor.UpperLeft;
        NormalButton.GetComponentInChildren<Text>().text = DefLabelNormal;
        TitleButton.GetComponentInChildren<Text>().text = DefLabelTitle;
        CancelButton.GetComponentInChildren<Text>().text = DefLabelCancel;

        NormalButton.SetActive(false);
        TitleButton.SetActive(false);
        CancelButton.SetActive(false);
        PopupTitle.SetActive(false);
        NormalButton.GetComponent<Button>().interactable = true;
        TitleButton.GetComponent<Button>().interactable = true;
        CancelButton.GetComponent<Button>().interactable = true;

        ItemUse.SetActive(false);
        ItemUseText.text = "";
        ItemUseText.gameObject.SetActive(false);
        foreach (ItemUse p in ItemNums)
        {
            p.gameObject.SetActive(false);
        }

        ButtonIn.SetActive(false);
        ButtonInText.text = "";
        ButtonInAction = new Dictionary<string, Action>();
        foreach (GameObject b in ButtonInButtons)
        {
            b.SetActive(false);
        }
    }

    public void View(POPUP_CASE popup_case)
    {
        init();

        switch (popup_case)
        {
            case POPUP_CASE.NORMAL:
                textmesh.gameObject.SetActive(true);
                NormalButton.SetActive(true);
                break;
            case POPUP_CASE.TITLE:
                textmesh.gameObject.SetActive(true);
                TitleButton.SetActive(true);
                break;
            case POPUP_CASE.YESNO:
                textmesh.gameObject.SetActive(true);
                NormalButton.SetActive(true);
                CancelButton.SetActive(true);
                break;
            case POPUP_CASE.ITEMUSE:
                textmesh.gameObject.SetActive(false);
                ItemUse.SetActive(true);
                ItemUseText.gameObject.SetActive(true);
                NormalButton.SetActive(true);
                CancelButton.SetActive(true);
                break;
            case POPUP_CASE.BUTTONIN:
                textmesh.gameObject.SetActive(false);
                ButtonIn.SetActive(true);
                NormalButton.SetActive(true);
                break;
        }

        //出てくる演出
        canvasState.PlayAnimationIn();
    }

    public void TextLayout(TextAnchor a)
    {
        textmesh.alignment = a;
    }

    public void SetMessage(string t)
    {
        textmesh.text = t;
        ItemUseText.text = t;
    }
    public void SetTitle(string t = "")
    {
        PopupTitle.GetComponentInChildren<Text>().text = t;
        PopupTitle.SetActive(t != "");
    }
    public void SetLabel(string t)
    {
        if (t != "")
        {
            NormalButton.GetComponentInChildren<Text>().text = t;
        }
    }
    public void SetCancelLabel(string t)
    {
        if (t != "")
        {
            CancelButton.GetComponentInChildren<Text>().text = t;
        }
    }
    public void SetBlackBackAlpha(float f = 1f)
    {
        cgBlackBack.alpha = f;
    }
    public void SetItemUse(List<ItemUseNode> nodes)
    {
        for (int i=0; i < nodes.Count; i++)
        {
            if (i >= ItemNums.Length)
            {
                break;
            }
            ItemNums[i].Init(nodes[i]);
        }
    }
    public void SetButtonIn(string t = "", Dictionary<string,Action> nodes = null)
    {
        ButtonInText.text = t;

        int count = 0;
        foreach (KeyValuePair<string,Action> keyValuePair in nodes)
        {
            foreach (GameObject b in ButtonInButtons)
            {
                if (b.name == count.ToString()) {
                    b.GetComponentInChildren<Text>().text = keyValuePair.Key;
                    b.GetComponent<Button>().onClick.RemoveAllListeners();
                    b.GetComponent<Button>().onClick.AddListener(()=> { keyValuePair.Value.Invoke(); });
                    b.SetActive(true);
                    break;
                }
            }
            count++;
        }

        //再計算
        ReCalcLayoutGroup(ButtonIn.transform.GetChild(0).gameObject);
        ReCalcLayoutGroup(ButtonIn);

    }
    private void ReCalcLayoutGroup(GameObject target)
    {
        VerticalLayoutGroup layoutGroup = target.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup == null) return;

        layoutGroup.CalculateLayoutInputHorizontal();
        layoutGroup.CalculateLayoutInputVertical();
        layoutGroup.SetLayoutHorizontal();
        layoutGroup.SetLayoutVertical();
    }

    public void ButtonOK()
    {
        //閉じる演出
        NowLoadingManager.showBlockRaycast();
        canvasState.PlayAnimationOut(null, () => {
            NowLoadingManager.hide();
            HideToPool();
            OnCompleteAction?.Invoke();
        });
    }
    public void ButtonCancel()
    {
        //閉じる演出
        NowLoadingManager.showBlockRaycast();
        canvasState.PlayAnimationOut(null, ()=> {
            NowLoadingManager.hide();
            HideToPool();
        });
    }

    public void TitleBack()
    {
        BrowserManager.webBrowserReload();
    }

    public void interactableOkButton(bool b)
    {
        NormalButton.GetComponent<Button>().interactable = b;
    }

}
