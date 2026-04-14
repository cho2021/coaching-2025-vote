using System.Collections.Generic;

namespace DMM.Unity
{
    /// <summary>
    /// Message APIで使用する.
    /// </summary>
    public class Message
    {
        /// <summary>
        /// メッセージのタイトル
        /// </summary>
        public string title;

        /// <summary>
        /// メッセージの本文
        /// </summary>
        public string body;

        /// <summary>
        /// メッセージ受信者のDMMユーザーID(最大20件)
        /// </summary>
        public List<string> recipients = new List<string>();

        /// <summary>
        /// メッセージのリンク先URL
        /// </summary>
        public List<Url> urls = new List<Url>();
    }
}
