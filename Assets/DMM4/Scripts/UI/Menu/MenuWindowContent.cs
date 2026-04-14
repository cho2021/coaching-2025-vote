using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
[RequireComponent(typeof(CanvasStateController))]

public class MenuWindowContent : UIBase
{
    private CanvasStateController _canvasState;
    public CanvasStateController canvasState
    {
        get
        {
            if (_canvasState == null) _canvasState = GetComponent<CanvasStateController>();
            return _canvasState;
        }
    }


    public void show()
    {
        //出てくる演出
        canvasState.PlayAnimationIn();
    }

    public void ButtonClose()
    {
        HideMenu();
    }

    private void HideMenu(Action OnComplete = null)
    {
        //閉じる演出
        NowLoadingManager.showBlockRaycast();
        canvasState.PlayAnimationOut(null, () => {
            NowLoadingManager.hide();
            HideToPool();
            OnComplete?.Invoke();
        });
    }

    public void ButtonHome()
    {
        HideMenu(() => { 
            ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_HOME);
        });
    }
    public void ButtonTitle()
    {
        ScreenCanvasManager.Instance.ForcedChangeCanvas(ScreenCanvasManager.CANVAS_NAME_TITLE);
    }
    public void ButtonSetting()
    {
        NaninovelManager.Instance.ShowSettingUI();
    }
}
