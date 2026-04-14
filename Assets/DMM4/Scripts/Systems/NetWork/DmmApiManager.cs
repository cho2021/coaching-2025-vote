using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System;
using System.Runtime.InteropServices;
using UnityEngine.UI;
using TMPro;
using DMM.Unity;
using UniRx;
using System.Web;

[JsonObject]
public class DmmLoginJsonType
{
    [JsonProperty("login_session_id")]
    public string login_session_id { get; set; }

    [JsonProperty("ver")]
    public string ver { get; set; }
}

public class DmmApiManager : MonoBehaviour
{
    string device_id = "";
    string nickname = "";
    string app_domain = "";
    string web_domain = "";
    string galant_user_token = "";
    string cach = "";
    string session_id = "";
    string session_data = "";

    const string DEBUG_USER_TOKEN_HEAD = "debug";
    const string DEBUG_USER_CACH_HEAD = "debug";
    string DEBUG_USER_ID = "";

    const string URL_LOGIN = "login";
    const string URL_CREATE_SESSION = "create_session";
    const string URL_PURCHASE_CREATE = "purchase_create";
    const string URL_PURCHASE_CALLBACK = "purchase_callback";
    const string URL_PURCHASE_FINISH = "purchase_finish";

    const string MESSAGE_PURCHASE_SUCCESS = "購入が完了しました";
    const string MESSAGE_PURCHASE_CANCEL = "購入をキャンセルしました";
    const string MESSAGE_PURCHASE_ERROR = "購入に失敗しました";

    [SerializeField]
    private Text debugText;

    [SerializeField]
    private NetworkManager nwm;

    [Header("シーン内のNavigation Drawer.prefabをアタッチ")]
    [SerializeField]
    private GameObject NavigationDrawerPrefab;

    private GameObject NavigationDrawer;


#if UNITY_WEBGL
    //jslib
    [DllImport("__Internal")]
    private static extern string web_GetParam();
#endif


    public string getDeviceId()
    {
        return device_id;
    }



    void Awake()
    {
#if UNITY_ANDROID
        //if (NavigationDrawer == null)
        //{
        //    NavigationDrawer = Instantiate(NavigationDrawerPrefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        //    DontDestroyOnLoad(NavigationDrawer);
        //}
        if (NavigationDrawer != null)
        {
            NavigationDrawer.SetActive(true);
        }
        SdkPlugin.Initialize();
#else
        if (NavigationDrawer != null)
        {
            NavigationDrawer.SetActive(false);
        }
#endif
    }

    void Start()
    {

        if (nwm == null)
        {
            nwm = this.GetComponent<NetworkManager>();
        }

#if UNITY_EDITOR
        DEBUG_USER_ID = DmmApiManagerUserData.DEBUG_USER_ID;
#endif

        //web_quary();

        //nwm.GetUserDataByUserIdFromServer(
        //12345, (user) => {
        //    var tmp = user;
        //    debugText.text += "[GetUserDataByUserIdFromServer]device_id:" + user.device_id;
        //    debugText.text += "[GetUserDataByUserIdFromServer]user_id:" + user.user_id;
        //});


        //DmmLogin(()=> { });
    }



    /// <summary>
    /// ウェブクエリ取得
    /// </summary>
    void web_quary()
    {

        /*
cach=20200121151850
&app_domain=dmm.dmm3-sb.saikyo.biz
&web_domain=res.dmm3-sb.saikyo.biz
&device_id=2183759
&galant_user_token=bacdb108303c1c69d1f7bac109c1494e
         */
#if UNITY_ANDROID
        DebugLogger.Log("[DmmApiManager]jstest android");



#elif UNITY_EDITOR
        DebugLogger.Log("[DmmApiManager]jstest editor");

        app_domain = DefineGameData.SERVER_URL;
        web_domain = DefineGameData.SERVER_URL; //DefineGameData.RESOUCES_SERVER_URL;
        device_id = DEBUG_USER_ID;
        galant_user_token = DEBUG_USER_TOKEN_HEAD + device_id;
        cach = DEBUG_USER_CACH_HEAD + device_id;
        session_id = "unity_editor_debug";


#elif UNITY_WEBGL
        DebugLogger.Log("[DmmApiManager]web_quary");

        string tmp_query = web_GetParam();
        DebugLogger.Log("query:"+ tmp_query);

        string[] tmp_querys = tmp_query.Split("?"[0]);

        string[] querys = tmp_querys[1].Split("&"[0]);
        for (int i = 0; i < querys.Length; i++)
        {
            string[] query_datas = querys[i].Split("="[0]);
            DebugLogger.Log("query_datas["+ query_datas[0] + "]:" + query_datas[1]);
            if (query_datas[0] == "cach")
            {
                cach = query_datas[1];
            }
            else if (query_datas[0] == "app_domain")
            {
                app_domain = query_datas[1];
            }
            else if (query_datas[0] == "web_domain")
            {
                web_domain = query_datas[1];
            }
            else if (query_datas[0] == "device_id")
            {
                device_id = query_datas[1];
            }
            else if (query_datas[0] == "galant_user_token")
            {
                galant_user_token = query_datas[1];
            }
            else if (query_datas[0] == "session_id")
            {
                session_id = query_datas[1];
            }
            else if (query_datas[0] == "session_data")
            {
                session_data = query_datas[1];
            }
            

        }
#endif


        //DebugLogger.Log("[DmmApiManager]app_domain:" + app_domain);
        //DebugLogger.Log("[DmmApiManager]web_domain:" + web_domain);
        //DebugLogger.Log("[DmmApiManager]device_id:" + device_id);
        //DebugLogger.Log("[DmmApiManager]galant_user_token:" + galant_user_token);
        //DebugLogger.Log("[DmmApiManager]session_id:" + session_id);
        //DebugLogger.Log("[DmmApiManager]session_data:" + session_data);

        testDebugText("[DmmApiManager]app_domain:" + app_domain, true);
        testDebugText("[DmmApiManager]web_domain:" + web_domain);
        testDebugText("[DmmApiManager]device_id:" + device_id);
        testDebugText("[DmmApiManager]galant_user_token:" + galant_user_token);
        testDebugText("[DmmApiManager]session_id:" + session_id);


    }




    /// <summary>
    /// データ取得
    /// </summary>
    public void GetApiRequest(string controller, Action onSuccess, Action<string> onError = null)
    {
        nwm.GetResponsesFromServer<string>(controller, 
            (jsonReponse) => {
                testDebugText("[DmmApiManager][login_session_id] jsonReponse " + jsonReponse);
                if (jsonReponse != "[]")
                {
                    DmmLoginJsonType json_data = JsonConvert.DeserializeObject<DmmLoginJsonType>(jsonReponse);
                    testDebugText("[DmmApiManager][login_session_id]" + session_id);
                    if (json_data != null && json_data.login_session_id != "" && json_data.login_session_id != null)
                    {
                        session_id = json_data.login_session_id;
                    }
                    testDebugText("[DmmApiManager][login_session_id]" + session_id);

                    //アプリバージョンチェック
                    if (json_data != null && json_data.ver != "" && json_data.ver != null)
                    {
                        if (float.Parse(json_data.ver) > float.Parse(DefineDataVersion.Version))
                        {
                            NowLoadingManager.hide();
                            PopupWindowManager.Popup(DefineErrorCode.MESSAGE_APP_VERSION,"","",()=> {
#if UNITY_ANDROID
                                //ブラウザでひらく
                                Application.OpenURL(DefineGameData.UPDATE_URL);
#else
                                //ブラウザリロード
                                BrowserManager.webBrowserReload();
#endif
                            });
                            return;
                        }
                    }
                }
                onSuccess();
            },onError);
    }


    /// <summary>
    /// 手動再ログイン
    /// </summary>
    public void ReLogin(Action<string, string> OnComplete = null)
    {
        device_id = "";
        session_id = "";
        DmmLogin(() => {
            //testDebugText("[DmmApiManager][ReLogin]");
            OnComplete(device_id, session_id);
        });
    }

    /// <summary>
    /// サーバー側セッション開始用処理
    /// </summary>

    private Coroutine _api_col;
    public void DmmLogin(Action OnComplete = null)
    {

        //最後ログイン処理へ
        Action login = () => {

            //受け取ったデータをもとにログイン
            GetApiRequest(URL_LOGIN, () => {

                //ローディング解除
                NowLoadingManager.hide();

                //ログイン完了
                OnComplete();

            });

        };




        //ローディング表示予定地
        NowLoadingManager.show();



#if UNITY_ANDROID
        //AndroidはSDKからデータを取得 予定地
        //コルーチンで処理して終わればlogin()へ

        if(_api_col != null) StopCoroutine(_api_col);
        _api_col = null;
        StartCoroutine(api_col(() => {

            //認証用テキスト
            Dictionary<string, string> token = EncryptionManager.addAESEncordString(galant_user_token);

            //セッションスタート
            string login_url = URL_CREATE_SESSION;
            login_url += "?user_token=" + HttpUtility.UrlEncode(token["text"]);
            login_url += "&iv=" + token["iv"];
            GetApiRequest(login_url, () => {
                login();
            });

        }));
#else
        //WebGLはウェブクエリを受け取る
        web_quary();
        login();
#endif

    }







    /// <summary>
    /// device_idとsession_idを返す 基本これを介す
    /// </summary>
    public void GetID(Action<string, string> OnComplete = null)
    {
        if (device_id != "" && session_id != "")
        {
            OnComplete(device_id, session_id);

            //testDebugText("[DmmApiManager][GetID]cache device_id:" + device_id, true);
            //testDebugText("[DmmApiManager][GetID]cache session_id:" + session_id);
        }
        else
        {
            DmmLogin(() => {
                OnComplete(device_id, session_id);

                //testDebugText("[DmmApiManager][GetID]device_id:" + device_id, true);
                //testDebugText("[DmmApiManager][GetID]session_id:" + session_id);
            });
        }
    }

    /// <summary>
    /// url調整
    /// </summary>
    public void SetURL(string baseUrl="", Action<string> onComplete=null, Action onError=null)
    {
        GetID((string device_id, string session_id) => {
            string join = "&";
            if (!baseUrl.Contains("?")) join = "?";
            if (!baseUrl.Contains(join + "opensocial_viewer_id="))
            {
                baseUrl += join + "opensocial_viewer_id=" + device_id;
            }
            if (!baseUrl.Contains("&session_id="))
            {
                baseUrl += "&session_id=" + session_id;
            }
            if (!baseUrl.Contains("&os="))
            {
                baseUrl += "&os=" + DefineGameData.OS_TYPE;
            }

            if (device_id == "" || session_id == "")
            {
                onError();
            }
            else
            {
                onComplete(baseUrl);
            }

        });

    }








    /// <summary>
    /// Android版 api初期化待機
    /// </summary>
    /// <returns></returns>
    public IEnumerator api_col(Action onComplete)
    {

        // 自分のプロフィールを取得する
        testDebugText("[api_col]" + "before device_id: " + device_id);
        RestApiHelper.Request.GetMyProfile()
            .Subscribe(result =>
            {
                // 正常終了時の処理
                Person person = result.GetFirstEntry();
                testDebugText("[GetMyProfile]" + "ユーザーID: " + person.id);
                testDebugText("[GetMyProfile]" + "ニックネーム: " + person.nickname);
                device_id = person.id;
                nickname = person.nickname;

                }, ex =>
                {
                    // エラー時の処理
                    DebugLogger.LogException(ex);
                });


        // プロフィール取得待機
        while (device_id == "")
        {
            yield return null;//一旦抜ける
        }
        testDebugText("[api_col]" + "device_id: " + device_id);


        // URL等セット
        app_domain = DefineGameData.SERVER_URL;
        web_domain = DefineGameData.SERVER_URL;
        testDebugText("[api_col]" + "app_domain: " + app_domain);
        galant_user_token = UnityEngine.Random.Range(99, 9999999+1).ToString();
        session_id = galant_user_token;
        testDebugText("[api_col]" + "session_id: " + session_id);



        // api初期化完了

        onComplete();

        yield break;//終了
    }





    /// <summary>
    /// 課金商品購入
    /// </summary>
    /// <returns></returns>
    private Coroutine _api_purchase_col;
    public void purchaseRequest(MasterStoneModel stone_data, Action<string, string> onSuccess = null, Action<string> onError = null)
    {
#if UNITY_ANDROID
        //Android版
        if (_api_purchase_col != null) StopCoroutine(_api_purchase_col);
        _api_purchase_col = null;
        _api_purchase_col = StartCoroutine(api_purchase_col(stone_data, onSuccess, onError));

#elif UNITY_WEBGL

        //ローディング表示
        NowLoadingManager.show();

        BrowserManager.OnCompleteAction = (result)=> {
            NowLoadingManager.hide();

            //order_id付きパターン
            string order_id = "";
            if (result.Contains("---"))
            {
                result = result.Replace("---", "/");
                string[] tmp_result = result.Split("/"[0]);
                result = tmp_result[0];
                order_id = tmp_result[1];
            }

            onSuccess?.Invoke(result, order_id);
        };
        BrowserManager.OnErrorAction = (result) => {
            NowLoadingManager.hide();
            onError?.Invoke(result);
        };

        //ブラウザに送る
        string send_text = stone_data.id.ToString();
        if (stone_data.type == (int)DefineGameData.StoneType.GACHA)
        {
            //ガチャなら追加データ必要
            send_text += "@" + stone_data.type_id + "@" + stone_data.gacha_shot_type;
        }

        BrowserManager.webPurchaseCommand(send_text);
        
#endif

    }
    public IEnumerator api_purchase_col(MasterStoneModel stone_data, Action<string, string> onSuccess = null, Action<string> onError = null)
    {
        Action<bool,string,string> finishAction = (isSuccess, result, order_id) => {
            //ローディング終了
            NowLoadingManager.hide();

            // 処理完了
            if (isSuccess)
            {
                onSuccess(result, order_id);
            }
            else
            {
                onError(result);
            }
        };

        bool wait = true;

        //ローディング表示
        NowLoadingManager.show();


        //決済API 初期化
        Payment requestPayment = new Payment();

        requestPayment.callbackUrl = DefineGameData.SERVER_URL + URL_PURCHASE_CALLBACK;
        requestPayment.message = stone_data.description;

        PaymentItem item1 = new PaymentItem();
        item1.itemId = stone_data.id.ToString();
        item1.itemName = stone_data.title;
        item1.unitPrice = stone_data.price;
        item1.quantity = 1;
        item1.imageUrl = stone_data.image_url;
        item1.description = stone_data.description;
        testDebugText("[purchaseRequest]" + "callbackUrl: " + requestPayment.callbackUrl);
        testDebugText("[purchaseRequest]" + "item1.itemId: " + item1.itemId);
        testDebugText("[purchaseRequest]" + "item1.itemName: " + item1.itemName);
        testDebugText("[purchaseRequest]" + "item1.unitPrice: " + item1.unitPrice);
        testDebugText("[purchaseRequest]" + "item1.imageUrl: " + item1.imageUrl);
        testDebugText("[purchaseRequest]" + "item1.description: " + item1.description);
        requestPayment.paymentItems.Add(item1);

        string status = "0";
        Payment responsePayment = null;
        RestApiHelper.Request.PostPayment(requestPayment)
            .Subscribe(result =>
            {
                // 正常終了時の処理
                responsePayment = result.GetFirstEntry();
                testDebugText("ペイメントID: " + responsePayment.paymentId);
                testDebugText("ステータス: " + responsePayment.status);
                testDebugText("注文日時: " + responsePayment.orderedTime);

                status = responsePayment.status.ToString();
            }, ex =>
            {
                // エラー時の処理
                DebugLogger.LogException(ex);
            });

        // 結果待機
        while (status == "0")
        {
            yield return null;//一旦抜ける
        }
        testDebugText("[api_purchase_col]" + "status: " + status);


        if (status != "1")
        {
            finishAction(false, MESSAGE_PURCHASE_ERROR, "");
            yield break;
        }


        //createログの作成
        string request_url = URL_PURCHASE_CREATE;
        request_url += "?paymentId=" + HttpUtility.UrlEncode(responsePayment.paymentId);
        request_url += "&status=" + HttpUtility.UrlEncode(responsePayment.status.ToString());
        request_url += "&orderedTime=" + HttpUtility.UrlEncode(responsePayment.orderedTime.ToString());
        request_url += "&stoneid=" + HttpUtility.UrlEncode(stone_data.id.ToString());
        if (stone_data.type == (int)DefineGameData.StoneType.GACHA)
        {
            request_url += "&gacha_price=" + HttpUtility.UrlEncode(stone_data.price.ToString());
        }
        GetApiRequest(request_url, () => {

            wait = false;

        });

        // 待機
        while (wait)
        {
            yield return null;//一旦抜ける
        }


        //画面表示へ
        string confirm_status = "";
        SdkPlugin.OpenPaymentViewAsObservable(responsePayment)
        .Subscribe(resultB =>
        {
            confirm_status = resultB.kind.ToString();

        }, ex =>
        {
            // エラー時の処理
            DebugLogger.LogException(ex);
        });

#if UNITY_EDITOR
        testDebugText("[PurchaseMenu]editorでは強制で購入確定のみ");
        confirm_status = "";

        //confirmログの作成
        request_url = URL_PURCHASE_CALLBACK;
        request_url += "?paymentId=" + HttpUtility.UrlEncode(responsePayment.paymentId);
        request_url += "&status=" + 2;//callbackは2が正常らしい
        request_url += "&orderedTime=" + HttpUtility.UrlEncode(responsePayment.orderedTime.ToString());
        request_url += "&opensocial_owner_id=" + HttpUtility.UrlEncode(device_id);
        request_url += "&opensocial_viewer_id=" + HttpUtility.UrlEncode(device_id);
        request_url += "&opensocial_app_id=" + HttpUtility.UrlEncode(DefineGameData.DMM_APP_ID);
        GetApiRequest(request_url, () => {

            confirm_status = "Succeeded";

        });
#endif

        // 待機
        while (confirm_status == "")
        {
            yield return null;//一旦抜ける
        }

        // 成功以外
        if (confirm_status != "Succeeded")
        {
            switch (confirm_status)
            {
                case "Failed":
                default:
                    finishAction(false, MESSAGE_PURCHASE_ERROR, "");
                    break;
                case "Cancelled":
                    finishAction(false, MESSAGE_PURCHASE_CANCEL, "");
                    break;
            }
            yield break;//終了
        }



        //finish
        wait = true;
        request_url = URL_PURCHASE_FINISH;
        request_url += "?paymentId=" + HttpUtility.UrlEncode(responsePayment.paymentId);
        request_url += "&status=" + HttpUtility.UrlEncode(responsePayment.status.ToString());
        request_url += "&orderedTime=" + HttpUtility.UrlEncode(responsePayment.orderedTime.ToString());
        request_url += "&opensocial_owner_id=" + HttpUtility.UrlEncode(device_id);
        request_url += "&opensocial_viewer_id=" + HttpUtility.UrlEncode(device_id);
        request_url += "&opensocial_app_id=" + HttpUtility.UrlEncode(DefineGameData.DMM_APP_ID);
        if (stone_data.type == (int)DefineGameData.StoneType.GACHA)
        {
            request_url += "&type_id=" + HttpUtility.UrlEncode(stone_data.type_id.ToString());
            request_url += "&num=" + HttpUtility.UrlEncode(stone_data.gacha_shot_type.ToString());
        }
#if UNITY_EDITOR
        request_url += "&android_editor_debug=1";
#endif

        GetApiRequest(request_url, () => {

            wait = false;

        });

        // 待機
        while (wait)
        {
            yield return null;//一旦抜ける
        }


        finishAction(true, MESSAGE_PURCHASE_SUCCESS, responsePayment.paymentId);




        //終わり
        //finishAction();

        yield break;//終了
    }


    /// <summary>
    /// 自動入力文 裏でAPI通してid取得出来たらDBへ
    /// </summary>
    public void setInspection(string path, string setType, string setText, Action oncomplete)
    {
        StartCoroutine(api_inspection_col(path, setType, setText, oncomplete));

    }
    public IEnumerator api_inspection_col(string path, string setType, string setText, Action oncomplete)
    {

        //初期化
        bool waitFlg = false;

        string SetType = "";
        string textId = "";
        string appId = "";
        string authorId = "";
        string ownerId = "";
        string data = "";
        string status = "";


        //API
        RestApiHelper.Request.PostInspection(setText)
            .Subscribe(result =>
            {
                // 正常終了時の処理
                UserText userText = result.GetFirstEntry();
                //DebugLogger.Log("ユーザーテキストID: " + userText.textId);
                //DebugLogger.Log("ゲームID: " + userText.appId);
                //DebugLogger.Log("入力したユーザーのID: " + userText.authorId);
                //DebugLogger.Log("実行中ゲームの所有者ID: " + userText.ownerId);
                //DebugLogger.Log("テキスト内容: " + userText.data);
                //DebugLogger.Log("状態: " + userText.status);

                textId = userText.textId;
                appId = userText.appId;
                authorId = userText.authorId;
                ownerId = userText.ownerId;
                data = userText.data;
                status = userText.status.ToString();

            }, ex =>
            {
                // エラー時の処理
                DebugLogger.LogException(ex);
            });


        while (textId == "")
        {
            yield return null;//一旦抜ける
        }

        //finish
        waitFlg = true;

        //id等を送る
        string request_url = path;
        request_url += "?id=" + HttpUtility.UrlEncode(textId);
        request_url += "&uid=" + HttpUtility.UrlEncode(ownerId);
        request_url += "&texttype=" + HttpUtility.UrlEncode(setType);
        GetApiRequest(request_url, () => {

            waitFlg = false;

        });

        while (waitFlg)
        {
            yield return null;//一旦抜ける
        }

        oncomplete();

        yield break;//終了
    }



    /// <summary>
    /// デバッグ用テキスト処理
    /// </summary>
#if UNITY_EDITOR
#else
    [Conditional("SB")]
#endif
    public void testDebugText(string t = "", bool reset = false)
    {
#if SB || UNITY_EDITOR
        DebugLogger.Log(t);
#endif
        if (debugText != null)
        {
            if (reset) debugText.text = "";
            if (debugText.text != "") debugText.text += "\n";
            debugText.text += t;
        }
    }


}
