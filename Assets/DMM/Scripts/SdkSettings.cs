namespace DMM.Unity
{
    /// <summary>
    /// SDK設定
    /// </summary>
    public class SdkSettings
    {
        /// <summary>
        /// DMMより発行されたappId
        /// </summary>
        public string appId { get; private set; }

        /// <summary>
        /// ゲーム名
        /// </summary>
        public string gameName { get; private set; }

        /// <summary>
        /// 開発モード
        /// </summary>
        public string developmentMode { get; private set; }

        /// <summary>
        /// DMMより発行されたconsumerKey
        /// </summary>
        public string consumerKey { get; private set; }

        /// <summary>
        /// DMMより発行されたconsumerSecret
        /// </summary>
        public string consumerSecret { get; private set; }

        /// <summary>
        /// 開発環境
        /// </summary>
        public string environment { get; private set; }

        /// <summary>
        /// 開発モードがサンドボックスの場合はtrueを返す
        /// </summary>
        public bool IsSandbox()
        {
            return developmentMode.ToLower().Contains("sandbox");
        }

        /// <summary>
        /// 本番環境である場合はtrueを返す
        /// </summary>
        internal bool IsProduct()
        {
            return "prod" == environment.ToLower();
        }

        /// <summary>
        /// ステージング環境である場合はtrueを返す
        /// </summary>
        internal bool IsStaging()
        {
            return "stg" == environment.ToLower();
        }

        /// <summary>
        /// 開発環境である場合はtrueを返す
        /// </summary>
        internal bool IsDevelop()
        {
            return "dev" == environment.ToLower();
        }

		/// <summary>
		/// makeRequest API実行時にREST APIに設定するOAUTH_SIGNATURE_PUBLICKEYパラメータの値
		/// </summary>
		public string oauthSignaturePublicKey { get; private set; }

        public SdkSettings(
            string appId,
            string gameName,
            string developmentMode,
            string consumerKey,
            string consumerSecret,
            string environment)
        {
            this.appId = appId;
            this.gameName = gameName;
            this.developmentMode = developmentMode;
            this.consumerKey = consumerKey;
            this.consumerSecret = consumerSecret;
            this.environment = environment;
        }

		public SdkSettings(
			string appId,
			string gameName,
			string developmentMode,
			string consumerKey,
			string consumerSecret,
			string environment,
			string makeRequestOauthSignaturePublicKey)
			: this(appId, gameName, developmentMode, consumerKey, consumerSecret, environment)
		{
			this.oauthSignaturePublicKey = makeRequestOauthSignaturePublicKey;
		}

        public SdkSettings() { }
    }
}
