using System;
using System.Collections.Generic;
using System.Linq;

namespace DMM.Unity
{
    /// <summary>
    /// REST APIの結果を格納する.
    /// entryの値が単数の場合.
    /// </summary>
    public class RestApiSimplexResult<T>
    {
        public int statusCode { get; set; }

        public int? totalResults { get; set; }

        public int? itemsPerPage { get; set; }

        public int? startIndex { get; set; }

        public T entry { get; set; }

        public static implicit operator RestApiResult<T>(RestApiSimplexResult<T> other)
        {
            return new RestApiResult<T>()
            {
                statusCode = other.statusCode,
                totalResults = other.totalResults,
                itemsPerPage = other.itemsPerPage,
                startIndex = other.startIndex,
                entry = new List<T>() { other.entry },
            };
        }
    }

    /// <summary>
    /// REST APIの結果を格納する.
    /// </summary>
    public class RestApiResult<T> : RestApiSimplexResult<List<T>>
    {
        public IEnumerable<T> GetEntry()
        {
            return entry;
        }

        public T GetFirstEntry()
        {
            if (entry == null)
            {
                return default(T);
            }
            return entry.FirstOrDefault();
        }

        internal RestApiResult<U> Convert<U>(Func<T, U> converter)
        {
            return new RestApiResult<U>()
            {
                statusCode = statusCode,
                totalResults = totalResults,
                itemsPerPage = itemsPerPage,
                startIndex = startIndex,
                entry = entry != null ? entry.Select(x => converter(x)).ToList() : null,
            };
        }
    }
}
