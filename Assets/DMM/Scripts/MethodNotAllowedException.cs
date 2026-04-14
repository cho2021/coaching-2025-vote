using System;

namespace DMM.Unity
{
    /// <summary>
    /// Payment API等ゲストプレイ時に使用できないREST APIを使用した場合にスローされる.
    /// </summary>
    public class MethodNotAllowedException : Exception
    {
        public MethodNotAllowedException()
        {
        }

        public MethodNotAllowedException(string message)
            : base(message)
        {
        }

        public MethodNotAllowedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
