namespace DMM.Unity
{
    /// <summary>
    /// 'User.Check'の結果を格納する構造体.
    /// </summary>
    public struct UserCheckResult
    {
        public string code;
        public Result result;

        public struct Result
        {
            public string user_id;
            public string oauth_token;
            public string oauth_token_secret;
            public string st;
        }
    }
}
