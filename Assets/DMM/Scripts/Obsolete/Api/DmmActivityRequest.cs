using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Activity APIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmActivityRequest : DmmRequest<DmmActivityResponse>
    {
        public String Guid { get; set; }
        public String Selector { get; set; }
        public String AppId { get; set; }

        /// <summary>
        /// 送信するアクティビティ
        /// </summary>
        public DmmActivity Activity { get; set; }

        public DmmActivityRequest(DmmApi api) : base(api)
        {
            this.Guid = "@me";
            this.Selector = "@self";
        }

        protected override void BuildEndpoint(UriBuilder uri)
        {
            uri.AppendEncodedPath("activities");
            uri.AppendEncodedPath(this.Guid);
            uri.AppendEncodedPath(this.Selector);
            if (this.AppId != null)
            {
                uri.AppendEncodedPath(this.AppId);
            }
        }

        protected override string GetJson()
        {
            if (this.Activity != null)
            {
                return JsonMapper.ToJson(this.Activity.Compat());
            }
            else
            {
                return null;
            }
        }

        protected override DmmActivityResponse GetDmmResponse(RawResult response)
        {
            return new DmmActivityResponse(this, response);
        }
    }
}
