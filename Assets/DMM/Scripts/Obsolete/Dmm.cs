using DMM.Unity.Api;
using DMM.Unity.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DMM.Unity
{
    /// <summary>
    /// DMM SDKの基本クラス
    /// このスクリプトをUnityオブジェクトのComponentに追加してSDKを初期化します。
    /// </summary>
    [Obsolete("use DMM.Unity.SdkPlugin instead.")]
    public class Dmm : MonoBehaviour
    {
        /// <summary>
        /// SDKの初期化が終了しているかどうか
        /// </summary>
        public static bool IsInitialized
        {
            get
            {
                return true;
            }
        }

        /// <summary>
        /// SDKの初期化が終了した時に実行されるイベント
        /// </summary>
        public static event EventHandler Initialized
        {
            add
            {
                value(Instance, EventArgs.Empty);
            }

            remove
            {
            }
        }

        /// <summary>
        /// リクエストAPIオブジェクトを取得します。
        /// </summary>
        public static DmmRequestApi RequestApi
        {
            get
            {
                if (requestApi == null)
                {
                    requestApi = new DmmRequestApi();
                }
                return requestApi;
            }
        }
        static DmmRequestApi requestApi { get; set; }

        /// <summary>
        /// バッチAPIオブジェクトを取得します。
        /// </summary>
        public static DmmBatchApi BatchApi
        {
            get
            {
                if (batchApi == null)
                {
                    batchApi = new DmmBatchApi();
                }
                return batchApi;
            }
        }
        static DmmBatchApi batchApi { get; set; }

        /// <summary>
        /// SDK設定を取得します。
        /// </summary>
        public static DmmSdkSettings Settings
        {
            get
            {
                return new DmmSdkSettings(SdkPlugin.settings, SdkPlugin.loginInfo, SdkPlugin.socialApiPath);
            }
        }

        static Dmm Instance { get; set; }

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject _sdkPlugin;
#endif

        void Awake()
        {
            SdkPlugin.Initialize();
            Instance = this;

#if UNITY_ANDROID && !UNITY_EDITOR
            this._sdkPlugin = new AndroidJavaObject("com.dmm.asdk.unity.DmmSdkPlugin", this.gameObject.name);
#endif
        }

        void OnDestroy()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Instance._sdkPlugin.Call("destroy");
#endif
        }




        private static bool _IsNetworkAvailable;
        private static event TaskEventHandler _TaskEventListener;

        private static Rect _WidgetRect;


        private bool isShowingMenu = false;
        private static DateTime _StUpdateTime = new DateTime();
        [SerializeField]
        private Animator animator;


        #region Property



        public static DateTime StUpdateTime
        {
            get
            {
                return _StUpdateTime;
            }
            set
            {
                _StUpdateTime = value;
            }
        }



        #endregion




        #region Network
        private void ReceiveNetwork(string json)
        {
            var obj = JsonMapper.ToObject(json);
            _IsNetworkAvailable = (bool)obj["connected"];

            if (NetworkConnectionChanged != null)
            {
                NetworkConnectionChanged(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// ネットワークが使用可能かどうかを取得します。
        /// </summary>
        public static bool IsNetworkAvailable
        {
            get
            {
                return _IsNetworkAvailable;
            }
        }

        /// <summary>
        /// ネットワークの状態が変化した時のイベント
        /// </summary>
        public static event EventHandler NetworkConnectionChanged;

        /// <summary>
        /// ネットワークエラーダイアログを表示します。
        /// </summary>
        /// <param name="title">タイトル文字列</param>
        /// <param name="message">メッセージ文字列</param>
        public static void ShowNetworkErrorDialog(string title, string message)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Instance._sdkPlugin.Call("showNetworkErrorDialog", title, message);
#endif
        }

        #endregion

        #region TaskEvent

        private void ReceiveTaskEvent(string json)
        {
            Log(json);

            //var obj = new JsonObject(json);
            var obj = JsonMapper.ToObject(json);
            var classType = (TaskEventClassType)(int)obj["classType"];
            var eventType = (TaskEventType)(int)obj["eventType"];
            var result = obj["result"];
            var error = (string)obj["error"];

            var e = new TaskEventArgs(classType, eventType);
            if (result != null)
            {
                object v = null;
                if (result.IsString)
                {
                    v = (string)result;
                }
                else if (result.IsInt)
                {
                    v = (int)result;
                }
                else if (result.IsDouble)
                {
                    v = (double)result;
                }
                else if (result.IsBoolean)
                {
                    v = (bool)result;
                }
                else if (result.IsObject)
                {
                    v = result;
                }
                else if (result.IsArray)
                {
                    v = result.Cast<JsonData>().Select(d => d.ToString()).ToArray();
                }
                e.Parameters["result"] = v;
            }
            if (error != null)
            {
                e.Parameters["error"] = error;
            }

            if (_TaskEventListener != null)
            {
                _TaskEventListener(this, e);
            }
        }

        /// <summary>
        /// タスクイベントリスナーを登録する
        /// </summary>
        /// <param name="listener">リスナー</param>
        public static void RegisterTaskEventListener(TaskEventHandler listener)
        {
            _TaskEventListener += listener;
        }

        /// <summary>
        /// タスクイベントリスナーを削除する
        /// </summary>
        /// <param name="listener">リスナー</param>
        public static void UnregisterTaskEventListener(TaskEventHandler listener)
        {
            _TaskEventListener -= listener;
        }
        #endregion

        #region MenuButton
        /// <summary>
        /// メニューボタンの表示を設定する
        /// </summary>
        /// <param name="isShow">表示フラグ</param>
        public static void ShowMenuButton(bool isShow)
        {
            if (GameObject.Find("MenuButton") == null)
            {
                return;
            }
            GameObject.Find("MenuButton").SetActive(isShow);
        }

        /// <summary>
        /// メニューボタンをフリックで表示する際の位置を設定
        /// </summary>
        /// <param name="pos">Position.</param>
        public static void SetFlickPosition(FlickPosition pos)
        {
            if (Instance.gameObject.GetComponent<TouchScript>() == null)
            {
                return;
            }
            Instance.gameObject.GetComponent<TouchScript>().setFlickPosition(pos);
        }

        public void OnClickMenuButton()
        {
            if (animator == null)
            {
                // Containerオブジェクトを取得して、そこからAnimatorコンポーネントを取得する。
                GameObject container = GameObject.Find("Container");
                animator = container.GetComponent<Animator>();
            }
            if (!isShowingMenu)
            {
                animator.SetBool("isCenter", true);
                isShowingMenu = true;
            }
            else
            {
                animator.SetBool("isCenter", false);
                isShowingMenu = false;
            }
        }
        #endregion

        #region Dialog
        /// <summary>
        /// 友だち招待ダイアログを表示する。
        /// </summary>
        public static void OpenInviteDialog()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Instance._sdkPlugin.Call("openInviteDialog");
#endif
        }

        internal static void OpenWebView(WebViewPage page, string url)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Instance._sdkPlugin.Call("openWebView", (int)page, url);
#endif
        }

        /// <summary>
        /// ゲストアカウント昇格ダイアログを表示する.
        /// </summary>
        /// <param name="page"></param>
        /// <param name="url"></param>
        internal static void OpenUpgradeDialogForGuest()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Instance._sdkPlugin.Call("openUpgradeDialogForGuest");
#endif
        }
        #endregion

        #region Widget
        private void ReceiveWidgetLayout(string json)
        {
            var obj = JsonMapper.ToObject(json);

            int left = (int)obj["left"];
            int top = (int)obj["top"];
            int right = (int)obj["right"];
            int bottom = (int)obj["bottom"];
            _WidgetRect = new Rect(left, top, right - left, bottom - top);
        }

        /// <summary>
        /// DMMウィジェット部の矩形範囲を取得します。
        /// </summary>
        public static Rect WidgetRect
        {
            get
            {
                return _WidgetRect;
            }
        }

        /// <summary>
        /// DMMウィジェットの表示
        /// </summary>
        public static void showDmmUIWidget()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // Instance._menuPlugin.Call("showDmmUIWidget");
#endif
        }

        /// <summary>
        /// DMMウィジェット部の矩形範囲を取得します。
        /// </summary>
        public static void hideDmmUIWidget(bool isGone)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // Instance._menuPlugin.Call("hideDmmUIWidget", isGone);
#endif
        }

        #endregion

        #region Log

        /// <summary>
        /// AndroidにLogを出力する
        /// </summary>
        /// <param name="log"></param>
        public static void Log(String log)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Instance != null && Instance._sdkPlugin != null)
            {
                Instance._sdkPlugin.CallStatic("log", log);
            }
#endif
        }

        /// <summary>
        /// Androidに例外ログを出力する
        /// </summary>
        /// <param name="ex"></param>
        public static void LogException(Exception ex)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Instance != null && Instance._sdkPlugin != null)
            {
                Instance._sdkPlugin.CallStatic("logException", ex.ToString());
            }
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        public static AndroidJavaObject getAndroidObj()
        {
            return Instance._sdkPlugin;
        }
#endif

        #endregion

        /// <summary>
        /// 設定情報を保持するクラス
        /// </summary>
        [Obsolete("use DMM.Unity.SdkPlugin instead.")]
        public class DmmSdkSettings
        {
            internal DmmSdkSettings()
            {
            }

            /// <summary>
            /// アプリID
            /// </summary>
            public string AppId { get; internal set; }
            /// <summary>
            /// ゲーム名
            /// </summary>
            public string GameName { get; internal set; }
            /// <summary>
            /// 開発モード
            /// </summary>
            public DevelopmentMode DevelopmentMode { get; internal set; }
            /// <summary>
            /// 成人向けかどうか
            /// </summary>
            public bool IsAdult { get; set; }
            /// <summary>
            /// ユーザーID
            /// </summary>
            public String UserId { get; set; }
            /// <summary>
            /// エクスポロイトID
            /// </summary>
            public String ExploitId { get; set; }

            internal DmmSdkSettings(SdkSettings settings, LoginInfo loginInfo, SocialApiInfo socialApiInfo)
            {
                AppId = settings.appId;
                GameName = settings.gameName;
                switch (settings.developmentMode)
                {
                case "sandbox":
                    DevelopmentMode = DevelopmentMode.Sandbox;
                    break;

                case "release":
                    DevelopmentMode = DevelopmentMode.Release;
                    break;

                case "guest_sandbox":
                    DevelopmentMode = DevelopmentMode.GuestSandbox;
                    break;

                case "guest_release":
                    DevelopmentMode = DevelopmentMode.GuestRelease;
                    break;

                default:
                    DevelopmentMode = DevelopmentMode.Sandbox;
                    break;
                }
                IsAdult = socialApiInfo.adult;
                UserId = loginInfo.userId;
                ExploitId = loginInfo.exploitId;
            }
        }

        [Obsolete("use DMM.Unity.SdkPlugin instead.")]
        internal class SocialApiEndpointConfig
        {
            public String Host { get; set; }
            public String Endpoint { get; set; }
            public String Scheme { get; set; }
        }

    }

    /// <summary>
    /// タスクイベントハンドラ
    /// </summary>
    /// <param name="sender">イベント発生元(Dmmクラス)</param>
    /// <param name="e">イベントオブジェクト</param>
    [Obsolete("use DMM.Unity.SdkPlugin instead.")]
    public delegate void TaskEventHandler(object sender, TaskEventArgs e);

    /// <summary>
    /// タスクイベントのイベントオブジェクト
    /// </summary>
    [Obsolete("use DMM.Unity.SdkPlugin instead.")]
    public class TaskEventArgs : EventArgs
    {
        /// <summary>
        /// イベントのクラスタイプ
        /// </summary>
        public TaskEventClassType ClassType { get; private set; }

        /// <summary>
        /// イベントタイプ
        /// </summary>
        public TaskEventType EventType { get; private set; }

        internal IDictionary<String, object> Parameters { get; private set; }

        /// <summary>
        /// イベントタイプがCloseの場合、結果を返します。
        /// </summary>
        public object Result
        {
            get
            {
                object v;
                if (this.Parameters.TryGetValue("result", out v))
                {
                    return v;
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// イベントタイプがErrorの場合、発生した例外を返します。
        /// </summary>
        public Exception Error
        {
            get
            {
                object v;
                if (this.Parameters.TryGetValue("error", out v))
                {
                    return new Exception((string)v);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="classType">クラスタイプ</param>
        /// <param name="eventType">イベントタイプ</param>
        public TaskEventArgs(TaskEventClassType classType, TaskEventType eventType)
        {
            this.ClassType = classType;
            this.EventType = eventType;

            this.Parameters = new Dictionary<String, object>();
        }
    }

    [Obsolete("use DMM.Unity.SdkPlugin instead.")]
    internal enum WebViewPage : int
    {
        /// <summary>
        /// プロフィール設定画面
        /// </summary>
        Profile = 1,
        /// <summary>
        /// サポート画面
        /// </summary>
        Support = 2,
        /// <summary>
        /// お問い合わせ画面
        /// </summary>
        Inquiry = 3,
        /// <summary>
        /// 設定画面
        /// </summary>
        Setting = 4,
        /// <summary>
        /// 友だち招待画面
        /// </summary>
        Invite = 5,
        /// <summary>
        /// 支払画面
        /// </summary>
        Payment = 6,
        /// <summary>
        /// ポイント確認画面
        /// </summary>
        Point = 7,
    }

    /// <summary>
    /// タスクイベントクラス
    /// </summary>
    [Obsolete("use DMM.Unity.SdkPlugin instead.")]
    public enum TaskEventClassType
    {
        /// <summary>
        /// プロフィール設定画面
        /// </summary>
        ProfileDialog = 0x101,
        /// <summary>
        /// 友だち招待画面
        /// </summary>
        InviteDialog = 0x102,
        /// <summary>
        /// 支払画面
        /// </summary>
        PaymentDialog = 0x103,
        /// <summary>
        /// 設定画面
        /// </summary>
        SettingDialog = 0x104,
        /// <summary>
        /// サポート画面
        /// </summary>
        SupportDialog = 0x105,
        /// <summary>
        /// お問い合せ画面
        /// </summary>
        InquiryDialog = 0x106,
        /// <summary>
        /// ポイント確認画面
        /// </summary>
        PointDialog = 0x107,
        /// <summary>
        /// 起動画面(ゲーム起動時には終了しているので、通常使用されません)
        /// </summary>
        Splash = 0x110,
        /// <summary>
        /// メニュー画面
        /// </summary>
        MainMenu = 0x111,
    }

    /// <summary>
    /// タスクイベントタイプ
    /// </summary>
    [Obsolete("use DMM.Unity.SdkPlugin instead.")]
    public enum TaskEventType
    {
        /// <summary>
        /// 画面が開かれた
        /// </summary>
        Open = 0x101,
        /// <summary>
        /// 画面が閉じられた
        ///
        /// </summary>
        Close = 0x102,
        /// <summary>
        /// ユーザーによりキャンセルされた
        /// </summary>
        Cancel = 0x103,
        /// <summary>
        /// エラーが発生した
        /// </summary>
        Error = 0x104,
        /// <summary>
        /// 画面が破棄された
        /// </summary>
        Destroy = 0x105,
    }

    /// <summary>
    /// 開発モード
    /// </summary>
    [Obsolete("use DMM.Unity.SdkPlugin instead.")]
    public enum DevelopmentMode
    {
        /// <summary>
        /// 開発モード
        /// </summary>
        Sandbox = 1,

        /// <summary>
        /// リリースモード
        /// </summary>
        Release = 2,

        /// <summary>
        /// ゲストプレイ可能な開発モード
        /// </summary>
        GuestSandbox = 3,

        /// <summary>
        /// ゲストプレイ可能なリリースモード
        /// </summary>
        GuestRelease = 4,
    }
}
