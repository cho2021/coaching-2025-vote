using System;

namespace DMM.Unity
{
    /// <summary>
    /// サーバーからエラーとなるHTTPステータスコードが返却された時にスローされる.
    /// </summary>
    public class HttpException : Exception
    {
        public HttpException(string message)
            : base(message)
        {
            IsNetworkError = true;
        }

        public HttpException(int statusCode, byte[] body, string message)
            : base(message)
        {
            RawResult rawResult;
            IsNetworkError = false;
            rawResult.statusCode = statusCode;
            StatusCode = statusCode;
            rawResult.body = body;
            result = rawResult;
        }

        public bool IsNetworkError { get; private set; }
        public int StatusCode { get; private set; }

        public RawResult result { get; private set; }
    }
}
