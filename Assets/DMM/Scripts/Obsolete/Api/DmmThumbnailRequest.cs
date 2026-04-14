using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Thumbnail APIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmThumbnailRequest : DmmRequest<DmmThumbnailResponse>
    {
        public String AppId { get; set; }
        public IList<String> Pid { get; private set; }

        public DmmThumbnailRequest(DmmApi api) : base(api)
        {
            this.AppId = "@app";
            this.Pid = new List<String>();
        }

        protected override void BuildEndpoint(UriBuilder uri)
        {
            uri.AppendEncodedPath("thumbnail");
            uri.AppendEncodedPath(this.AppId);
            uri.AppendEncodedPath(String.Join(",", this.Pid.ToArray()));
        }

        protected override DmmThumbnailResponse GetDmmResponse(RawResult response)
        {
            return new DmmThumbnailResponse(this, response);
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

        /// <summary>
        /// サムネイルサイズを取得・設定します。
        /// </summary>
        public ThumbnailSize Size
        {
            get
            {
                return (ThumbnailSize)this.Parameters["size"];
            }
            set
            {
                this.Parameters["size"] = value;
            }
        }

        /// <summary>
        /// 2倍の解像度のサムネイルを取得するか、取得・設定します。
        /// </summary>
        public bool IsAdjustVga
        {
            get
            {
                return this.Parameters.ContainsKey("adjustVga") && (string)this.Parameters["adjustVga"] == "on";
            }
            set
            {
                if (this.IsAdjustVga)
                {
                    this.Parameters.Remove("adjustVga");
                }
                else
                {
                    this.Parameters["adjustVga"] = "on";
                }
            }
        }
    }

    /// <summary>
    /// サムネイルサイズ
    /// </summary>
    public enum ThumbnailSize
    {
        /// <summary>
        /// 小サイズ(縦25pixel×横25pixel)の画像
        /// </summary>
        [Description("small")]
        Small = 1,

        /// <summary>
        /// 標準サイズ(縦48pixel×横48pixel)の画像
        /// </summary>
        [Description("normal")]
        Normal = 2,

        /// <summary>
        /// 大サイズ(縦76pixel×横48pixel)の画像
        /// </summary>
        [Description("large")]
        Large = 3,

        /// <summary>
        /// 特大サイズ(縦190pixel×横120pixel)の画像
        /// </summary>
        [Description("huge")]
        Huge = 4,
    }
}
