using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UniRx;

#pragma warning disable 0618
namespace DMM.Unity.Api
{
    /// <summary>
    /// DMM APIリクエストを送信するクラス
    /// </summary>
    /// <typeparam name="T">レスポンスクラス</typeparam>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public abstract class DmmRequest<T> : IDmmRequest where T : DmmResponse
    {
        /// <summary>
        /// タイムアウト値を取得・設定します。
        /// </summary>
        public int Timeout { get; set; }

        /// <summary>
        /// Contents-Typeを取得します。
        /// </summary>
        public string ContentType
        {
            get
            {
                return "application/json";
            }
        }

        /// <summary>
        /// OAuth認証の方式
        /// 2: 2-legged , 3: 3-legged
        /// </summary>
        public int AuthLegged
        {
            get
            {
                return Api.AuthLegged;
            }
        }

        public DmmApi Api { get; private set; }

        string _method;

        /// <summary>
        /// HTTPメソッドを設定・取得します
        /// </summary>
        public string Method
        {
            get
            {
                return this._method;
            }
            set
            {
                if (String.IsNullOrEmpty(value))
                {
                    throw new ArgumentException();
                }
                this._method = value.ToUpper();
            }
        }

        /// <summary>
        /// APIに送信するパラメーターを取得・設定します。
        /// </summary>
        public IDictionary<string, object> Parameters { get; private set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name='api'>
        /// API.
        /// </param>
        internal DmmRequest(DmmApi api)
        {
            this._method = "GET";
            this.Api = api;
            this.Timeout = DmmApi.DefaultTimeout;
            this.Parameters = new Dictionary<string, object>();
        }

        /**
		 * エンドポイントURLを取得する
		 * @return エンドポイント
		 */
        protected virtual UriBuilder GetBaseUri()
        {
            UriBuilder uri = new UriBuilder();
            uri.Scheme = SdkPlugin.socialApiPath.scheme;
            uri.Host = SdkPlugin.socialApiPath.host;
            uri.Path = SdkPlugin.socialApiPath.endpoint;
            return uri;
        }

        /**
		 * URLを構築する
		 * @param uri Uri.Builder
		 */
        protected abstract void BuildEndpoint(UriBuilder uri);

        /**
		 * POST / PUT時に送信するJSONを取得する
		 *
		 * @return JOSN
		 */
        protected virtual String GetJson()
        {
            if (Parameters.Count == 0)
            {
                return null;
            }
            return DMM.Unity.Json.JsonMapper.ToJson(this.Parameters);
        }

        /**
		 * HttpResponseからDmmResponseを取得する
		 *
		 * @param response HttpResponse
		 * @return DmmResponse
		 * @throws IOException 通信エラー時
		 */
        protected abstract T GetDmmResponse(RawResult result);

        protected internal TV GetParameter<TV>(string key, TV def)
        {
            object v;
            if (this.Parameters.TryGetValue(key, out v))
            {
                return (v != null) ? (TV)v : def;
            }
            else
            {
                return def;
            }
        }

        /// <summary>
        /// クエリを実行してレスポンスを取得する
        /// </summary>
        /// <returns>レスポンスオブジェクト</returns>
        public T Execute()
        {
            var settings = SdkPlugin.settings;
            var accessToken = SdkPlugin.loginInfo.accessToken;
            var oauthParams = new OAuthParams()
            {
                consumerKey = settings.consumerKey,
                consumerSecret = settings.consumerSecret,
                accessToken = accessToken,
            };

            var uri = GetBaseUri();
            BuildEndpoint(uri);

            var isPostOrPut = Method == "POST" || Method == "PUT";
            var body = isPostOrPut ? Encoding.UTF8.GetBytes(GetJson()) : null;

            Dictionary<string, string> additionalOAuthHeaderParams = null;
            if (Api.AdditionalParameters.ContainsKey("xoauth_requestor_id"))
            {
                additionalOAuthHeaderParams = new Dictionary<string, string>();
                additionalOAuthHeaderParams.Add("xoauth_requestor_id", Api.AdditionalParameters["xoauth_requestor_id"]);
            }

            return CoreApi.RawRequestAsObservable(
                Method,
                uri.Uri.ToString(),
                isPostOrPut ? null : Parameters.Select(x => new KeyValuePair<string, string>(x.Key, ToString(x.Value))),
                body == null ? null : new Dictionary<string, string>() { { "Content-Type", ContentType } },
                body,
                AuthLegged == 3 ? OAuthKind.ThreeLegged : OAuthKind.TwoLegged,
                oauthParams,
                additionalOAuthHeaderParams)
                .Timeout(TimeSpan.FromMilliseconds(Timeout))
                .Catch((HttpException ex) =>
                {
                    return Observable.Create<RawResult>(observer =>
                        {
                            if (ex.result.statusCode == 405)
                            {
                                SdkPlugin.OpenUpgradeDialogForGuest();
                            }
                            observer.OnNext(ex.result);
                            observer.OnCompleted();
                            return Disposable.Empty;
                        });
                })
                .Select(x => GetDmmResponse(x))
                .Wait();
        }

        /// <summary>
        /// APIリクエストを非同期実行します
        /// </summary>
        /// <param name="success">HTTPリクエスト成功時のコールバック。</param>
        /// <remarks>successコールバックはDmmResponse.IsSuccessがfalseの場合も呼ばれます。</remarks>
        public void ExecuteAsync(Action<T> success)
        {
            this.ExecuteAsync(success, null, null);
        }

        /// <summary>
        /// APIリクエストを非同期実行します。
        /// </summary>
        /// <param name="success">HTTPリクエスト成功時のコールバック。</param>
        /// <param name="error">通信エラー時のコールバック</param>
        /// <remarks>successコールバックはDmmResponse.IsSuccessがfalseの場合も呼ばれます。</remarks>
        public void ExecuteAsync(Action<T> success, Action<Exception> error)
        {
            this.ExecuteAsync(success, error, null);
        }

        /// <summary>
        /// APIリクエストを非同期実行します。
        /// </summary>
        /// <param name="success">HTTPリクエスト成功時のコールバック</param>
        /// <param name="error">通信エラー時のコールバック</param>
        /// <param name="complete">success、errorのいずれかが呼ばれた後に最終的に呼ばれるコールバック</param>
        /// <remarks>successコールバックはDmmResponse.IsSuccessがfalseの場合も呼ばれます。</remarks>
        public void ExecuteAsync(Action<T> success, Action<Exception> error, Action complete)
        {
            if (success == null)
            {
                throw new ArgumentNullException("success");
            }

            var settings = SdkPlugin.settings;
            var accessToken = SdkPlugin.loginInfo.accessToken;
            var oauthParams = new OAuthParams()
            {
                consumerKey = settings.consumerKey,
                consumerSecret = settings.consumerSecret,
                accessToken = accessToken,
            };

            var uri = GetBaseUri();
            BuildEndpoint(uri);

            var isPostOrPut = Method == "POST" || Method == "PUT";
            var body = isPostOrPut ? Encoding.UTF8.GetBytes(GetJson()) : null;

            Dictionary<string, string> additionalOAuthHeaderParams = null;
            if (Api.AdditionalParameters.ContainsKey("xoauth_requestor_id"))
            {
                additionalOAuthHeaderParams = new Dictionary<string, string>();
                additionalOAuthHeaderParams.Add("xoauth_requestor_id", Api.AdditionalParameters["xoauth_requestor_id"]);
            }

            CoreApi.RawRequestAsObservable(
                Method,
                uri.Uri.ToString(),
                isPostOrPut ? null : Parameters.Select(x => new KeyValuePair<string, string>(x.Key, ToString(x.Value))),
                body == null ? null : new Dictionary<string, string>() { { "Content-Type", ContentType } },
                body,
                AuthLegged == 3 ? OAuthKind.ThreeLegged : OAuthKind.TwoLegged,
                oauthParams,
                additionalOAuthHeaderParams)
                .Timeout(TimeSpan.FromMilliseconds(Timeout))
                .Catch((HttpException ex) =>
                {
                    return Observable.Create<RawResult>(observer =>
                        {
                            if (ex.result.statusCode == 405)
                            {
                                SdkPlugin.OpenUpgradeDialogForGuest();
                            }
                            observer.OnNext(ex.result);
                            observer.OnCompleted();
                            return Disposable.Empty;
                        });
                })
                .ObserveOnMainThread()
                .Do(x => success(GetDmmResponse(x)))
                .CatchIgnore((Exception ex) =>
                {
                    if (error != null)
                    {
                        error(ex);
                    }
                })
                .Finally(() =>
                {
                    if (complete != null)
                    {
                        complete();
                    }
                })
                .Subscribe();
        }

        static string ToString(object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is string)
            {
                return value as string;
            }

            if (value is IEnumerable<string>)
            {
                return JoinValues(value as IEnumerable<string>);
            }

            if (value is IEnumerable<object>)
            {
                return JoinValues(value as IEnumerable<object>);
            }

            return value.ToString();
        }

        static string JoinValues(IEnumerable<string> values)
        {
            return string.Join(",", values.ToArray());
        }

        static string JoinValues(IEnumerable<object> values)
        {
            return JoinValues(values.Select(x => ToString(x)));
        }
    }
}
#pragma warning restore 0618
