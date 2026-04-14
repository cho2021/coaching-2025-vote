using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// People APIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmPeopleRequest : DmmRequest<DmmPeopleResponse>
    {
        public String Guid { get; set; }
        public String Selector { get; set; }
        public String Pid { get; set; }
        private bool hasApp = false;

        public DmmPeopleRequest(DmmApi api) : base(api)
        {
            this.Parameters["fields"] = new List<String>();
        }

        protected override void BuildEndpoint(UriBuilder uri)
        {
            uri.AppendEncodedPath("people");
            uri.AppendEncodedPath(this.Guid);
            uri.AppendEncodedPath(this.Selector);
            if (this.Pid != null)
            {
                uri.AppendEncodedPath(this.Pid);
            }
        }

        protected override DmmPeopleResponse GetDmmResponse(RawResult response)
        {
            return new DmmPeopleResponse(this, response);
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

        /**
		 * 取得するユーザー情報のリストのアイテム数を取得する。
		 * @return アイテム数
		 */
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

        internal String FilterBy
        {
            get
            {
                return (String)this.Parameters["filterBy"];
            }
            set
            {
                this.Parameters["filterBy"] = value;
            }
        }

        internal String FilterOp
        {
            get
            {
                return (String)this.Parameters["filterOp"];
            }
            set
            {
                this.Parameters["filterOp"] = value;
            }
        }

        internal String FilterValue
        {
            get
            {
                return (String)this.Parameters["filterValue"];
            }
            set
            {
                this.Parameters["filterValue"] = value;
            }
        }

        /**
		 *　結果のリストにゲームを利用中のユーザーのみを含めるかどうかを取得する
		 * @return 結果のリストにゲームを利用中のユーザーのみを含めるかどうか
		 */
        public bool HasApp
        {
            get
            {
                return this.hasApp;
            }
            set
            {
                this.hasApp = value;
                if (hasApp)
                {
                    this.FilterBy = "hasApp";
                    this.FilterOp = "equals";
                    this.FilterValue = "true";
                }
                else
                {
                    this.FilterBy = null;
                    this.FilterOp = null;
                    this.FilterValue = null;
                }
            }
        }
    }
}
