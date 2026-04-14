namespace DMM.Unity
{
    /// <summary>
    /// ソーシャルAPIのパス情報を格納する構造体.
    /// </summary>
    public struct SocialApiInfo
    {
        /// <summary>
        /// 成人向けのアプリケーションであればtrue, そうでなければfalse
        /// </summary>
        public bool adult;

        /// <summary>
        /// スキーム
        /// </summary>
        public string scheme;

        /// <summary>
        /// ホスト
        /// </summary>
        public string host;

        /// <summary>
        /// エンドポイント
        /// </summary>
        public string endpoint;

        public SocialApiInfo(bool adult, string scheme, string host, string endpoint)
        {
            this.adult = adult;
            this.scheme = scheme;
            this.host = host;
            this.endpoint = endpoint;
        }
    }
}
