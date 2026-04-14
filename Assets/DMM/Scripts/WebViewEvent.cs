using System.Collections.Generic;

namespace DMM.Unity
{
    /// <summary>
    /// 友達招待画面や支払画面等のWebViewのイベントを格納する構造体.
    /// </summary>
    public struct WebViewEvent
    {
        /// <summary>
        /// イベント種別
        /// </summary>
        public WebViewEventKind kind;

        /// <summary>
        /// WebViewの処理結果.
        /// 文字列の配列の場合
        /// 招待した友達のユーザーID等.
        /// </summary>
        public List<string> values;

        /// <summary>
        /// WebViewの処理結果.
        /// 文字列の場合.
        /// Payment ID等.
        /// </summary>
        public string value;

        /// <summary>
        /// イベントのメッセージ(存在する場合).
        /// </summary>
        public string message;
    }
}
