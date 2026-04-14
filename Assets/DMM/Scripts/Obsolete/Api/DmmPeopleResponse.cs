using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Net;
using UnityEngine;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// People APIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmPeopleResponse : DmmResponse
    {
        /// <summary>
        /// リスト全体のアイテム数
        /// </summary>
        public int TotalResults { get; private set; }
        /// <summary>
        /// 取得したアイテム数
        /// </summary>
        public int ItemsPerPage { get; private set; }
        /// <summary>
        /// 取得したPersonオブジェクトのリスト
        /// </summary>
        public ReadOnlyCollection<DmmPerson> Persons { get; private set; }

        public DmmPeopleResponse(IDmmRequest sourceRequest, RawResult response)
            : base(sourceRequest, response)
        {
        }

        protected override void LoadJson(RawResult response)
        {
            if (this.IsSuccess)
            {
                var result = LoadEntry<Person>(response);
                TotalResults = result.totalResults ?? 0;
                ItemsPerPage = result.itemsPerPage ?? 0;

                if (result.GetEntry() != null)
                {
                    Persons = new ReadOnlyCollection<DmmPerson>(result.GetEntry().Select(x => (DmmPerson)x).ToList());
                }
                else
                {
                    this.Persons = new ReadOnlyCollection<DmmPerson>(new DmmPerson[0]);
                }
            }
            else
            {
                this.Persons = new ReadOnlyCollection<DmmPerson>(new DmmPerson[0]);
            }
        }
    }
}
