namespace DMM.Unity
{
    /// <summary>
    /// HTTPレスポンスの内容を格納する構造体.
    /// </summary>
    public struct RawResult
    {
        /// <summary>
        /// HTTPステータスコード
        /// </summary>
        public int statusCode;

        /// <summary>
        /// HTTPメッセージボディ
        /// </summary>
        public byte[] body;
    }
}
