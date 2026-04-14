using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Message APIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmMessageRequest : DmmRequest<DmmMessageResponse>
    {
        public String Guid { get; set; }
        public String MessageCollectionId { get; set; }

        /// <summary>
        /// 送信するメッセージ
        /// </summary>
        public DmmMessage Message { get; set; }

        public DmmMessageRequest(DmmApi api) : base(api)
        {
            this.Guid = "@me";
            this.MessageCollectionId = "@outbox";
        }

        protected override void BuildEndpoint(UriBuilder uri)
        {
            uri.AppendEncodedPath("messages");
            uri.AppendEncodedPath(this.Guid);
            uri.AppendEncodedPath(this.MessageCollectionId);
        }

        protected override string GetJson()
        {
            if (this.Message != null)
            {
                return DMM.Unity.Json.JsonMapper.ToJson(this.Message.Compat());
            }
            else
            {
                return null;
            }
        }

        protected override DmmMessageResponse GetDmmResponse(RawResult response)
        {
            return new DmmMessageResponse(this, response);
        }
    }
}
