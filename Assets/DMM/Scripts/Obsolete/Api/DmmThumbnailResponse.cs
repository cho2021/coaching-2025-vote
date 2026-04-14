using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Net;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Thumbnail APIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmThumbnailResponse : DmmResponse
    {
        /// <summary>
        /// サムネイル
        /// </summary>
        public ReadOnlyCollection<DmmThumbnail> Thumbnails { get; private set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="request">リクエスト</param>
        /// <param name="response">WebResponse</param>
        public DmmThumbnailResponse(DmmThumbnailRequest request, RawResult response) : base(request, response)
        {
        }

        protected override void LoadJson(RawResult response)
        {
            if (this.IsSuccess)
            {
                var result = LoadEntry<Thumbnail>(response);
                if (result.GetEntry() != null)
                {
                    this.Thumbnails = new ReadOnlyCollection<DmmThumbnail>(result.GetEntry().Select(x => (DmmThumbnail)x).ToList());
                }
                else
                {
                    this.Thumbnails = new ReadOnlyCollection<DmmThumbnail>(new DmmThumbnail[0]);
                }

            }
            else
            {
                this.Thumbnails = new ReadOnlyCollection<DmmThumbnail>(new DmmThumbnail[0]);
            }
        }
    }
}
