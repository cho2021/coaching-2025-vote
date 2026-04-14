using System.Collections.Generic;

namespace DMM.Unity
{
    /// <summary>
    /// OAuthに必要なパラメーター
    /// </summary>
    public struct OAuthParams
    {
        public string consumerKey;

        public string consumerSecret;

        public AccessToken accessToken;
    }
}
