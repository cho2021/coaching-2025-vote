using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;

public class InputWindowManager : CanvasManagerBase
{
    private const string _obj_name = "InputWindow";

    private static GameObject PointaLastInstantObj;

    public enum SetTextType{ 
        NONE,
        NAME,
        COMMENT
    };

    /// <summary>
    /// 表示しつつOKボタン処理も
    /// </summary>
    public static void show(SetTextType textType, Action<string> OnSuccess, Action<string> OnCancel)
    {
        PointaLastInstantObj = InstatntFront(_obj_name);
        InputWindowContent _p = PointaLastInstantObj.GetComponent<InputWindowContent>();
        _p.init(textType);
        _p.ResetInputText();

        //閉じるボタン
        _p.SetCancelAction(OnCancel);


        //OKボタン挙動
        string path = "";
        switch (textType)
        {
            case SetTextType.NAME:
            case SetTextType.COMMENT:
                path = DefineServerInfo.USERDATA_SETNAME;
                break;
        }
        if (path != "")
        {

#if UNITY_ANDROID


            //DMMのAPI
            //IDが来たら登録へ
            _p.SetSuccessAction((input_text) =>
            {
                NowLoadingManager.show();
                dmmApiManager.setInspection(
                    path, 
                    textType.ToString().ToLower(), 
                    input_text, 
                    ()=> {
                        NowLoadingManager.hide();
                        //引数は仮
                        OnSuccess(input_text); 
                    });
            });


#elif UNITY_WEBGL || UNITY_EDITOR
            _p.SetSuccessAction((input_text) =>
            {
                // コールバック
                BrowserManager.OnCompleteAction = (result) => {
                    NowLoadingManager.hide();
                    OnSuccess(result);
                };

                //ブラウザ側jsに送る
                NowLoadingManager.show();
                BrowserManager.webSetText(dmmApiManager.getDeviceId(), input_text, textType.ToString().ToLower());
            });
#endif
        }
        else
        {
            //特に通信無し
            _p.SetSuccessAction(OnSuccess);
        }
    }


    public static void hide()
    {
        PointaLastInstantObj?.GetComponent<InputWindowContent>().HideView();
    }


}
