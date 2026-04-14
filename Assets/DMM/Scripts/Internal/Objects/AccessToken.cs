namespace DMM.Unity
{
    /// <summary>
    /// 3-legged OAuthで使用するアクセストークンの構造体.
    /// </summary>
    public struct AccessToken
    {
        public string token;

        public string tokenSecret;

        public AccessToken(string token, string tokenSecret)
        {
            this.token = token;
            this.tokenSecret = tokenSecret;
        }
    }
}
