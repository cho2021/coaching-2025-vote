#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UniRx;
using UnityEngine;

namespace DMM.Unity
{
    /// <summary>
    /// Unity Editor上でSDKを実行するためのスタブ.
    /// </summary>
    class NativePluginStub : INativePlugin
    {
        SdkSettings _sdkSettings;
        LoginInfo _loginInfo;
        SocialApiInfo _socialApiInfo;
        bool _initialized = false;

        static NativePluginStub _instance = new NativePluginStub();

        /// <summary>
        /// NativePluginStubインスタンスを取得する.
        /// </summary>
        internal static NativePluginStub instance
        {
            get
            {
                return _instance;
            }
        }

        internal static void Initialize()
        {
            _instance.ReadSdkSettings();
            SandboxLoginView.LoginAsObservable()
                .Subscribe(x =>
                {
                    _instance._loginInfo = x.Item1;
                    _instance._socialApiInfo = x.Item2;
                    _instance._initialized = true;
                }, ex => Debug.LogException(ex));
        }

        NativePluginStub()
        {
        }

        public LoginInfo loginInfo
        {
            get
            {
                if (!_initialized)
                {
                    throw new InitializationException("Initialization has not been yet completed");
                }
                return _loginInfo;
            }
        }

        public SdkSettings settings
        {
            get
            {
                if (_sdkSettings == null)
                {
                    ReadSdkSettings();
                }

                return _sdkSettings;
            }
        }

        public SocialApiInfo socialApiInfo
        {
            get
            {
                if (!_initialized)
                {
                    throw new InitializationException("Initialization has not been yet completed");
                }
                return _socialApiInfo;
            }
        }

        public CommunityInfo communityInfo {
            get {
                // Unity Editorでは常にコミュニティは無効
                return new CommunityInfo(false, null);
            }
        }

        public IObservable<WebViewEvent> OpenWebViewAsObservable(WebViewPageKind kind, string url)
        {
            return Observable.Defer<WebViewEvent>(() =>
                {
                    const string message = "OpenWebViewAsObservable is not implemented in Unity Editor";
                    Debug.LogWarning(message);
                    var result = new WebViewEvent()
                    {
                        kind = WebViewEventKind.Failed,
                        message = message,
                    };
                    return Observable.Return(result);
                });
        }

        public void OpenGameStore()
        {
            Debug.LogWarning("OpenGameStore is not implemented in Unity Editor");
        }

        public void OpenMyGames()
        {
            Debug.LogWarning("OpenMyGames is not implemented in Unity Editor");
        }

        public void OpenInformation()
        {
            Debug.LogWarning("OpenInfomation is not implemented in Unity Editor");
        }

        public void OpenTermsOfServiceView()
        {
            Debug.LogWarning("OpenTermsOfServiceView is not implemented in Unity Editor");
        }

        public void OpenCommunity()
        {
            Debug.LogWarning("OpenCommunity is not implemented in Unity Editor");
        }

        public IObservable<List<RecommendedGame>> GetRecommendedGamesAsObservable()
        {
            Debug.LogWarning("GetRecommendedGamesAsObservable is not implemented in Unity Editor");
            return Observable.Return(new List<RecommendedGame>());
        }

        public void OpenRecommendedGame(string appId)
        {
            Debug.LogWarning("OpenRecommendedGame is not implemented in Unity Editor");
        }

        public void OpenUpgradeDialogForGuest()
        {
            Debug.LogWarning("OpenUpgradeDialogForGuest is not implemented in Unity Editor");
        }

        void ReadSdkSettings()
        {
            try
            {
                var configFilePath = Application.dataPath + "/Resources/DMM/Android/res/xml/dmm_asdk_configuration.xml";

                using (var stream = new FileStream(configFilePath, FileMode.Open))
                {
                    var xDocument = XDocument.Load(stream);

                    var properties = xDocument.Elements("properties");
                    if (properties.Count() != 1)
                    {
                        throw new InitializationException("dmm_asdk_configuration.xml must have one element 'properties'");
                    }

                    var appIdSandbox = properties.First().Elements("appIdSandbox");
                    if (appIdSandbox.Count() != 1)
                    {
                        throw new InitializationException(
                            "'properties' must have one element 'appIdSandbox'");
                    }

                    var gameName = properties.First().Elements("gameName");
                    if (gameName.Count() != 1)
                    {
                        throw new InitializationException(
                            "'properties' must have one element 'gameName'");
                    }

                    var developmentMode = properties.First().Elements("developmentMode");
                    if (developmentMode.Count() != 1)
                    {
                        throw new InitializationException(
                            "'properties' must have one element 'developmentMode'");
                    }

                    var consumerKeySandbox = properties.First().Elements("consumerKeySandbox");
                    if (consumerKeySandbox.Count() != 1)
                    {
                        throw new InitializationException(
                            "'properties' must have one element 'consumerKeySandbox'");
                    }

                    var consumerSecretSandbox = properties.First().Elements("consumerSecretSandbox");
                    if (consumerSecretSandbox.Count() != 1)
                    {
                        throw new InitializationException(
                            "'properties' must have one element 'consumerSecretSandbox'");
                    }

					string oauthSignaturePublicKey = null;
					var oauthSignaturePublicKeyElement = properties.First().Elements("oauthSignaturePublicKey");
					if (oauthSignaturePublicKeyElement.Count() == 1) {
						oauthSignaturePublicKey = oauthSignaturePublicKeyElement.First().Value;
					}

                    var settings = new SdkSettings(
                                       appIdSandbox.First().Value,
                                       gameName.First().Value,
                                       developmentMode.First().Value,
                                       consumerKeySandbox.First().Value,
                                       consumerSecretSandbox.First().Value,
                                       "prod",
						               oauthSignaturePublicKey);

                    if (!settings.IsSandbox())
                    {
                        throw new InitializationException(
                            "It is possible to run on Unity Editor only in the sandbox mode");
                    }

                    _sdkSettings = settings;
                }
            }
            catch (FileNotFoundException ex)
            {
                throw new InitializationException("dmm_asdk_configuration.xml not found", ex);
            }
        }

        public IObservable<Unit> ShowToastAsObservable(string message)
        {
            Debug.LogWarning("ShowToastAsObservable is not implemented in Unity Editor, message: " + message);
            return Observable.Empty<Unit>();
        }
    }
}
#endif
