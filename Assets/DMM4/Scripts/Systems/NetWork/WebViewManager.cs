using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CanvasStateController))]

public class WebViewManager : UIBase
{
    public static WebViewManager Instance { get; private set; }

    private WebViewObject _webViewObject;
    private WebViewObject webViewObject
    {
        get
        {
            _webViewObject = GetComponent<WebViewObject>();
            if (_webViewObject == null)
            {
                gameObject.AddComponent<WebViewObject>();
                _webViewObject = GetComponent<WebViewObject>();
            }
            return _webViewObject;
        }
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
    private static GameObject _networkManagerObj;
    public static GameObject networkManagerObj
    {
        get
        {
            if (_networkManagerObj == null) _networkManagerObj = GameObject.Find("NetworkManager");
            return _networkManagerObj;
        }
    }


    private const string object_name = "WebViewWindow";
    private static GameObject pointa_LastOpenObj;

    public static GameObject Instatnt()
    {
        pointa_LastOpenObj = CanvasManagerBase.InstatntFront(object_name);
        return pointa_LastOpenObj;
    }

    void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

    }

    public void Open(string path)
    {
        string url = DefineGameData.SERVER_URL + path;

        Instatnt();

        webViewObject.Init((msg) =>
        {
            string[] arr = msg.Split('@');
            switch (arr[0])
            {
                case "move":
                    string move_canvas = arr[1];
                    Close(move_canvas);
                    break;
                case "close":
                    Close("");
                    break;
            }
        });
        // お好きなMarginにしてください

#if UNITY_ANDROID
        webViewObject.SetMargins(80, 60, 80, 120 , false);//android
#else
        webViewObject.SetMargins(80, 60, 60, 90, true);//webgl
#endif

        NowLoadingManager.showBlockRaycast();

        networkManagerObj.GetComponent<NetworkManager>().SetSessionData(url,
            (adjustedUrl) =>
            {
                DebugLogger.Log($"url: {adjustedUrl}");
                canvasState.PlayAnimationIn(null, () => {

                    // お好きなURLにしてください
                    webViewObject.LoadURL(adjustedUrl);
                    webViewObject.SetVisibility(true);
                    NowLoadingManager.hide();

                });
            },
            () => {
            });



    }


    public void Close(string move_canvas = "")
    {
        webViewObject.SetVisibility(false);
        Destroy(webViewObject);

        NowLoadingManager.showBlockRaycast();
        canvasState.PlayAnimationOut(null, () => {

            NowLoadingManager.hide();

            //一応pool内をチェックしてあったら移動
            if (move_canvas != "")
            {
                foreach (Transform child in UIObjPool.Instance.gameObject.transform)
                {
                    if (child.name == move_canvas)
                    {
                        ScreenCanvasManager.Instance.ChangeCanvas(move_canvas);
                        break;
                    }
                }
            }

            HideToPool();


        });

    }

}
