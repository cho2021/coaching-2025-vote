#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using DMM.Unity.Json;
using UniRx;
using UnityEngine;

namespace DMM.Unity
{
    /// <summary>
    /// Androidネイティブ機能との通信を行うクラス.
    /// </summary>
    class AndroidNativePlugin : MonoBehaviour, INativePlugin
    {
        static AndroidNativePlugin _instance;
        static bool _initialized = false;
        AndroidJavaObject _nativeBridge;
        Dictionary<string, Subject<WebViewEvent>> _webViewSubjects = new Dictionary<string, Subject<WebViewEvent>>();
        Dictionary<string, Subject<List<RecommendedGame>>> _getRecommendedGamesSubjects = new Dictionary<string, Subject<List<RecommendedGame>>>();
        Dictionary<string, Subject<Unit>> _showToastSubjects = new Dictionary<string, Subject<Unit>>();

        /// <summary>
        /// AndroidNativePluginインスタンスを取得する.
        /// </summary>
        public static AndroidNativePlugin instance
        {
            get
            {
                if (!_initialized)
                {
                    throw new InvalidOperationException("AndroidNativePlugin is not initialized");
                }
                return _instance;
            }
        }

        public LoginInfo loginInfo { get; private set; }

        public SdkSettings settings { get; private set; }

        public SocialApiInfo socialApiInfo { get; private set; }

        public CommunityInfo communityInfo { get; private set; }

        public UniRx.IObservable<WebViewEvent> OpenWebViewAsObservable(WebViewPageKind kind, string url)
        {
            return Observable.Defer(() =>
                {
                    var subject = new Subject<WebViewEvent>();

                    Observable.Start(() =>
                        {
                            var subjectId = Guid.NewGuid().ToString("N");
                            _webViewSubjects.Add(subjectId, subject);

                            try
                            {
                                _nativeBridge.Call("openWebView", (int)kind, url, subjectId);
                            }
                            catch (Exception ex)
                            {
                                subject.OnError(ex);
                                _webViewSubjects.Remove(subjectId);
                            }
                        }, Scheduler.MainThread).Subscribe();

                    return subject.AsObservable();
                });
        }

        public void OpenGameStore()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openGameStore");
                }, Scheduler.MainThread).Subscribe();
        }

        public void OpenMyGames()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openMyGames");
                }, Scheduler.MainThread).Subscribe();
        }

        public void OpenInformation()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openInformation");
                }, Scheduler.MainThread).Subscribe();
        }

        public void OpenCommunity()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openCommunity");
                }, Scheduler.MainThread).Subscribe();
        }

        public void OpenTermsOfServiceView()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openTermsOfService");
                }, Scheduler.MainThread).Subscribe();
        }

        public UniRx.IObservable<List<RecommendedGame>> GetRecommendedGamesAsObservable()
        {
            return Observable.Defer(() =>
                {
                    var subject = new Subject<List<RecommendedGame>>();

                    Observable.Start(() =>
                        {
                            var subjectId = Guid.NewGuid().ToString("N");
                            _getRecommendedGamesSubjects.Add(subjectId, subject);

                            try
                            {
                                _nativeBridge.Call("getRecommendedGames", subjectId);
                            }
                            catch (Exception ex)
                            {
                                subject.OnError(ex);
                                _getRecommendedGamesSubjects.Remove(subjectId);
                            }
                        }, Scheduler.MainThread).Subscribe();

                    return subject.AsObservable();
                });
        }

        public void OpenRecommendedGame(string appId)
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openRecommendedGame", appId);
                }, Scheduler.MainThread).Subscribe();
        }

        public void OpenUpgradeDialogForGuest()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openUpgradeDialogForGuest");
                }, Scheduler.MainThread).Subscribe();
        }

        internal static void Initialize()
        {
            var gameObject = new GameObject("DMM SDK Plugin Android Bridge");
            DontDestroyOnLoad(gameObject);
            var nativePlugin = gameObject.AddComponent<AndroidNativePlugin>();
            nativePlugin.SetUp();
            _instance = nativePlugin;
            _initialized = true;
        }

        AndroidNativePlugin()
        {
        }

        void SetUp()
        {
            _nativeBridge = new AndroidJavaObject("com.dmm.asdk.unity.NativePlugin", gameObject.name);
            try
            {
                _nativeBridge.Call("setUp");
                loginInfo = JsonMapper.ToObject<LoginInfo>(_nativeBridge.Call<string>("getLoginInfoAsJson"));
                settings = JsonMapper.ToObject<SdkSettings>(_nativeBridge.Call<string>("getSdkSettingsAsJson"));
                socialApiInfo = JsonMapper.ToObject<SocialApiInfo>(_nativeBridge.Call<string>("getSocialApiInfoAsJson"));
                communityInfo = JsonMapper.ToObject<CommunityInfo>(_nativeBridge.Call<string>("getCommunityInfoAsJson"));
            }
            catch
            {
                // AndroidネイティブSDK側での初期化失敗時はログインからやり直す.
                _nativeBridge.Call("reboot");
            }
        }

        void OnDestroy()
        {
            if (_nativeBridge != null)
            {
                _nativeBridge.Call("tearDown");
                _instance = null;
                _initialized = false;
            }
        }

        class WebViewResult
        {
            public string subjectId;
            public WebViewEvent webViewEvent;
        }

        void OnWebViewResult(string jsonFromAndroid)
        {
            var result = JsonMapper.ToObject<WebViewResult>(jsonFromAndroid);

            if (!_webViewSubjects.ContainsKey(result.subjectId))
            {
                return;
            }

            var subject = _webViewSubjects[result.subjectId];
            subject.OnNext(result.webViewEvent);
            subject.OnCompleted();

            _webViewSubjects.Remove(result.subjectId);
        }

        class GetRecommendedGamesResult
        {
            public string subjectId;
            public bool isError;
            public List<RecommendedGame> games;
        }

        void OnGetRecommendedGamesResult(string jsonFromAndroid)
        {
            Debug.LogWarning("OnGetRecommendedGamesResult " + jsonFromAndroid);

            var result = JsonMapper.ToObject<GetRecommendedGamesResult>(jsonFromAndroid);

            if (!_getRecommendedGamesSubjects.ContainsKey(result.subjectId))
            {
                return;
            }

            var subject = _getRecommendedGamesSubjects[result.subjectId];
            if (result.isError)
            {
                subject.OnNext(new List<RecommendedGame>());
                subject.OnCompleted();
            }
            else
            {
                subject.OnNext(result.games);
                subject.OnCompleted();
            }

            _getRecommendedGamesSubjects.Remove(result.subjectId);
        }

        public void OpenOfferWallAsDialog()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openOfferWallAsDialog");
                }, Scheduler.MainThread).Subscribe();
        }

        public void OpenOfferWallAsFullScreen()
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openOfferWallAsFullScreen");
                }, Scheduler.MainThread).Subscribe();
        }

        public void OpenBannerItem(string redirectUrl)
        {
            Observable.Start(() =>
                {
                    _nativeBridge.Call("openBannerItem", redirectUrl);
                }, Scheduler.MainThread).Subscribe();
        }

        public UniRx.IObservable<Unit> ShowToastAsObservable(string message)
        {
            return Observable.Defer(() =>
                {
                    var subject = new Subject<Unit>();

                    Observable.Start(() =>
                        {
                            var subjectId = Guid.NewGuid().ToString("N");
                            _showToastSubjects.Add(subjectId, subject);

                            try
                            {
                                _nativeBridge.Call("showToast", message, subjectId);
                            }
                            catch (Exception ex)
                            {
                                subject.OnError(ex);
                                _showToastSubjects.Remove(subjectId);
                            }
                        }, Scheduler.MainThread).Subscribe();

                    return subject.AsObservable();
                });
        }

        class ShowToastResult
        {
            public string subjectId;
        }

        void OnShowToastResult(string jsonFromAndroid)
        {
            var result = JsonMapper.ToObject<ShowToastResult>(jsonFromAndroid);

            if (!_showToastSubjects.ContainsKey(result.subjectId))
            {
                return;
            }

            var subject = _showToastSubjects[result.subjectId];
            subject.OnCompleted();

            _showToastSubjects.Remove(result.subjectId);
        }
    }
}
#endif
