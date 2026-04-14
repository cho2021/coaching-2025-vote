using System;
using System.Collections;
using UnityEngine;

namespace DMM.Unity
{
    /// <summary>
    /// DMM SDK初期化失敗時にスローされる.
    /// </summary>
    public class InitializationException : Exception
    {
        public InitializationException()
        {
        }

        public InitializationException(string message)
            : base(message)
        {
        }

        public InitializationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
