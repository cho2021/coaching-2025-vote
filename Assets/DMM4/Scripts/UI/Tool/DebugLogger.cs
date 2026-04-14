using System;
using System.Diagnostics;

public static class DebugLogger
{
#if UNITY_EDITOR
#else
    [Conditional("SB")]
#endif
    public static void Log(object o)
    {
        UnityEngine.Debug.Log(o);
    }


#if UNITY_EDITOR
#else
    [Conditional("SB")]
#endif
    public static void LogError(object o)
    {
        UnityEngine.Debug.LogError(o);
    }

#if UNITY_EDITOR
#else
    [Conditional("SB")]
#endif
    public static void LogException(Exception o)
    {
        UnityEngine.Debug.LogException(o);
    }

#if UNITY_EDITOR
#else
    [Conditional("SB")]
#endif
    public static void LogWarning(object o)
    {
        UnityEngine.Debug.LogWarning(o);
    }

#if UNITY_EDITOR
#else
    [Conditional("SB")]
#endif
    public static void LogFormat(string format, params object[] o)
    {
        UnityEngine.Debug.LogFormat(format, o);
    }
}