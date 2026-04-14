using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Inspection APIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmInspectionResponse : DmmResponse
    {
        /// <summary>
        /// ユーザーテキストのリスト
        /// </summary>
        public ReadOnlyCollection<DmmUserText> UserTexts { get; private set; }

        public DmmInspectionResponse(DmmInspectionRequest request, RawResult response)
            : base(request, response)
        {
        }

        protected override void LoadJson(RawResult response)
        {
            if (this.IsSuccess)
            {
                var result = LoadEntry<UserText>(response);

                if (result.GetEntry() != null)
                {
                    this.UserTexts = new ReadOnlyCollection<DmmUserText>(result.GetEntry().Select(x => (DmmUserText)x).ToList());
                }
                else
                {
                    this.UserTexts = new ReadOnlyCollection<DmmUserText>(new DmmUserText[0]);
                }

            }
            else
            {
                this.UserTexts = new ReadOnlyCollection<DmmUserText>(new DmmUserText[0]);
            }
        }
    }
}
