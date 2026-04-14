using System;
using UniRx;

namespace DMM.Unity
{
    /// <summary>
    /// UniRx拡張メソッド
    /// </summary>
    static class ObservableExtensions
    {
		public static UniRx.IObservable<T> Delay<T>(this UniRx.IObservable<T> source, Func<TimeSpan> dueTimeGetter)
        {
            return Observable.Defer(() => source.Delay(dueTimeGetter()));
        }
    }
}
