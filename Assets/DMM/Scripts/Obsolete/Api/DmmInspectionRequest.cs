using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DMM.Unity.Api;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Inspection APIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmInspectionRequest : DmmRequest<DmmInspectionResponse>
    {
        public string AppId { get; set; }
        public string TextId { get; set; }

        public DmmInspectionRequest(DmmApi api)
            : base(api)
        {
            this.AppId = "@app";
        }

        protected override void BuildEndpoint(UriBuilder uri)
        {
            uri.AppendEncodedPath("inspection");
            uri.AppendEncodedPath(this.AppId);
            if (this.TextId != null)
            {
                uri.AppendEncodedPath(this.TextId);
            }
        }

        protected override DmmInspectionResponse GetDmmResponse(RawResult response)
        {
            return new DmmInspectionResponse(this, response);
        }

        internal string Format
        {
            get
            {
                return (string)this.Parameters["format"];
            }
            set
            {
                this.Parameters["format"] = value;
            }
        }

        public string Text
        {
            get
            {
                return (string)this.Parameters["data"];
            }
            set
            {
                this.Parameters["data"] = value;
            }
        }
    }
}
