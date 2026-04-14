using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Ignorelist APIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmIgnorelistRequest : DmmRequest<DmmIgnorelistResponse>
    {
        public String Guid { get; set; }
        public String Selector { get; set; }
        public String Pid { get; set; }

        public DmmIgnorelistRequest(DmmApi api) : base(api)
        {
            this.Selector = "@all";
        }

        protected override void BuildEndpoint(UriBuilder uri)
        {
            uri.AppendEncodedPath("ignorelist");
            uri.AppendEncodedPath(this.Guid);
            uri.AppendEncodedPath(this.Selector);
            if (this.Pid != null)
            {
                uri.AppendEncodedPath(this.Pid);
            }
        }

        protected override DmmIgnorelistResponse GetDmmResponse(RawResult response)
        {
            return new DmmIgnorelistResponse(this, response);
        }

        internal String Format
        {
            get
            {
                return (String)this.Parameters["format"];
            }
            set
            {
                this.Parameters["format"] = value;
            }
        }

        internal IList<String> Fields
        {
            get
            {
                return (IList<String>)this.Parameters["fields"];
            }
            set
            {
                this.Parameters["fields"] = value;
            }
        }

        /// <summary>
        /// 取得する拒否リストのアイテム数を取得・設定します。
        /// </summary>
        public int Count
        {
            get
            {
                return this.GetParameter("count", 0);
            }
            set
            {
                this.Parameters["count"] = value;
            }
        }

        /// <summary>
        /// 所得する拒否リストの開始インデックスを取得・設定します。
        /// </summary>
        public int StartIndex
        {
            get
            {
                return this.GetParameter("startIndex", 0);
            }
            set
            {
                this.Parameters["startIndex"] = value;
            }
        }
    }
}
