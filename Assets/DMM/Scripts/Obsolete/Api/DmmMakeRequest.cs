using System;
using System.Net;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UniRx;

namespace DMM.Unity.Api
{
    /// <summary>
    /// makeRequestAPIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmMakeRequest : DmmRequest<DmmMakeResponse>
    {
        public String CallbackUrl;
        public Dictionary<string, string> PostData;

        public DmmMakeRequest(DmmApi api) : base(api)
        {
        }

        //ベースのURL作成
        protected override UriBuilder GetBaseUri()
        {
            return null;
        }

        new public DmmMakeResponse Execute()
        {
            return RestApiHelper.Batch.PostMakeRequest(
                CallbackUrl,
                PostData)
                .Timeout(TimeSpan.FromMilliseconds(Timeout))
                .Catch((HttpException ex) =>
                {
                    return Observable.Create<MakeRequestResult>(observer =>
                    {
                        if (ex.result.statusCode == 405)
                        {
                            Dmm.OpenUpgradeDialogForGuest();
                        }
                        var result = new MakeRequestResult();
                        result.statusCode = ex.result.statusCode;
                        result.body = Encoding.UTF8.GetString(ex.result.body);
                        observer.OnNext(result);
                        observer.OnCompleted();
                        return Disposable.Empty;
                    });
                })
                .Select(x => GetDmmResponse(x))
                .Wait();
        }

        new public void ExecuteAsync(Action<DmmMakeResponse> success, Action<Exception> error, Action complete)
        {
            if (success == null)
            {
                throw new ArgumentNullException("success");
            }

            RestApiHelper.Batch.PostMakeRequest(
                CallbackUrl,
                PostData)
                .Timeout(TimeSpan.FromMilliseconds(Timeout))
                .Catch((HttpException ex) =>
                {
                    return Observable.Create<MakeRequestResult>(observer =>
                    {
                        if (ex.result.statusCode == 405)
                        {
                            Dmm.OpenUpgradeDialogForGuest();
                        }
                        var result = new MakeRequestResult();
                        result.statusCode = ex.result.statusCode;
                        result.body = Encoding.UTF8.GetString(ex.result.body);
                        observer.OnNext(result);
                        observer.OnCompleted();
                        return Disposable.Empty;
                    });
                })
                .ObserveOnMainThread()
                .Do(x => success(GetDmmResponse(x)))
                .CatchIgnore((Exception ex) =>
                {
                    if (error != null)
                    {
                        error(ex);
                    }
                })
                .Finally(() =>
                {
                    if (complete != null)
                    {
                        complete();
                    }
                })
                .Subscribe();
        }


        //パラメータ付与
        protected override void BuildEndpoint(UriBuilder uri)
        {
        }

        protected override DmmMakeResponse GetDmmResponse(RawResult result)
        {
            throw new NotImplementedException();
        }

        DmmMakeResponse GetDmmResponse(MakeRequestResult result)
        {
            var rawResult = new RawResult();
            rawResult.statusCode = result.statusCode;
            rawResult.body = Encoding.UTF8.GetBytes(result.body);
            return new DmmMakeResponse(this, result, rawResult);
        }
    }
}
