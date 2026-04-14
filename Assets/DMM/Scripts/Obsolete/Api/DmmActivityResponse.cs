using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Activity APIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmActivityResponse : DmmResponse
    {
        public DmmActivityResponse(DmmActivityRequest request, RawResult response) : base(request, response)
        {
        }

        protected override void LoadJson(RawResult response)
        {
            // Do Nothing
        }
    }
}
