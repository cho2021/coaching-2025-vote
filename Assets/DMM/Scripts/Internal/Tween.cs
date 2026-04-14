using UniRx;
using UnityEngine;

namespace DMM.Unity
{
    /// <summary>
    /// Tweenアニメーション用のイージング関数及びUniRx拡張メソッド.
    /// </summary>
    static class Tween
    {
        public static float QuadEaseOut(float t, float b, float c, float d)
        {
            return -c * (t /= d) * (t - 2) + b;
        }

        public static Vector2 QuadEaseOut(float t, Vector2 b, Vector2 c, float d)
        {
            return -c * (t /= d) * (t - 2) + b;
        }

        public static float QuadEaseIn(float t, float b, float c, float d)
        {
            return c * (t /= d) * t + b;
        }

        public static Vector2 QuadEaseIn(float t, Vector2 b, Vector2 c, float d)
        {
            return c * (t /= d) * t + b;
        }

        public static IObservable<Vector2> QuadEaseOut(
            this IObservable<Unit> observable,
            Vector2 initial,
            Vector2 delta,
            float duration)
        {
            return Observable.Defer(() => Observable.Return(Time.time))
                .SelectMany(start => observable.Select(_ => Time.time - start))
                .TakeWhile(time => time <= duration)
                .Select(time => QuadEaseOut(time, initial, delta, duration));
        }

        public static IObservable<float> QuadEaseOut(
            this IObservable<Unit> observable,
            float initial,
            float delta,
            float duration)
        {
            return Observable.Defer(() => Observable.Return(Time.time))
                .SelectMany(start => observable.Select(_ => Time.time - start))
                .TakeWhile(time => time <= duration)
                .Select(time => QuadEaseOut(time, initial, delta, duration));
        }

        public static IObservable<Vector2> QuadEaseIn(
            this IObservable<Unit> observable,
            Vector2 initial,
            Vector2 delta,
            float duration)
        {
            return Observable.Defer(() => Observable.Return(Time.time))
                .SelectMany(start => observable.Select(_ => Time.time - start))
                .TakeWhile(time => time <= duration)
                .Select(time => QuadEaseIn(time, initial, delta, duration));
        }

        public static IObservable<float> QuadEaseIn(
            this IObservable<Unit> observable,
            float initial,
            float delta,
            float duration)
        {
            return Observable.Defer(() => Observable.Return(Time.time))
                .SelectMany(start => observable.Select(_ => Time.time - start))
                .TakeWhile(time => time <= duration)
                .Select(time => QuadEaseIn(time, initial, delta, duration));
        }
    }
}
