using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using DMM.Unity.Json;
using UniRx;

namespace DMM.Unity
{
    /// <summary>
    /// DMM Game Platform REST API のラッパークラス.
    /// </summary>
    public static class RestApi
    {
        public static class Guid
        {
            /// <summary>
            /// ゲームを実行しているDMMユーザーのIDを示す.
            /// </summary>
            public static readonly string Me = "@me";
        }

        public static class Selector
        {
            /// <summary>
            /// guidパラメータで指定したユーザー自身のプロフィール情報が取得対象であることを示す.
            /// </summary>
            public static readonly string Self = "@self";

            /// <summary>
            /// guidパラメータで指定したユーザーの友だち情報が取得対象であることを示す.
            /// </summary>
            public static readonly string Friends = "@friends";

            /// <summary>
            /// Friendsと同じ.
            /// </summary>
            public static readonly string All = "@all";
        }

        public static class AppId
        {
            /// <summary>
            /// 実行中のゲームのIDを示す.
            /// </summary>
            public static readonly string App = "@app";
        }

        public static class MsgCollId
        {
            /// <summary>
            /// guidパラメータで指定したユーザーまたはゲームの送信コレクションリソースが生成対象であることを示す.
            /// </summary>
            public static readonly string Outbox = "@outbox";
        }

        /// <summary>
        /// People API.
        /// </summary>
        /// <param name="guid">必須. Guid.MEまたは任意のDMMユーザーID.</param>
        /// <param name="selector">必須. Selector.SELFまたはSelector.FRIENDSまたはSelector.ALL</param>
        /// <param name="pid">オプション. 任意のDMMユーザーID. selectorがSelector.FRIENDSまたはSelector.ALLの場合に指定する.</param>
        /// <param name="queryParams">オプション. クエリパラメーター.</param>
        /// <param name="oauthKind">OAuth種別</param>
		public static UniRx.IObservable<RestApiResult<Person>> GetPeopleAsObservable(
            string guid,
            string selector,
            string pid,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (string.IsNullOrEmpty(guid))
            {
                throw new ArgumentException("guid must not be Null or Empty");
            }
            if (string.IsNullOrEmpty(selector))
            {
                throw new ArgumentException("selector must not be Null or Empty");
            }
            if (oauthKind == OAuthKind.None)
            {
                throw new ArgumentException("oauthKind must not be " + OAuthKind.None);
            }

            return RequestAsObservable<Person>(
                "GET",
                "people",
                new List<string> { guid, selector, pid },
                queryParams,
                null,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Activity API.
        /// </summary>
        /// <param name="activity">記録するActivityオブジェクト</param>
        public static UniRx.IObservable<RestApiResult<Unit>> PostActivityAsObservable(
            string guid,
            string selector,
            string appId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object activity,
            OAuthKind oauthKind)
        {
            if (guid != Guid.Me)
            {
                throw new ArgumentException("guid must be " + Guid.Me);
            }
            if (selector != Selector.Self)
            {
                throw new ArgumentException("selector must be " + Selector.Self);
            }
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (activity == null)
            {
                throw new ArgumentNullException("activity");
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<Unit>(
                "POST",
                "activities",
                new List<string> { guid, selector, appId },
                queryParams,
                activity,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// AppData API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<AppDataEntry>> GetAppDataAsObservable(
            string guid,
            string selector,
            string appId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (guid != Guid.Me)
            {
                throw new ArgumentException("guid must be " + Guid.Me);
            }
            if (selector != Selector.Self)
            {
                throw new ArgumentException("selector must be " + Selector.Self);
            }
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<AppDataEntry>(
                "GET",
                "appdata",
                new List<string> { guid, selector, appId },
                queryParams,
                null,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// AppData API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Unit>> PutAppDataAsObservable(
            string guid,
            string selector,
            string appId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object entry,
            OAuthKind oauthKind)
        {
            if (guid != Guid.Me)
            {
                throw new ArgumentException("guid must be " + Guid.Me);
            }
            if (selector != Selector.Self)
            {
                throw new ArgumentException("selector must be " + Selector.Self);
            }
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<Unit>(
                "PUT",
                "appdata",
                new List<string> { guid, selector, appId },
                queryParams,
                entry,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// AppData API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<AppDataEntry>> PostAppDataAsObservable(
            string guid,
            string selector,
            string appId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object entry,
            OAuthKind oauthKind)
        {
            if (guid != Guid.Me)
            {
                throw new ArgumentException("guid must be " + Guid.Me);
            }
            if (selector != Selector.Self)
            {
                throw new ArgumentException("selector must be " + Selector.Self);
            }
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (entry == null)
            {
                throw new ArgumentNullException("entry");
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<AppDataEntry>(
                "POST",
                "appdata",
                new List<string> { guid, selector, appId },
                queryParams,
                entry,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// AppData API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Unit>> DeleteAppDataAsObservable(
            string guid,
            string selector,
            string appId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (guid != Guid.Me)
            {
                throw new ArgumentException("guid must be " + Guid.Me);
            }
            if (selector != Selector.Self)
            {
                throw new ArgumentException("selector must be " + Selector.Self);
            }
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<Unit>(
                "DELETE",
                "appdata",
                new List<string> { guid, selector, appId },
                queryParams,
                null,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Message API.
        /// </summary>
        /// <param name="message">送信するMessageオブジェクト</param>
        public static UniRx.IObservable<RestApiResult<Unit>> PostMessageAsObservable(
            string guid,
            string msgCollId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object message,
            OAuthKind oauthKind)
        {
            if (guid != Guid.Me)
            {
                throw new ArgumentException("guid must be " + Guid.Me);
            }
            if (msgCollId != MsgCollId.Outbox)
            {
                throw new ArgumentException("msgCollId must be " + MsgCollId.Outbox);
            }
            if (message == null)
            {
                throw new ArgumentNullException("message");
            }
            if (oauthKind == OAuthKind.None)
            {
                throw new ArgumentException("oauthKind must not be " + OAuthKind.None);
            }

            return RequestAsObservable<Unit>(
                "POST",
                "messages",
                new List<string> { (oauthKind == OAuthKind.TwoLegged && guid == Guid.Me) ? SdkPlugin.loginInfo.userId : guid, msgCollId },
                queryParams,
                message,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Payment API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Payment>> GetPaymentAsObservable(
            string guid,
            string selector,
            string appId,
            string paymentId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (string.IsNullOrEmpty(guid))
            {
                throw new ArgumentException("guid must not be Null or Empty");
            }
            if (guid == Guid.Me)
            {
                throw new ArgumentException("guid must not be " + Guid.Me);
            }
            if (selector != Selector.Self)
            {
                throw new ArgumentException("selector must be " + Selector.Self);
            }
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (string.IsNullOrEmpty(paymentId))
            {
                throw new ArgumentException("paymentId must not be Null or Empty");
            }
            if (oauthKind != OAuthKind.TwoLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.TwoLegged);
            }

            return RequestAsObservable<Payment>(
                "GET",
                "payment",
                new List<string> { guid, selector, appId, paymentId },
                queryParams,
                null,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Payment API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Payment>> PostPaymentAsObservable(
            string guid,
            string selector,
            string appId,
            string paymentId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object payment,
            OAuthKind oauthKind)
        {
            if (guid != Guid.Me)
            {
                throw new ArgumentException("guid must be " + Guid.Me);
            }
            if (selector != Selector.Self)
            {
                throw new ArgumentException("selector must be " + Selector.Self);
            }
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (payment == null)
            {
                throw new ArgumentNullException("payment");
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<Payment>(
                "POST",
                "payment",
                new List<string> { guid, selector, appId, paymentId },
                queryParams,
                payment,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Inspection API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<UserText>> GetInspectionAsObservable(
            string appId,
            string textId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (string.IsNullOrEmpty(textId))
            {
                throw new ArgumentException("textId must not be Null or Empty");
            }
            if (oauthKind == OAuthKind.None)
            {
                throw new ArgumentException("oauthKind must not be " + OAuthKind.None);
            }

            return RequestAsObservable<UserText>(
                "GET",
                "inspection",
                new List<string> { appId, textId },
                queryParams,
                null,
                oauthKind == OAuthKind.ThreeLegged ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Inspection API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Unit>> PutInspectionAsObservable(
            string appId,
            string textId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object userText,
            OAuthKind oauthKind)
        {
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (string.IsNullOrEmpty(textId))
            {
                throw new ArgumentException("textId must not be Null or Empty");
            }
            if (userText == null)
            {
                throw new ArgumentNullException("userText");
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<Unit>(
                "PUT",
                "inspection",
                new List<string> { appId, textId },
                queryParams,
                userText,
                oauthKind == OAuthKind.ThreeLegged ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Inspection API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<UserText>> PostInspectionAsObservable(
            string appId,
            string textId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object userText,
            OAuthKind oauthKind)
        {
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (userText == null)
            {
                throw new ArgumentNullException("userText");
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<UserText>(
                "POST",
                "inspection",
                new List<string> { appId, textId },
                queryParams,
                userText,
                oauthKind == OAuthKind.ThreeLegged ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Inspection API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Unit>> DeleteInspectionAsObservable(
            string appId,
            string textId,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (oauthKind != OAuthKind.ThreeLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.ThreeLegged);
            }

            return RequestAsObservable<Unit>(
                "DELETE",
                "inspection",
                new List<string> { appId, textId },
                queryParams,
                null,
                oauthKind == OAuthKind.ThreeLegged ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Ignorelist API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Ignorelist>> GetIgnorelistAsObservable(
            string guid,
            string selector,
            string pid,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (string.IsNullOrEmpty(guid))
            {
                throw new ArgumentException("guid must not be Null or Empty");
            }
            if (selector != Selector.All)
            {
                throw new ArgumentException("selector must be " + Selector.All);
            }
            if (oauthKind == OAuthKind.None)
            {
                throw new ArgumentException("oauthKind must not be " + OAuthKind.None);
            }

            return RequestAsObservable<Ignorelist>(
                "GET",
                "ignorelist",
                new List<string> { guid, selector, pid },
                queryParams,
                null,
                (oauthKind == OAuthKind.ThreeLegged || guid == Guid.Me) ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// Thumbnail API.
        /// </summary>
        public static UniRx.IObservable<RestApiResult<Thumbnail>> GetThumbnailAsObservable(
            string appId,
            string pid,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (appId != AppId.App)
            {
                throw new ArgumentException("appId must be " + AppId.App);
            }
            if (oauthKind == OAuthKind.None)
            {
                throw new ArgumentException("oauthKind must not be " + OAuthKind.None);
            }

            return RequestAsObservable<Thumbnail>(
                "GET",
                "thumbnail",
                new List<string> { appId, pid },
                queryParams,
                null,
                oauthKind == OAuthKind.ThreeLegged ? SdkPlugin.loginInfo.userId : null,
                oauthKind);
        }

        /// <summary>
        /// MakeRequest API.
        /// </summary>
        public static UniRx.IObservable<MakeRequestResult> PostMakeRequestAsObservable(
            string name,
            string callbackUrl,
            IEnumerable<KeyValuePair<string, string>> postData,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            OAuthKind oauthKind)
        {
            if (string.IsNullOrEmpty(callbackUrl))
            {
                throw new ArgumentException("callbackUrl must not be Null or Empty");
            }
            if (oauthKind != OAuthKind.TwoLegged)
            {
                throw new ArgumentException("oauthKind must be " + OAuthKind.TwoLegged);
            }

            var settings = SdkPlugin.settings;
            var loginInfo = SdkPlugin.loginInfo;
            var accessToken = loginInfo.accessToken;
            var oauthParams = new OAuthParams()
            {
                consumerKey = settings.consumerKey,
                consumerSecret = settings.consumerSecret,
                accessToken = accessToken,
            };

            var updateSt = Observable.Return(Unit.Default);
            var securityToken = SdkPlugin.loginInfo.securityToken;
            if (securityToken.dateTime.AddMinutes(SecurityToken.ValidDurationMinutes) <= DateTime.Now)
            {
                updateSt = CoreApi.UserStAsObservable(
                    loginInfo.exploitId,
                    settings.appId,
                    settings.IsSandbox(),
                    settings.consumerKey,
                    settings.consumerSecret)
                    .Do(x => SdkPlugin.UpdateSecurityToken(new SecurityToken(x.result.st, DateTime.Now)))
                    .AsUnitObservable();
            }

            return updateSt.SelectMany(Observable.Defer(() =>
                    {
                        string endpoint = null;
                        if (settings.IsSandbox())
                        {
                            endpoint = "http://sbx-osapi.dmm.com/gadgets/makeRequest";
                        }
                        else
                        {
                            endpoint = "https://osapi.dmm.com/gadgets/makeRequest";
                        }

                        var bodyParams = new Dictionary<string, string>();
                        bodyParams["name"] = name;
                        bodyParams["url"] = callbackUrl;
                        bodyParams["httpMethod"] = "POST";
                        bodyParams["headers"] = "application/x-www-form-urlencoded";
                        bodyParams["postData"] = string.Join(
                            "&",
                            postData
                    .Where(x => !string.IsNullOrEmpty(x.Key))
                    .Select(x => x.Key + "=" + x.Value)
                    .ToArray());
                        bodyParams["authz"] = "signed";
                        bodyParams["st"] = SdkPlugin.loginInfo.securityToken.token;
                        bodyParams["contentType"] = "JSON";
                        bodyParams["numEntries"] = "3";
                        bodyParams["getSummaries"] = "false";
                        bodyParams["signOwner"] = "true";
                        bodyParams["signViewer"] = "true";
                        bodyParams["container"] = "dmm";
                        bodyParams["bypassSpecCache"] = "";
                        bodyParams["getFullHeaders"] = "false";
                        bodyParams["oauthState"] = "";
                        bodyParams["OAUTH_REQUEST_TOKEN"] = "";
                        bodyParams["OAUTH_REQUEST_TOKEN_SECRET"] = "";

					    var oauthSignaturePublicKey = SdkPlugin.settings.oauthSignaturePublicKey;
					    if (oauthSignaturePublicKey != null) {
						    bodyParams["OAUTH_SIGNATURE_PUBLICKEY"] = oauthSignaturePublicKey;
					    }

                        var body = Encoding.UTF8.GetBytes(string.Join(
                                           "&",
                                           bodyParams
                    .Where(x => x.Value != null)
                    .Select(x =>
                                    {
                                        if (x.Key == "st")
                                        {
                                            return x;
                                        }

                                        return new KeyValuePair<string, string>(
                                            x.Key,
                                            Uri.EscapeDataString(x.Value));
                                    })
                    .Select(x => x.Key + "=" + x.Value)
                    .ToArray()));

                        return CoreApi.RawRequestAsObservable(
                            "POST",
                            endpoint,
                            queryParams,
                            new Dictionary<string, string>() { { "Content-Type", "application/x-www-form-urlencoded" } },
                            body,
                            oauthKind,
                            oauthParams,
                            null)
                    .Select(x =>
                            {
                                const string pattern = @"throw 1; < don't be evil' >{""(?:.+?)"":(?<json>{.+})}";

                                Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                Match match = regex.Match(Encoding.UTF8.GetString(x.body));

                                if (!match.Success)
                                {
                                    throw new HttpException("TODO");
                                }

                                var json = match.Groups["json"].Value;
                                var result = JsonMapper.ToObject<MakeRequestResult>(json);
                                result.statusCode = x.statusCode;
                                return result;
                            });
                    }));
        }

        /// <summary>
        /// REST API サーバーへの汎用リクエスト関数.
        /// </summary>
        /// <param name="requestorId">OAuthヘッダーに付与するユーザーID</param>
        public static UniRx.IObservable<RestApiResult<TResult>> RequestAsObservable<TResult>(
            string method,
            string apiEndpoint,
            IEnumerable<string> templateParams,
            IEnumerable<KeyValuePair<string, string>> queryParams,
            object body,
            string requestorId,
            OAuthKind oauthKind)
        {
            var basePath = SdkPlugin.socialApiPath;
            var settings = SdkPlugin.settings;
            var accessToken = SdkPlugin.loginInfo.accessToken;
            var oauthParams = new OAuthParams()
            {
                consumerKey = settings.consumerKey,
                consumerSecret = settings.consumerSecret,
                accessToken = accessToken,
            };

            var builder = new UriBuilder();
            builder.Scheme = basePath.scheme;
            builder.Host = basePath.host;

            IEnumerable<string> paths = new string[]
            {
                basePath.endpoint,
                apiEndpoint,
            };
            if (templateParams != null)
            {
                paths = paths.Concat(templateParams.Where(x => !string.IsNullOrEmpty(x)));
            }
            builder.Path = string.Join("/", paths.ToArray());

            Dictionary<string, string> additionalOAuthHeaderParams = null;
            if (!string.IsNullOrEmpty(requestorId))
            {
                additionalOAuthHeaderParams = new Dictionary<string, string>();
                additionalOAuthHeaderParams.Add("xoauth_requestor_id", requestorId);
            }

            return CoreApi.RawRequestAsObservable(
                method,
                builder.Uri.GetLeftPart(UriPartial.Path),
                queryParams,
                body == null ? null : new Dictionary<string, string>() { { "Content-Type", "application/json" } },
                body == null ? null : Encoding.UTF8.GetBytes(JsonMapper.ToJson(body)),
                oauthKind,
                oauthParams,
                additionalOAuthHeaderParams)
                .Catch((HttpException ex) =>
                {
                    if (ex.result.statusCode == 405)
                    {
                        SdkPlugin.OpenUpgradeDialogForGuest();
                        return Observable.Throw<RawResult>(new MethodNotAllowedException("method not allowed", ex));
                    }
                    else
                    {
                        return Observable.Throw<RawResult>(ex);
                    }
                })
                .Select(x =>
                {
                    var json = Encoding.UTF8.GetString(x.body);
                    var root = JsonMapper.ToObject(json);
                    RestApiResult<TResult> result;
                    if (root.Keys.Contains("entry"))
                    {
                        var entry = root["entry"];
                        if (entry.IsArray)
                        {
                            result = JsonMapper.ToObject<RestApiResult<TResult>>(json);
                        }
                        else if (entry.IsObject)
                        {
                            result = JsonMapper.ToObject<RestApiSimplexResult<TResult>>(json);
                        }
                        else
                        {
                            result = new RestApiResult<TResult>();
                        }
                    }
                    else
                    {
                        result = new RestApiResult<TResult>();
                    }

                    result.statusCode = x.statusCode;
                    return result;
                });
        }
    }
}
