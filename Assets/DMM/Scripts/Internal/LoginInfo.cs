namespace DMM.Unity
{
    /// <summary>
    /// ログイン情報を格納する構造体.
    /// </summary>
    public struct LoginInfo
    {
        /// <summary>
        /// ユーザーID
        /// </summary>
        public string userId;

        /// <summary>
        /// エクスプロイトID
        /// </summary>
        public string exploitId;

        /// <summary>
        /// アクセストークン
        /// </summary>
        public AccessToken accessToken;

        /// <summary>
        /// セキュリティートークン
        /// </summary>
        public SecurityToken securityToken;

        public LoginInfo(string userId, string exploitId, AccessToken accessToken, SecurityToken securityToken)
        {
            this.userId = userId;
            this.exploitId = exploitId;
            this.accessToken = accessToken;
            this.securityToken = securityToken;
        }
    }
}
