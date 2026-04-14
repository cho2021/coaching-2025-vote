using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class BrowserManager : MonoBehaviour
{
    public static Action<string> OnCompleteAction;
    public static Action<string> OnErrorAction;



    //ブラウザリロード
#if UNITY_ANDROID
    static void web_browser_reload()
    {
        DebugLogger.Log("!!!!!![Android]web_browser_reload!!!!!");
    }
#else
    [DllImport("__Internal")]
    private static extern void web_browser_reload();
#endif

    public static void webBrowserReload()
    {
#if UNITY_EDITOR || UNITY_ANDROID
        DebugLogger.Log("!!!!!!web_browser_reload!!!!!");

        ScreenCanvasManager.Instance.ForcedChangeCanvas(ScreenCanvasManager.CANVAS_NAME_TITLE);
#else
        web_browser_reload();
#endif
    }



    //決済
#if UNITY_ANDROID
    public static void web_purchase_command(string id)
    {
        DebugLogger.Log("!!!!!![Android]web_purchase_command[" + id + "]!!!!!");
    }
#else
    [DllImport("__Internal")]
    private static extern void web_purchase_command(string id);
#endif

    public static void webPurchaseCommand(string stone_id)
    {
#if UNITY_ANDROID
        DebugLogger.Log("!!!!!!web_purchase_command!!!!!");
#elif UNITY_EDITOR
        DebugLogger.Log("!!!!!!web_purchase_command!!!!!");
        OnErrorAction?.Invoke("can't run in editor");

        OnCompleteAction = null;
        OnErrorAction = null;
#else
        web_purchase_command(stone_id);
#endif
    }


    //ブラウザから値受け取り
    //app_data/index.phpのjsに記載
    public void unityCallback(string result)
    {
        //成功Actionを実行
        OnCompleteAction?.Invoke(result);

        OnCompleteAction = null;
        OnErrorAction = null;

    }
    public void unityCallbackFaild(string result)
    {
        //失敗Actionを実行
        OnErrorAction?.Invoke(result);

        OnCompleteAction = null;
        OnErrorAction = null;

    }


    //ダイヤ所持数リロード
    //app_data/index.phpのjsに記載
    public void updateHeaderStoneNum()
    {

        PopupWindowManager.Popup("[updateHeaderStoneNum]ブラウザからのSendMessageを受け取ったよ");

        //string post = "";
        //NetworkController.getData("mypage/mypage/getshikin", post, (getData) =>
        //{
        //    Dictionary<string, string> user_data = moldGetData(getData, "user_data");
        //    //ヘッダー部分更新
        //    memoryDataUpdate(user_data);

        //    //ガチャの場合は画面リロードしたいなあ
        //    GameObject GachaCanvas = searchChildObj(mGameCanvas, new string[] { "GachaCanvas" });
        //    if (GachaCanvas.activeSelf)
        //    {
        //        c_Gacha.ReloadAction();
        //    }

        //});

    }



    //名前入力送信
#if UNITY_ANDROID
    public static void web_setText(string uid, string str, string type)
    {
        DebugLogger.Log("!!!!!![Android]web_setText[" + uid + "][" + str + "][" + type + "]!!!!!");
    }
#else
    [DllImport("__Internal")]
    private static extern void web_setText(string uid , string str , string type);
#endif

    public static void webSetText(string user_id, string str, string type)
    {
#if UNITY_ANDROID
        //battleControllerObject.GetComponent<Inspection>().setInspection("name", str, () => { });

#elif UNITY_EDITOR
        DebugLogger.Log("!!!!!!web_setText!!!!!");
        OnCompleteAction?.Invoke("debug");
        OnCompleteAction = null;
#else
        web_setText(user_id , str, type);
#endif
    }


}
