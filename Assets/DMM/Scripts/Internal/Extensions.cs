using System;
using System.Collections.Generic;

namespace DMM.Unity.Utils
{
    /// <summary>
    /// ライブラリ内で使用する拡張メソッド群
    /// </summary>
    static class Extensions
    {
        public static void ForEach<TSource>(this IEnumerable<TSource> enumerable, Action<TSource> action)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException("enumerable");
            }

            foreach (var elem in enumerable)
            {
                action(elem);
            }
        }

        /// <summary>
        /// iOS + AOT でクラッシュするAverageの代替
        /// </summary>
        public static float FloatAverage(this IEnumerable<float> enumerable)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException("enumerable");
            }

            var sum = 0f;
            var count = 0;
            foreach (var elem in enumerable)
            {
                sum += elem;
                ++count;
            }
            return sum / count;
        }
    }
}
