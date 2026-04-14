#if UNITY_EDITOR || UNITY_WEBGL
using System;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace DMM.Unity
{
    /// <summary>
    /// Unity Editorでの実行時のサンドボックス環境へのログイン画面.
    /// </summary>
    public class SandboxLoginView : MonoBehaviour
    {
        /// <summary>
        /// ログイン成功時にストリームに結果を流す.
        /// ログインせずに閉じるボタンが押された場合はLoginExceptionを流す.
        /// </summary>
        public static UniRx.IObservable<UniRx.Tuple<LoginInfo, SocialApiInfo>> LoginAsObservable()
        {
            var instance = Instantiate(Resources.Load<SandboxLoginView>("DMM/Prefabs/Sandbox Login View")) as SandboxLoginView;
            instance.transform.SetAsLastSibling();
            instance.content.SetActive(false);

            if (PlayerPrefs.HasKey(RrefKeyExploitId))
            {
                var exploitId = PlayerPrefs.GetString(RrefKeyExploitId);
                if (!string.IsNullOrEmpty(exploitId))
                {
                    return GetConfig()
                        .SelectMany(socialApiInfo => CheckUser(exploitId).Select(loginInfo => UniRx.Tuple.Create(loginInfo, socialApiInfo)))
                        .ObserveOnMainThread()
                        .Catch((Exception ex) =>
                        {
                            instance.messageText.text = ex.Message;
                            return instance.ReadyToInputAsObservable();
                        })
                        .Finally(() => Destroy(instance.gameObject));
                }
            }

            return instance.ReadyToInputAsObservable()
                .Finally(() => Destroy(instance.gameObject));
        }

        public class LoginException : Exception
        {
            public LoginException(string message)
                : base(message)
            {
            }
        }

        public const string PrefKeySaveUserIdToggle = "DMM.Unity.SandboxLoginView.SaveUserIdToggle";
        public const string PrefKeyUserId = "DMM.Unity.SandboxLoginView.UserId";
        public const string RrefKeyExploitId = "DMM.Unity.SandboxLoginView.ExploitId";

        public GameObject content;
        public GameObject touchBlocker;

        public Button closeButton;
        public Button loginButton;
        public Text messageText;
        public InputField userIdInputField;
        public InputField passwordInputField;
        public Toggle saveUserIdToggle;

        Subject<UniRx.Tuple<LoginInfo, SocialApiInfo>> _subject = new Subject<UniRx.Tuple<LoginInfo, SocialApiInfo>>();

        void Awake()
        {
            closeButton.OnClickAsObservable()
                .Subscribe(_ =>
                {
                    _subject.OnError(new LoginException("Login Cancelled"));
                });

            loginButton.OnClickAsObservable()
                .Where(_ => !string.IsNullOrEmpty(userIdInputField.text) && !string.IsNullOrEmpty(passwordInputField.text))
                .Do(_ => touchBlocker.SetActive(true))
                .SelectMany(GetConfig())
                .ObserveOnMainThread()
                .SelectMany(socialApiInfo => Login(
                    userIdInputField.text,
                    passwordInputField.text,
                    socialApiInfo.adult)
                    .Select(exploitId => UniRx.Tuple.Create(exploitId, socialApiInfo)))
                .SelectMany(x => CheckUser(x.Item1).Select(loginInfo => UniRx.Tuple.Create(loginInfo, x.Item2)))
                .ObserveOnMainThread()
                .CatchIgnore((Exception ex) =>
                {
                    messageText.text = ex.Message;
                    touchBlocker.SetActive(false);
                })
                .Repeat()
                .Subscribe(x =>
                {
                    PlayerPrefs.SetString(RrefKeyExploitId, x.Item1.exploitId);
                    _subject.OnNext(x);
                    _subject.OnCompleted();
                });

            loginButton.OnClickAsObservable()
                .Where(_ => string.IsNullOrEmpty(userIdInputField.text) || string.IsNullOrEmpty(passwordInputField.text))
                .Subscribe(_ => messageText.text = "ユーザーIDまたはパスワードが入力されていません。");

            if (PlayerPrefs.HasKey(PrefKeySaveUserIdToggle) && PlayerPrefs.GetInt(PrefKeySaveUserIdToggle) == 1)
            {
                saveUserIdToggle.isOn = true;
                if (PlayerPrefs.HasKey(PrefKeyUserId))
                {
                    userIdInputField.text = PlayerPrefs.GetString(PrefKeyUserId);
                }
            }
        }

        void OnDestroy()
        {
            if (saveUserIdToggle.isOn)
            {
                PlayerPrefs.SetInt(PrefKeySaveUserIdToggle, 1);
                PlayerPrefs.SetString(PrefKeyUserId, userIdInputField.text);
            }
            else
            {
                PlayerPrefs.DeleteKey(PrefKeySaveUserIdToggle);
                PlayerPrefs.DeleteKey(PrefKeyUserId);
            }
            PlayerPrefs.Save();
        }

        UniRx.IObservable<UniRx.Tuple<LoginInfo, SocialApiInfo>> ReadyToInputAsObservable(string message = null)
        {
            content.SetActive(true);
            touchBlocker.SetActive(false);
            if (message != null)
            {
                messageText.text = message;
            }
            return _subject.AsObservable();
        }

        static UniRx.IObservable<SocialApiInfo> GetConfig()
        {
            return CoreApi.GetConfigAsObservable(
                SdkPlugin.settings.IsSandbox(),
                SdkPlugin.settings.consumerKey,
                SdkPlugin.settings.consumerSecret)
                .Do(x =>
                {
                    if (x.code != "ok")
                    {
                        throw new LoginException(
                            string.Format(
                                "エラーコード：{0}\n通信環境をお確かめいただき、時間をおいてやり直して下さい。[ea002]",
                                x.code));
                    }

                    if (x.result.mente.flag == 1)
                    {
                        throw new LoginException(x.result.mente.message);
                    }
                })
                .Select(x => new SocialApiInfo(
                    x.result.site == "adult",
                    x.result.social_api.scheme,
                    x.result.social_api.host,
                    x.result.social_api.endpoint))
                .Timeout(TimeSpan.FromSeconds(15.0))
                .Retry(3);

        }

        /// <summary>
        /// Exploit IDを取得する.
        /// </summary>
        static UniRx.IObservable<string> Login(string userId, string password, bool isAdult)
        {
            return CoreApi.LoginAsObservable(
                userId,
                password,
                isAdult,
                SdkPlugin.settings.consumerKey,
                SdkPlugin.settings.consumerSecret)
                .Do(x =>
                {
                    if (x.error != 0)
                    {
                        if (x.error == 500)
                        {
                            throw new LoginException(
                                string.Format(
                                    "エラーコード：{0}\nユーザーIDまたはパスワードが正しくありません。",
                                    x.error));
                        }
                        throw new LoginException(
                            string.Format(
                                "エラーコード：{0}\nログインに失敗しました。",
                                x.error));
                    }
                })
                .Select(x => x.data.uniqueId)
                .Timeout(TimeSpan.FromSeconds(15.0))
                .Retry(3);
        }

        static UniRx.IObservable<LoginInfo> CheckUser(string exploitId)
        {
            return CoreApi.CheckUserAsObservable(
                exploitId,
                SdkPlugin.settings.IsSandbox(),
                SdkPlugin.settings.consumerKey,
                SdkPlugin.settings.consumerSecret)
                .Do(x =>
                {
                    if (x.code != "ok")
                    {
                        throw new LoginException(
                            string.Format(
                                "エラーコード：{0}\n通信環境をお確かめいただき、時間をおいてやり直して下さい。[ea001]",
                                x.code));
                    }
                })
                .Select(x => new LoginInfo(
                    x.result.user_id,
                    exploitId,
                    new AccessToken(x.result.oauth_token, x.result.oauth_token_secret),
                    new SecurityToken(x.result.st, DateTime.Now)))
                .Timeout(TimeSpan.FromSeconds(15.0))
                .Retry(3);
        }
    }
}
#endif
