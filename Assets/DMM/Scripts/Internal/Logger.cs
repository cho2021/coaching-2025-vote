using System;
using UniRx;

namespace DMM.Unity
{
    /// <summary>
    /// ライブラリ内部用のロガー
    /// </summary>
    public static class Logger
    {
        /// <summary>
        /// ログをコンソール等に出力する場合に使用する.
        /// </summary>
		public static UniRx.IObservable<UniRx.Diagnostics.LogEntry> logStream
        {
            get
            {
                return UniRx.Diagnostics.ObservableLogger.Listener.Where(x => x.LoggerName == NAME);
            }
        }

        internal static void Log(object message, UnityEngine.Object context = null)
        {
            _logger.Log(message, context);
        }

        internal static void LogFormat(string format, params object[] args)
        {
            _logger.LogFormat(format, args);
        }

        internal static void LogWarning(object message, UnityEngine.Object context = null)
        {
            _logger.Warning(message, context);
        }

        internal static void LogWarningFormat(string format, params object[] args)
        {
            _logger.WarningFormat(format, args);
        }

        internal static void LogError(object message, UnityEngine.Object context = null)
        {
            _logger.Error(message, context);
        }

        internal static void LogErrorFormat(string format, params object[] args)
        {
            _logger.ErrorFormat(format, args);
        }

        internal static void LogException(Exception exception, UnityEngine.Object context = null)
        {
            _logger.Exception(exception, context);
        }

        static readonly string NAME = "DMM SDK Plugin";

        static readonly UniRx.Diagnostics.Logger _logger = new UniRx.Diagnostics.Logger(NAME);
    }
}
