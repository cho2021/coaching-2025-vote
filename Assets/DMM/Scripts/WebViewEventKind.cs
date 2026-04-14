namespace DMM.Unity
{
    /// <summary>
    /// WebViewイベント種別
    /// </summary>
    public enum WebViewEventKind
    {
        /// <summary>
        /// WebViewの処理が成功した
        /// </summary>
        Succeeded = 1,

        /// <summary>
        /// WebViewの処理が失敗した
        /// </summary>
        Failed = 2,

        /// <summary>
        /// ユーザーの操作でWebViewを閉じた
        /// </summary>
        Cancelled = 3,
    }
}
