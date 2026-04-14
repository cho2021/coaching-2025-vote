using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Net;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Ignorelist APIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmIgnorelistResponse : DmmResponse
    {
        /// <summary>
        /// 拒否リスト全体のアイテム数を取得します。
        /// </summary>
        public int TotalResults { get; private set; }
        /// <summary>
        /// 取得したアイテム数を取得します
        /// </summary>
        public int ItemsPerPage { get; private set; }

        /// <summary>
        /// 拒否リストを取得します。
        /// </summary>
        public ReadOnlyCollection<DmmIgnorelistItem> Ignorelist { get; private set; }

        public DmmIgnorelistResponse(DmmIgnorelistRequest request, RawResult response) : base(request, response)
        {
        }

        protected override void LoadJson(RawResult response)
        {
            if (this.IsSuccess)
            {
                var result = LoadEntry<Ignorelist>(response);

                this.TotalResults = result.totalResults ?? 0;
                this.ItemsPerPage = result.itemsPerPage ?? 0;
                if (result.GetEntry() != null)
                {
                    this.Ignorelist = new ReadOnlyCollection<DmmIgnorelistItem>(result.GetEntry().Select(x => (DmmIgnorelistItem)x).ToList());
                }
                else
                {
                    this.Ignorelist = new ReadOnlyCollection<DmmIgnorelistItem>(new DmmIgnorelistItem[0]);
                }
            }
            else
            {
                this.Ignorelist = new ReadOnlyCollection<DmmIgnorelistItem>(new DmmIgnorelistItem[0]);
            }
        }
    }
}
