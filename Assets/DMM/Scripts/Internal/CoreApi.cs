using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using DMM.Unity.Json;
using UniRx;
using UnityEngine.Networking;

namespace DMM.Unity
{
    /// <summary>
    /// DMMコアAPIの実行クラス
    /// </summary>
    static class CoreApi
    {
        private static readonly int BUFFER_SIZE = 1024 * 8;

        const string Endpoint = "https://www.dmm.co.jp/service/freegame/-/app/=/env=develop/";
        const string EndpointSandbox = "http://sba-netgame.dmm.com/sp/api/android";

        /// <summary>
        /// コマンド'Config.Get'を実行する
        /// </summary>
		public static UniRx.IObservable<ConfigGetResult> GetConfigAsObservable(
            bool isSandbox,
            string consumerKey,
            string consumerSecret)
        {
            return PostCommandAsObservable<ConfigGetResult>(
                "Config.Get",
                new Dictionary<string, object>(),
                isSandbox,
                consumerKey,
                consumerSecret);
        }

        /// <summary>
        /// コマンド'User.Check'を実行する
        /// </summary>
		public static UniRx.IObservable<UserCheckResult> CheckUserAsObservable(
            string exploitId,
            bool isSandbox,
            string consumerKey,
            string consumerSecret)
        {
            return PostCommandAsObservable<UserCheckResult>(
                "User.Check",
                new Dictionary<string, object>() { { "exploit_id", exploitId } },
                isSandbox,
                consumerKey,
                consumerSecret);
        }

        /// <summary>
        /// コマンド'User.St'を実行する
        /// </summary>
		public static UniRx.IObservable<UserCheckResult> UserStAsObservable(
            string exploitId,
            string appId,
            bool isSandbox,
            string consumerKey,
            string consumerSecret)
        {
            return PostCommandAsObservable<UserCheckResult>(
                "User.St",
                new Dictionary<string, object>()
                {
                    { "exploit_id", exploitId },
                    { "app_id", appId },
                },
                isSandbox,
                consumerKey,
                consumerSecret);
        }

        /// <summary>
        /// コマンドを送信する.
        /// </summary>
        /// <typeparam name="TResult">レスポンスのJSONをマッピングするクラス</typeparam>
		public static UniRx.IObservable<TResult> PostCommandAsObservable<TResult>(
            string command,
            IEnumerable<KeyValuePair<string, object>> commandParams,
            bool isSandbox,
            string consumerKey,
            string consumerSecret)
        {
            var body = new Dictionary<string, object>()
            {
                { "command", command },
                { "params", commandParams },
            };

            return RawRequestAsObservable(
                "POST",
                isSandbox ? EndpointSandbox : Endpoint,
                null,
                new Dictionary<string, string>() { { "Content-Type", "application/json" } },
                Encoding.UTF8.GetBytes(JsonMapper.ToJson(body)),
                OAuthKind.TwoLegged,
                new OAuthParams() { consumerKey = consumerKey, consumerSecret = consumerSecret },
                null)
                .Select(x => JsonMapper.ToObject<TResult>(Encoding.UTF8.GetString(x.body)));
        }

        /// <summary>
        /// サンドボックス環境にログインする
        /// </summary>
		public static UniRx.IObservable<AuthLoginSmartPhoneResult> LoginAsObservable(
            string userId,
            string password,
            bool isAdult,
            string consumerKey,
            string consumerSecret)
        {
            if (!SdkPlugin.settings.IsSandbox())
            {
                throw new InvalidOperationException("this method can be called in only sandbox mode");
            }

            var body = new Dictionary<string, string>();
            body.Add("message", "Auth.LoginSmartPhone");
            body.Add("appid", "");

            var loginParams = new Dictionary<string, object>()
            {
                { "loginId", userId },
                { "password", password },
                { "jpStatus", "1" },
                { "isAdult", isAdult ? "1" : "0" },
                { "remoteAddress", "" },
                { "loginKind", "dmmportal" },
                { "httpAcceptLanguage", "ja" },
            };
            body.Add("params", Uri.EscapeDataString(JsonMapper.ToJson(loginParams)));

            return RawRequestAsObservable(
                "POST",
                EndpointSandbox,
                null,
                new Dictionary<string, string>() { { "Content-Type", "application/x-www-form-urlencoded" } },
                Encoding.UTF8.GetBytes(string.Join("&", body.Select(x => x.Key + "=" + x.Value).ToArray())),
                OAuthKind.TwoLegged,
                new OAuthParams() { consumerKey = consumerKey, consumerSecret = consumerSecret },
                null)
                .Select(x => JsonMapper.ToObject<AuthLoginSmartPhoneResult>(Encoding.UTF8.GetString(x.body)));
        }

        /// <summary>
        /// HTTPリクエストを実効する.
        /// </summary>
        /// <param name="additionalOAuthHeaderParams">OAuthヘッダーに追加するパラメーター</param>
        public static UniRx.IObservable<RawResult> RawRequestAsObservable(
            string method,
            string url,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            IEnumerable<KeyValuePair<string, string>> headers,
            byte[] body,
            OAuthKind oauthKind,
            OAuthParams oauthParams,
            IEnumerable<KeyValuePair<string, string>> additionalOAuthHeaderParams)
        {
            return Observable.Defer(() =>
            {
                var builder = new UriBuilder(url);

                if (queryParams == null)
                {
                    queryParams = new Dictionary<string, string>();
                }
                else
                {
                    builder.Query = QueryParameterBuilder.ToQueryString(queryParams);
                }

                var uri = builder.Uri;
                var req = new UnityWebRequest(uri.AbsoluteUri);
                req.method = method;

                // Headers
                if (oauthKind != OAuthKind.None)
                {
                    req.SetRequestHeader(OAuthUtils.OAUTH_HEADER_KEY_NAME,
                        OAuthUtils.CreateAuthorizationHeaderValue(
                            oauthKind,
                            oauthParams,
                            method,
                            uri.GetLeftPart(UriPartial.Path),
                            queryParams,
                            additionalOAuthHeaderParams));
                }

                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        req.SetRequestHeader(header.Key, header.Value);
                    }
                }

                // Bodyがある場合はUploadHandlerを設定
                if (body != null)
                {
                    req.uploadHandler = new UploadHandlerRaw(body);
                }
                // DownloadHandlerを設定
                req.downloadHandler = new DownloadHandlerBuffer();

                return Observable.FromCoroutine<RawResult>(observer => GetRequestCoroutine(observer, req));
            }).SubscribeOn(Scheduler.MainThread); // UnityWebRequestはMainThreadでしかインスタンス化できないのでメインスレッドを使う
        }

        static CoreApi()
        {
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) =>
            {
                return true;
            };
        }

        private static IEnumerator GetRequestCoroutine(UniRx.IObserver<RawResult> observer, UnityWebRequest request)
        {
            yield return request.SendWebRequest();

            if (request.isHttpError)
            {
                observer.OnError(new HttpException((int)request.responseCode,
                    request.downloadHandler.data, null));
            }
            else if (request.isNetworkError)
            {
                observer.OnError(new HttpException("Connect Error"));
            }
            else
            {
                var result = new RawResult();
                result.statusCode = (int)request.responseCode;
                while (!request.downloadHandler.isDone)
                    yield return null;

                result.body = request.downloadHandler.data;
                observer.OnNext(result);
                observer.OnCompleted();
            }
            
            request.Dispose();
        }
    }
}
