using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Message APIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmMessageResponse : DmmResponse
    {
        public DmmMessageResponse(DmmMessageRequest dmmMessageRequest, RawResult response) : base(dmmMessageRequest, response)
        {
        }

        protected override void LoadJson(RawResult response)
        {
            // Do Nothing
        }
    }
}
