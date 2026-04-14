using Newtonsoft.Json;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WindowContentBase : UIBase
{

    public Action<string> onSuccessAction;
    public Action<string> onCancelAction;
    public Action onInitStartAction;
    public Action onInitCompleteAction;

    private CanvasStateController _canvasState;
    public CanvasStateController canvasState
    {
        get
        {
            if (_canvasState == null) _canvasState = GetComponent<CanvasStateController>();
            return _canvasState;
        }
    }
    private static GameObject _networkManagerObj;
    public static GameObject networkManagerObj
    {
        get
        {
            if (_networkManagerObj == null) _networkManagerObj = GameObject.Find("NetworkManager");
            return _networkManagerObj;
        }
    }
    private static NetworkManager _networkManager;
    public static NetworkManager networkManager
    {
        get
        {
            if (_networkManager == null) _networkManager = networkManagerObj.GetComponent<NetworkManager>();
            return _networkManager;
        }
    }






    public virtual void init()
    {
        //出てくる演出
        canvasState.PlayAnimationIn(onInitStartAction, onInitCompleteAction);
    }



    /// <summary>
    /// 閉じつつキャンセルボタン挙動あれば
    /// </summary>
    public virtual void ButtonCancel()
    {
        onCancelAction?.Invoke("");

        HideView();
    }

    /// <summary>
    /// ただ閉じるだけの部分
    /// </summary>
    public virtual void HideView(Action OnComplete=null)
    {
        NowLoadingManager.showBlockRaycast();
        canvasState.PlayAnimationOut(null, () => {
            NowLoadingManager.hide();
            OnComplete?.Invoke();
            HideToPool();
        });
    }

    public virtual void SetSuccessAction(Action<string> act)
    {
        onSuccessAction = act;
    }
    public virtual void SetCancelAction(Action<string> act)
    {
        onCancelAction = act;
    }

}
