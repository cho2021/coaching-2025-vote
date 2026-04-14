using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// メッセージを表すクラス
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmMessage
    {
        /// <summary>
        /// タイトル
        /// </summary>

        public String Title { get; set; }
        /// <summary>
        /// 本文
        /// </summary>

        public String Body { get; set; }
        /// <summary>
        /// 送信対象のプレイヤーIDのリスト
        /// </summary>

        public List<String> Recipients { get; set; }

        /// <summary>
        /// URLのリスト
        /// </summary>

        public List<DmmUrl> Urls { get; set; }

        public static implicit operator DmmMessage(Message other)
        {
            return new DmmMessage()
            {
                Title = other.title,
                Body = other.body,
                Recipients = other.recipients,
                Urls = other.urls.Select(x => (DmmUrl)x).ToList(),
            };
        }

        public Message Compat()
        {
            return new Message()
            {
                title = Title,
                body = Body,
                recipients = Recipients,
                urls = Urls.Select(x => x.Compat()).ToList(),
            };
        }
    }
}
