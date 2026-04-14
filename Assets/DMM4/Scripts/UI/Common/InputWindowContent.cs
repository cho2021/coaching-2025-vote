using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static InputWindowManager;

public class InputWindowContent : UIBase
{
    [SerializeField]
    InputField inputField;

    [SerializeField]
    Button buttonOk;

    private Action<string> onSuccessAction;
    private Action<string> onCancelAction;

    [SerializeField]
    GameObject[] object_by_name_type;

    [SerializeField]
    GameObject[] object_by_comment_type;

    private CanvasStateController _canvasState;
    public CanvasStateController canvasState
    {
        get
        {
            if (_canvasState == null) _canvasState = GetComponent<CanvasStateController>();
            return _canvasState;
        }
    }

    public void init(SetTextType texttype)
    {
        foreach (GameObject obj in object_by_name_type)
        {
            obj.SetActive(texttype == SetTextType.NAME);
        }
        foreach (GameObject obj in object_by_comment_type)
        {
            obj.SetActive(texttype == SetTextType.COMMENT);
        }

        //出てくる演出
        canvasState.PlayAnimationIn();
    }

    public void ButtonOK()
    {
        onSuccessAction?.Invoke(inputField.text);
        //onSuccessAction = null;
    }

    /// <summary>
    /// 閉じつつキャンセルボタン挙動あれば
    /// </summary>
    public void ButtonCancel()
    {
        onCancelAction?.Invoke(inputField.text);

        HideView();
    }

    /// <summary>
    /// ただ閉じるだけの部分
    /// </summary>
    public void HideView()
    {
        NowLoadingManager.showBlockRaycast();
        canvasState.PlayAnimationOut(null, () => {
            NowLoadingManager.hide();
            HideToPool();
        });
    }

    public void ResetInputText(string def = "")
    {
        inputField.text = def;
        ActiveOkButton();
    }

    public void SetSuccessAction(Action<string> act)
    {
        onSuccessAction = act;
    }
    public void SetCancelAction(Action<string> act)
    {
        onCancelAction = act;
    }

    public void ActiveOkButton()
    {
        buttonOk.interactable = inputField.text != "";
    }

}
