using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace DMM.Unity
{
    /// <summary>
    /// OAuth用ユーティリティー.
    /// </summary>
    static class OAuthUtils
    {
        public static readonly string OAUTH_HEADER_KEY_NAME = "Authorization";

        /// <summary>
        /// OAuthヘッダーを生成する.
        /// </summary>
        /// <param name="oauthKind">OAuth種別</param>
        /// <param name="oauthParams">コンシューマーキー等</param>
        /// <param name="method">HTTPメソッド</param>
        /// <param name="url">リクエストを送信するURLからクエリパラメーターを除いたもの</param>
        /// <param name="queryParams">クエリパラメーター</param>
        /// <param name="additionalOAuthHeaderParams">OAuthヘッダーに追加するパラメーター</param>
        /// <returns>ヘッダー文字列 "Authorization: OAuth ..."</returns>
        public static string CreateAuthorizationHeaderValue(
            OAuthKind oauthKind,
            OAuthParams oauthParams,
            string method,
            string url,
            IEnumerable<KeyValuePair<string, string>> queryParams = null,
            IEnumerable<KeyValuePair<string, string>> additionalOAuthHeaderParams = null)
        {
            if (oauthKind == OAuthKind.None)
            {
                throw new ArgumentException("oauthKind must not be " + OAuthKind.None);
            }
            if (string.IsNullOrEmpty(oauthParams.consumerKey))
            {
                throw new ArgumentException("oauthParams.consumerKey must not be Null or Empty.");
            }
            if (string.IsNullOrEmpty(oauthParams.consumerSecret))
            {
                throw new ArgumentException("oauthParams.consumerSecret must not be Null or Empty.");
            }
            if (oauthKind == OAuthKind.ThreeLegged && string.IsNullOrEmpty(oauthParams.accessToken.token))
            {
                throw new ArgumentException("When using 3-legged OAuth, AccessToken must not be Null or Empty.");
            }
            if (oauthKind == OAuthKind.ThreeLegged && string.IsNullOrEmpty(oauthParams.accessToken.tokenSecret))
            {
                throw new ArgumentException("When using 3-legged OAuth, AccessTokenSecret must not be Null or Empty.");
            }

            var oauthHeaderParams = new Dictionary<string, string>();
            oauthHeaderParams.Add("oauth_consumer_key", oauthParams.consumerKey);
            oauthHeaderParams.Add("oauth_nonce", System.Guid.NewGuid().ToString());
            oauthHeaderParams.Add("oauth_signature_method", "HMAC-SHA1");
            oauthHeaderParams.Add("oauth_timestamp",
                Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds).ToString());
            oauthHeaderParams.Add("oauth_version", "1.0");

            if (oauthKind == OAuthKind.ThreeLegged)
            {
                oauthHeaderParams.Add("oauth_token", oauthParams.accessToken.token);
            }

            if (additionalOAuthHeaderParams != null)
            {
                foreach (var param in additionalOAuthHeaderParams)
                {
                    oauthHeaderParams.Add(param.Key, param.Value);
                }
            }

            if (queryParams == null)
            {
                queryParams = new Dictionary<string, string>();
            }

            var parameters = string.Join("&", oauthHeaderParams.Concat(queryParams)
                .Where(x => x.Value != null)
                .OrderBy(x => x.Key)
                .Select(x => x.Key + "=" + Uri.EscapeDataString(x.Value))
                .ToArray());

            var signatureBaseString = string.Join("&",
                                          new string[] { method, url, parameters }
                        .Select(x => Uri.EscapeDataString(x))
                        .ToArray());

            var encoding = Encoding.UTF8;
            var hmac = new HMACSHA1(encoding.GetBytes(
                               Uri.EscapeDataString(oauthParams.consumerSecret)
                               + "&"
                               + (oauthKind == OAuthKind.ThreeLegged ? Uri.EscapeDataString(oauthParams.accessToken.tokenSecret) : "")));
            var signature = Convert.ToBase64String(hmac.ComputeHash(encoding.GetBytes(signatureBaseString)));

            oauthHeaderParams.Add("oauth_signature", signature);

            return "OAuth " + string.Join(",", oauthHeaderParams
                .Where(x => x.Value != null)
                .OrderBy(x => x.Key)
                .Select(x => x.Key + "=\"" + Uri.EscapeDataString(x.Value) + "\"")
                .ToArray());
        }

        /// <summary>
        /// OAuthヘッダーを生成する.
        /// </summary>
        /// <param name="oauthKind">OAuth種別</param>
        /// <param name="oauthParams">コンシューマーキー等</param>
        /// <param name="method">HTTPメソッド</param>
        /// <param name="url">リクエストを送信するURLからクエリパラメーターを除いたもの</param>
        /// <param name="queryParams">クエリパラメーター</param>
        /// <param name="additionalOAuthHeaderParams">OAuthヘッダーに追加するパラメーター</param>
        /// <returns>ヘッダー文字列 "Authorization: OAuth ..."</returns>
        public static string CreateAuthorizationHeader(
            OAuthKind oauthKind,
            OAuthParams oauthParams,
            string method,
            string url,
            IEnumerable<KeyValuePair<string, string>> queryParams = null,
            IEnumerable<KeyValuePair<string, string>> additionalOAuthHeaderParams = null)
        {
            return OAUTH_HEADER_KEY_NAME + ":" +
               CreateAuthorizationHeaderValue(oauthKind, oauthParams,
               method, url, queryParams, additionalOAuthHeaderParams);
        }
    }
}
