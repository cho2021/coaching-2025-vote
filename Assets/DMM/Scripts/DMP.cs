using UnityEngine;
using System.Collections;

namespace DMM.Unity
{
    /// <summary>
    /// DMP(Data Management Platform)機能
    /// </summary>
    public class DMP
    {
        /// <summary>
        /// ポイント消費時に呼び出す関数
        /// sandboxではログの出力のみを行う
        /// </summary>
        /// <param name="amount">消費ポイント数</param>
        public static void Spend(double amount)
        {
#if UNITY_EDITOR
            Debug.LogWarning("Spend is not enabled in Unity Editor");
#elif UNITY_ANDROID
            AndroidJavaClass aiad = new AndroidJavaClass("com.dmm.asdk.api.dmp.AiadSdkWrapper");
            aiad.CallStatic("spend", amount);
#endif
        }
    }
}