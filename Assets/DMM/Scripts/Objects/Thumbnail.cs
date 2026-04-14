namespace DMM.Unity
{
    /// <summary>
    /// Thumbnail APIで使用する.
    /// </summary>
    public class Thumbnail
    {
        /// <summary>
        /// ユーザーのID
        /// </summary>
        public string id;

        /// <summary>
        /// ユーザーのプロフィール画像URL
        /// </summary>
        public string url;

        /// <summary>
        /// クエリパラメータで指定するサイズ種別
        /// </summary>
        public enum Size
        {
            /// <summary>
            /// 小サイズ(縦25pixel×横25pixel)の画像
            /// </summary>
            Small,

            /// <summary>
            /// 標準サイズ(縦48pixel×横48pixel)の画像(デフォルト)
            /// </summary>
            Normal,

            /// <summary>
            /// 大サイズ(縦76pixel×横48pixel)の画像
            /// </summary>
            Large,

            /// <summary>
            /// 特大サイズ(縦190pixel×横120pixel)の画像
            /// </summary>
            Huge,
        }
    }
}
