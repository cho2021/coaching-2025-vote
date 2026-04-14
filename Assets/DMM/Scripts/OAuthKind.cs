namespace DMM.Unity
{
    /// <summary>
    /// OAuth種別
    /// </summary>
    public enum OAuthKind
    {
        /// <summary>
        /// 認証を行わない.
        /// </summary>
        None,

        /// <summary>
        /// 2-legged
        /// </summary>
        TwoLegged,

        /// <summary>
        /// 3-legged
        /// </summary>
        ThreeLegged,
    }
}
