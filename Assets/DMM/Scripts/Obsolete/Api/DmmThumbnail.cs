using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// サムネイルを表すクラス
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmThumbnail
    {
        /// <summary>
        /// サムネイルID
        /// </summary>

        public string Id { get; set; }
        /// <summary>
        /// サムネイルURL
        /// </summary>

        public string Url { get; set; }

        public static implicit operator DmmThumbnail(Thumbnail other)
        {
            return new DmmThumbnail()
            {
                Id = other.id,
                Url = other.url,
            };
        }

        public Thumbnail Compat()
        {
            return new Thumbnail()
            {
                id = Id,
                url = Url,
            };
        }
    }
}
