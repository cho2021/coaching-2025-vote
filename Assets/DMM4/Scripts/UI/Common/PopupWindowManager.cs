using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopupWindowManager : CanvasManagerBase
{
    private const string object_name = "PopupWindow";

    private static GameObject pointa_LastOpenObj;

    public static GameObject Instatnt()
    {
        pointa_LastOpenObj = InstatntFront(object_name);
        return pointa_LastOpenObj;
    }

    public static void Popup(string message="", string title="", string label = "", Action OnComplete=null)
    {
        PopupWindowContent _p = SetContent(PopupWindowContent.POPUP_CASE.NORMAL, message, title, label);
        _p.OnCompleteAction.AddListener(() => { OnComplete?.Invoke(); });
    }
    public static void PopupMiddleCenter(string message = "", string title = "", string label = "", Action OnComplete = null)
    {
        PopupWindowContent _p = SetContent(PopupWindowContent.POPUP_CASE.NORMAL, message, title, label);
        _p.TextLayout(TextAnchor.MiddleCenter);
        _p.OnCompleteAction.AddListener(() => { OnComplete?.Invoke(); });
    }
    public static void PopupYesNo(string message = "", string title = "", string label = "", string cancel_label = "", Action OnComplete = null)
    {
        PopupWindowContent _p = SetContent(PopupWindowContent.POPUP_CASE.YESNO, message, title, label);
        _p.SetCancelLabel(cancel_label);
        _p.OnCompleteAction.AddListener(() => { OnComplete?.Invoke(); });
    }
    public static void PopupYesNoMiddleCenter(string message = "", string title = "", string label = "", string cancel_label = "", Action OnComplete = null)
    {
        PopupWindowContent _p = SetContent(PopupWindowContent.POPUP_CASE.YESNO, message, title, label);
        _p.TextLayout(TextAnchor.MiddleCenter);
        _p.SetCancelLabel(cancel_label);
        _p.OnCompleteAction.AddListener(() => { OnComplete?.Invoke(); });
    }
    public static void PopupTitle(string message = "", string title = "", string label = "")
    {
        PopupWindowContent _p = SetContent(PopupWindowContent.POPUP_CASE.TITLE, message, title, label);
    }
    public static void PopupItemUse(string message = "", string title = "", string label = "", string cancel_label = "", List<ItemUseNode> items = null, Action OnComplete = null)
    {
        PopupWindowContent _p = SetContent(PopupWindowContent.POPUP_CASE.ITEMUSE, message, title, label);
        _p.TextLayout(TextAnchor.MiddleCenter);
        _p.SetCancelLabel(cancel_label);
        _p.SetItemUse(items);
        _p.OnCompleteAction.AddListener(() => { OnComplete?.Invoke(); });
    }

    public static void PopupButtonIn(string message = "", string title = "", string label = "", Dictionary<string,Action> nodes=null, Action OnComplete = null)
    {
        PopupWindowContent _p = SetContent(PopupWindowContent.POPUP_CASE.BUTTONIN, "", title, label);
        _p.TextLayout(TextAnchor.MiddleCenter);
        _p.SetButtonIn(message, nodes);
        _p.OnCompleteAction.AddListener(() => { OnComplete?.Invoke(); });
    }





    private static PopupWindowContent SetContent(PopupWindowContent.POPUP_CASE pop, string message = "", string title = "", string label = "")
    {
        PopupWindowContent _p = Instatnt().GetComponent<PopupWindowContent>();
        _p.View(pop);
        _p.SetMessage(message);
        _p.SetTitle(title);
        _p.SetLabel(label);
        _p.OnCompleteAction.RemoveAllListeners();
        return _p;
    }

    /// <summary>
    /// ex処理 背景の黒のalphaを変える
    /// </summary>
    public static void exChageBlackBack(float f)
    {
        pointa_LastOpenObj.GetComponent<PopupWindowContent>().SetBlackBackAlpha(f);
    }

    public static void exOkButtoninteractable(bool b)
    {
        pointa_LastOpenObj.GetComponent<PopupWindowContent>().interactableOkButton(b);
    }
}
