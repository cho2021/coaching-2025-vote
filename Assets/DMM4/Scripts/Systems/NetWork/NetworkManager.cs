using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Web;

[RequireComponent(typeof(DmmApiManager))]
[RequireComponent(typeof(BrowserManager))]


[JsonObject]
public class ErrorResponce
{
    [JsonProperty("msg")]
    public string error_message { get; set; }

    [JsonProperty("type")]
    public string error_type { get; set; }
}

public class NetworkManager : MonoBehaviour
{
    public enum RequestMethod { 
        GET,
        POST
    }

    private DmmApiManager _dmmApiManager;
    public DmmApiManager dmmApiManager
    {
        get
        {
            if (_dmmApiManager == null) _dmmApiManager = GetComponent<DmmApiManager>();
            return _dmmApiManager;
        }
    }

    string url = DefineGameData.SERVER_URL;









    /// <summary>
    /// サーバーリクエスト 型指定ない場合はResponseObjectsで返す
    /// </summary>
    public void GetResponsesFromServer(string controller, Action<ResponseObjects> onSuccess,Action<string> onError = null , Dictionary<string, string> param = null)
    {
        ResponsesFromServer<ResponseObjects>(RequestMethod.GET, controller, param, onSuccess, onError);
    }
    public void GetResponsesFromServer<T>(string controller, Action<T> onSuccess, Action<string> onError = null, Dictionary<string, string> param = null)
    {
        ResponsesFromServer<T>(RequestMethod.GET, controller, param, onSuccess, onError);
    }
    public void PostResponsesFromServer(string controller, Action<ResponseObjects> onSuccess, Action<string> onError = null, Dictionary<string, string> param = null)
    {
        ResponsesFromServer<ResponseObjects>(RequestMethod.POST, controller, param, onSuccess, onError);
    }
    public void PostResponsesFromServer<T>(string controller, Action<T> onSuccess, Action<string> onError = null, Dictionary<string, string> param = null)
    {
        ResponsesFromServer<T>(RequestMethod.POST, controller, param, onSuccess, onError);
    }
    private void ResponsesFromServer<T>(RequestMethod method, string controller, Dictionary<string, string> param = null, Action <T> onSuccess=null, Action<string> onError = null)
    {
        //URL調整する処理
        SetSessionData(url + controller,
            (adjustedUrl) =>
            {
                StartCoroutine(GetDataFromServerCorotine(method, adjustedUrl, param,
                    (str) => {
                        if(typeof(T) == typeof(string))
                        {
                            onSuccess((T)(object)str);
                        }
                        else
                        {
                            onSuccess(JsonConvert.DeserializeObject<T>(str));
                        }
                    }, onError));
            },
            () => {
                onError(DefineErrorCode.ERROR_INVALID_DATA);
            });
    }



    /// <summary>
    /// URLに必要情報を付与
    /// </summary>
    public void SetSessionData(string baseUrl, Action<string> onComplete, Action onError)
    {
        //DMM用処理
        dmmApiManager.SetURL(baseUrl, (newUrl) => {

            onComplete(newUrl);

        }, onError);

        //他プラットフォーム
        //今のところ予定なし
    }




    /// <summary>
    /// 通信共通処理
    /// </summary>
    //private IEnumerator GetDataFromServerCorotine<TResultType>(string url,Action<TResultType> onSuccess,Action<string> onError)
    private IEnumerator GetDataFromServerCorotine(RequestMethod method, string url, Dictionary<string, string> param, Action<string> onSuccess, Action<string> onError)
    {

        UnityWebRequest webRequest = new UnityWebRequest();

        switch (method) {
            case RequestMethod.POST:
                WWWForm form = new WWWForm();
                if (param != null)
                {
                    foreach (KeyValuePair<string, string> pair in param)
                    {
                        form.AddField(pair.Key, pair.Value);
                    }
                }
                webRequest = UnityWebRequest.Post(url, form);
                break;
            case RequestMethod.GET:
            default:
                if (param != null)
                {
                    foreach (KeyValuePair<string, string> pair in param)
                    {
                        url = url + (!url.Contains("?") ? "?" : "&") + pair.Key + "=" + pair.Value;
                    }
                }
                webRequest = UnityWebRequest.Get(url);
                break;
        }
        DebugLogger.Log("url " + url);

        //結果を待つ
        yield return webRequest.SendWebRequest();
        var jsonReponse = webRequest.downloadHandler.text;

        DebugLogger.Log(jsonReponse);




        if (webRequest.responseCode == DefineErrorCode.ERROE_NETWORK_MAINTENANCE)
        {
            //メンテナンス表示
            NowLoadingManager.hide();
            PopupWindowManager.PopupTitle(jsonReponse);
        }
        else if (webRequest.responseCode == DefineErrorCode.ERROE_NETWORK_SERVER)
        {
            //サーバーエラー
            NowLoadingManager.hide();
#if UNITY_EDITOR || SB
            PopupWindowManager.PopupTitle(jsonReponse);
#else
            PopupWindowManager.PopupTitle(DefineErrorCode.MESSAGE_ERROE_NETWORK_SERVER);
#endif
        }
        else if (webRequest.result != UnityWebRequest.Result.Success)
        {
            //他何かしらエラー
            if (onError == null)
            {
                DefaultErrorHandler(jsonReponse);
            }
            else
            {
                onError(webRequest.error);
            }
            //終わり メモリリーク対策
            webRequest.Dispose();
            yield break;
        }


        //アプリバージョンチェック
        if (VerCheck(jsonReponse))
        {
            yield break;
        }

        //終わり メモリリーク対策
        webRequest.Dispose();

        //OK
        onSuccess(jsonReponse);

    }




    /// <summary>
    /// ErrorHandler
    /// </summary>
    void DefaultErrorHandler(string errorInfo){
        if(errorInfo.All(char.IsNumber)){
            switch(errorInfo)
            {
                case DefineErrorCode.ERROR_DB_UPDATE:
                    break;
                case DefineErrorCode.ERROR_INVALID_DATA:
                    break;
                case DefineErrorCode.ERROR_INVALID_SCHEDULE:
                    break;
                default:
                    break;
            }

        }
        else
        {
            dmmApiManager.testDebugText("[NetworkManager]errorInfo " + errorInfo);

            NowLoadingManager.hide();

            string msg = "";
            string pop_type = DefineErrorCode.POPUP_ERROR_CLOSE;
            if (ValidateJSON(errorInfo, out msg, out pop_type))
            {
                if (DefineErrorCode.POPUP_ERROR_TITLE.ToString() == pop_type)
                {
                    PopupWindowManager.PopupTitle(msg);
                }
                else
                {
                    PopupWindowManager.Popup(msg);
                }
            }
            else
            {
                PopupWindowManager.Popup(errorInfo);
            }
        }
    } 


    /// <summary>
    /// Jsonチェックしながら分解
    /// </summary>
    public static bool ValidateJSON(string s, out string msg, out string pop_type)
    {
        try
        {
            string j = HttpUtility.UrlDecode(s);
            ErrorResponce json_data = JsonConvert.DeserializeObject<ErrorResponce>(j);
            msg = json_data.error_message;
            pop_type = json_data.error_type;
            return true;
        }
        catch (JsonReaderException ex)
        {
            msg = s;
            pop_type = DefineErrorCode.POPUP_ERROR_CLOSE;
            return false;
        }
    }

    /// <summary>
    /// アプリバージョンチェック
    /// </summary>
    private bool VerCheck(string jsonReponse)
    {
        if (jsonReponse == "[]")
        {
            return false;
        }

        SimpleResponse json_data = JsonConvert.DeserializeObject<SimpleResponse>(jsonReponse);
        if (json_data != null && json_data.ver != "" && json_data.ver != null)
        {
            if (float.Parse(json_data.ver) > float.Parse(DefineDataVersion.Version))
            {
                NowLoadingManager.hide();
                PopupWindowManager.Popup(DefineErrorCode.MESSAGE_APP_VERSION, "", "", () => {
#if UNITY_ANDROID
                    //ブラウザでひらく
                    Application.OpenURL(DefineGameData.UPDATE_URL);
#else
                    //ブラウザリロード
                    BrowserManager.webBrowserReload();
#endif
                });
                return true;
            }
        }
        return false;
    }

}
