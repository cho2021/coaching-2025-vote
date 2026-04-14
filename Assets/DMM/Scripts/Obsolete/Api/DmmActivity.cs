using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// アクティビティを表すクラス
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmActivity
    {
        /// <summary>
        /// タイトル
        /// </summary>
        public String Title { get; set; }

        /// <summary>
        /// PCサイトURL
        /// </summary>
        public String Url { get; set; }

        /// <summary>
        /// 携帯サイトURL
        /// </summary>
        public String MobileUrl { get; set; }

        /// <summary>
        /// スマートフォンサイトURL
        /// </summary>
        public String TouchUrl { get; set; }

        public static implicit operator DmmActivity(Activity other)
        {
            var result = new DmmActivity();
            result.Title = other.title;
            result.Url = other.url;
            result.MobileUrl = other.mobileUrl;
            result.TouchUrl = other.touchUrl;
            return result;
        }

        public Activity Compat()
        {
            var result = new Activity();
            result.title = Title;
            result.url = Url;
            result.mobileUrl = MobileUrl;
            result.touchUrl = TouchUrl;
            return result;
        }
    }
}
