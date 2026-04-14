using System.Collections.Generic;

namespace DMM.Unity
{
    /// <summary>
    /// MakeRequest APIの結果を格納する.
    /// </summary>
    public class MakeRequestResult
    {
        /// <summary>
        /// API自体のレスポンスのHTTP Status Code
        /// </summary>
        public int statusCode;

        /// <summary>
        /// コールバックURLのレスポンスのHTTP Status Code
        /// </summary>
        public int rc;

        /// <summary>
        /// コールバックURLのレスポンスのMessage Body
        /// </summary>
        public string body;

        /// <summary>
        /// コールバックURLのレスポンスのHeader
        /// </summary>
        public Dictionary<string, string> headers;
    }
}
