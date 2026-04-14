using System;
using System.Linq;
using UniRx;
using UniRx.Diagnostics;
using UnityEngine;

namespace DMM.Unity
{
    public static class SdkPlugin
    {
        public static void Initialize()
        {
            InitializeIfNeeded();
        }

        public static UniRx.IObservable<WebViewEvent> OpenProfileViewAsObservable()
        {
            return nativeBridge.OpenWebViewAsObservable(WebViewPageKind.Profile, null);
        }

        public static UniRx.IObservable<WebViewEvent> OpenSupportViewAsObservable()
        {
            return nativeBridge.OpenWebViewAsObservable(WebViewPageKind.Support, null);
        }

        public static UniRx.IObservable<WebViewEvent> OpenInquiryViewAsObservable()
        {
            return nativeBridge.OpenWebViewAsObservable(WebViewPageKind.Inquiry, null);
        }

        public static UniRx.IObservable<WebViewEvent> OpenSettingsViewAsObservable()
        {
            return nativeBridge.OpenWebViewAsObservable(WebViewPageKind.Settings, null);
        }

        public static UniRx.IObservable<WebViewEvent> OpenPaymentViewAsObservable(Payment payment)
        {
            if (payment == null)
            {
                throw new ArgumentNullException("payment");
            }
            if (string.IsNullOrEmpty(payment.transactionUrl))
            {
                throw new ArgumentNullException("payment.transactionUrl must not be Null or Empty");
            }

            return nativeBridge.OpenWebViewAsObservable(WebViewPageKind.Payment, payment.transactionUrl);
        }

        public static UniRx.IObservable<WebViewEvent> OpenChargePointViewAsObservable()
        {
            return nativeBridge.OpenWebViewAsObservable(WebViewPageKind.Point, null);
        }

        /// <summary>
        /// DMMゲームストアアプリを開く.
        /// DMMゲームストアアプリがインストールされていない場合はブラウザでダウンロードページを開く.
        /// </summary>
        public static void OpenGameStore()
        {
            nativeBridge.OpenGameStore();
        }

        public static void OpenMyGames()
        {
            nativeBridge.OpenMyGames();
        }

        public static void OpenCommunity()
        {
            nativeBridge.OpenCommunity();
        }

        public static void OpenInfomation()
        {
            nativeBridge.OpenInformation();
        }

        public static void OpenTermsOfServiceView()
        {
            nativeBridge.OpenTermsOfServiceView();
        }

        public static void OpenUpgradeDialogForGuest()
        {
            nativeBridge.OpenUpgradeDialogForGuest();
        }

        /// <summary>
        /// ネイティブから取得したログイン情報
        /// </summary>
        static LoginInfo? _loginInfo;

        /// <summary>
        /// ログイン情報を取得する
        /// </summary>
        internal static LoginInfo loginInfo
        {
            get
            {
                if (_loginInfo == null)
                {
                    _loginInfo = nativeBridge.loginInfo;
                }

                return (LoginInfo)_loginInfo;
            }

            private set
            {
                _loginInfo = value;
            }
        }

        internal static void UpdateSecurityToken(SecurityToken securityToken)
        {
            _loginInfo = new LoginInfo(loginInfo.userId, loginInfo.exploitId, loginInfo.accessToken, securityToken);
        }

        /// <summary>
        /// ネイティブから取得したSDK設定
        /// </summary>
        static SdkSettings _settings;

        /// <summary>
        /// SDK設定を取得する
        /// </summary>
        public static SdkSettings settings
        {
            get
            {
                if (_settings == null)
                {
                    _settings = nativeBridge.settings;
                }

                return _settings;
            }
        }

        /// <summary>
        /// ソーシャルAPIのパスを取得する
        /// </summary>
        internal static SocialApiInfo socialApiPath
        {
            get
            {
                return nativeBridge.socialApiInfo;
            }
        }

        /// <summary>
        /// コミュニティ情報取得
        /// </summary>
        /// <value>The community info.</value>
        public static CommunityInfo communityInfo
        {
            get
            {
                return nativeBridge.communityInfo;
            }
        }

        internal static INativePlugin nativeBridge
        {
            get
            {
#if UNITY_EDITOR
                return NativePluginStub.instance;
#elif UNITY_ANDROID
                return AndroidNativePlugin.instance;
#else
                throw new InvalidOperationException("DMM Game Platform Unity SDK supports only Android or Unity Editor.");
#endif
            }
        }

        static void InitializeLogger()
        {
            // ログ出力設定
            Logger.logStream.Where(x => x.LogType != LogType.Log || settings.IsSandbox() || !settings.IsProduct())
                .Select(x =>
                {
                    var entry = new LogEntry(
                                    x.LoggerName,
                                    x.LogType,
                                    x.Timestamp,
                                    "[DMM SDK Plugin]: " + x.Message,
                                    x.Context,
                                    x.Exception,
                                    x.StackTrace,
                                    x.State);
                    return entry;
                })
                .LogToUnityDebug();
        }

        static bool _initialized = false;

        static void InitializeIfNeeded()
        {
            if (!_initialized)
            {
                JsonMapperSettings.Initialize();
                SdkPlugin.InitializeLogger();
#if UNITY_EDITOR
                NativePluginStub.Initialize();
#elif UNITY_ANDROID
                AndroidNativePlugin.Initialize();
#endif
            }
            _initialized = true;
        }
    }
}
