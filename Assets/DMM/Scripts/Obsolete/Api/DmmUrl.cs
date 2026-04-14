using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// URLを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmUrl
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DmmUrl()
        {

        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="type">URLタイプ</param>
        /// <param name="value">URL</param>
        public DmmUrl(UrlType type, string value)
        {
            this.Type = type;
            this.Value = value;
        }

        /// <summary>
        /// URLを取得・設定します
        /// </summary>

        public String Value { get; set; }
        /// <summary>
        /// URLの種類を取得・設定します。
        /// </summary>

        public UrlType Type { get; set; }

        public static implicit operator DmmUrl(Url other)
        {
            var type = UrlType.Mobile;
            if (other.type == "touch")
            {
                type = UrlType.Touch;
            }
            else if (other.type == "canvas")
            {
                type = UrlType.Canvas;
            }
            return new DmmUrl()
            {
                Type = type,
                Value = other.value,
            };
        }

        public Url Compat()
        {
            string urlType = null;
            if (Type == UrlType.Mobile)
            {
                urlType = "mobile";
            }
            else if (Type == UrlType.Touch)
            {
                urlType = "touch";
            }
            else if (Type == UrlType.Canvas)
            {
                urlType = "canvas";
            }
            return new Url()
            {
                type = urlType,
                value = Value,
            };
        }
    }

    /// <summary>
    /// URLの種別
    /// </summary>
    public enum UrlType
    {
        /// <summary>
        /// 携帯サイト
        /// </summary>
        [Description("mobile")]
        Mobile,
        /// <summary>
        /// スマートフォンサイト
        /// </summary>
        [Description("touch")]
        Touch,

        /// <summary>
        /// PCサイト
        /// </summary>
        [Description("canvas")]
        Canvas,
    }
}
