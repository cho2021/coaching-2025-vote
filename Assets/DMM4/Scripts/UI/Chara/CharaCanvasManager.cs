using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaCanvasManager : CanvasManagerBase
{

    public override IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        yield return new WaitForSeconds(1f);

        onComplete?.Invoke();
        yield break;
    }
    public override void Free()
    {
    }




    public void ButtonCharaInfo()
    {
        ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_CHARA_INFO);
        GlobalMenuManager.Instance.GlobalMenuView(ScreenCanvasManager.CANVAS_NAME_CHARA_INFO);
    }

}
