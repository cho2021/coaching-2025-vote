using System;
using System.Collections.Generic;
using System.Linq;

namespace DMM.Unity
{
    /// <summary>
    /// クエリパラメーターを構築するビルダークラス.
    /// </summary>
    public class QueryParameterBuilder
    {
        /// <summary>
        /// プロパティーの内容からクエリパラメーターのキーと値のペアを生成する.
        /// </summary>
        public IEnumerable<KeyValuePair<string, string>> Build()
        {
            return _parameters.Select(x => new KeyValuePair<string, string>(x.Key, ToString(x.Value)));
        }

        /// <summary>
        /// キーと値のペアからクエリストリングを生成する.
        /// </summary>
        public static string ToQueryString(IEnumerable<KeyValuePair<string, string>> queryParams)
        {
            return string.Join("&", queryParams
                .Where(x => x.Value != null)
                .Select(x => Uri.EscapeDataString(x.Key) + "=" + Uri.EscapeDataString(x.Value))
                .ToArray());
        }

        protected Dictionary<string, object> _parameters = new Dictionary<string, object>();

        protected string format
        {
            get
            {
                return _parameters.ContainsKey("format") ? _parameters["format"] as string : null;
            }

            set
            {
                _parameters["format"] = value;
            }
        }

        protected List<string> fields
        {
            get
            {
                if (!_parameters.ContainsKey("fields"))
                {
                    fields = new List<string>();
                }
                return _parameters["fields"] as List<string>;
            }

            set
            {
                _parameters["fields"] = value;
            }
        }

        protected int? count
        {
            get
            {
                return _parameters.ContainsKey("count") ? _parameters["count"] as int? : null;
            }

            set
            {
                _parameters["count"] = value;
            }
        }

        protected int? startIndex
        {
            get
            {
                return _parameters.ContainsKey("startIndex") ? _parameters["startIndex"] as int? : null;
            }

            set
            {
                _parameters["startIndex"] = value;
            }
        }

        protected string filterBy
        {
            get
            {
                return _parameters.ContainsKey("filterBy") ? _parameters["filterBy"] as string : null;
            }

            set
            {
                _parameters["filterBy"] = value;
            }
        }

        protected string filterOp
        {
            get
            {
                return _parameters.ContainsKey("filterOp") ? _parameters["filterOp"] as string : null;
            }

            set
            {
                _parameters["filterOp"] = value;
            }
        }

        protected string filterValue
        {
            get
            {
                return _parameters.ContainsKey("filterValue") ? _parameters["filterValue"] as string : null;
            }

            set
            {
                _parameters["filterValue"] = value;
            }
        }

        static string ToString(object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is string)
            {
                return value as string;
            }

            if (value is IEnumerable<string>)
            {
                return JoinValues(value as IEnumerable<string>);
            }

            if (value is IEnumerable<object>)
            {
                return JoinValues(value as IEnumerable<object>);
            }

            return value.ToString();
        }

        static string JoinValues(IEnumerable<string> values)
        {
            return string.Join(",", values.ToArray());
        }

        static string JoinValues(IEnumerable<object> values)
        {
            return JoinValues(values.Select(x => ToString(x)));
        }
    }

    /// <summary>
    /// People APIのクエリパラメーターを構築する.
    /// </summary>
    public class PeopleQueryParameterBuilder : QueryParameterBuilder
    {
        new public List<string> fields
        {
            get
            {
                return base.fields;
            }

            set
            {
                base.fields = value;
            }
        }

        new public int? count
        {
            get
            {
                return base.count;
            }

            set
            {
                base.count = value;
            }
        }

        new public int? startIndex
        {
            get
            {
                return base.startIndex;
            }

            set
            {
                base.startIndex = value;
            }
        }

        public bool? hasApp
        {
            get
            {
                if (filterBy == "hasApp")
                {
                    return filterValue == "true";
                }

                return null;
            }

            set
            {
                if (value.HasValue)
                {
                    filterBy = "hasApp";
                    filterOp = "equals";
                    filterValue = value.Value ? "true" : "false";
                }
                else
                {
                    filterBy = null;
                    filterOp = null;
                    filterValue = null;
                }
            }
        }
    }

    /// <summary>
    /// AppData APIのクエリパラメーターを構築する.
    /// </summary>
    public class AppDataQueryParameterBuilder : QueryParameterBuilder
    {
        new public List<string> fields
        {
            get
            {
                return base.fields;
            }

            set
            {
                base.fields = value;
            }
        }
    }

    /// <summary>
    /// Payment APIのクエリパラメーターを構築する.
    /// </summary>
    public class PaymentQueryParameterBuilder : QueryParameterBuilder
    {
    }

    /// <summary>
    /// Inspeciton APIのクエリパラメーターを構築する.
    /// </summary>
    public class InspectionQueryParameterBuilder : QueryParameterBuilder
    {
    }

    /// <summary>
    /// Ignorelist APIのクエリパラメーターを構築する.
    /// </summary>
    public class IgnorelistQueryParameterBuilder : QueryParameterBuilder
    {
        new public int? count
        {
            get
            {
                return base.count;
            }

            set
            {
                base.count = value;
            }
        }

        new public int? startIndex
        {
            get
            {
                return base.startIndex;
            }

            set
            {
                base.startIndex = value;
            }
        }
    }

    /// <summary>
    /// Thumbnail APIのクエリパラメーターを構築する.
    /// </summary>
    public class ThumbnailQueryParameterBuilder : QueryParameterBuilder
    {
        public Thumbnail.Size? size
        {
            get
            {
                switch (_parameters["size"] as string)
                {
                case "small":
                    return Thumbnail.Size.Small;

                case "normal":
                    return Thumbnail.Size.Normal;

                case "large":
                    return Thumbnail.Size.Large;

                case "huge":
                    return Thumbnail.Size.Huge;

                default:
                    return null;
                }
            }

            set
            {
                if (!value.HasValue)
                {
                    _parameters.Remove("size");
                    return;
                }

                switch (value.Value)
                {
                case Thumbnail.Size.Small:
                    _parameters["size"] = "small";
                    break;

                case Thumbnail.Size.Normal:
                    _parameters["size"] = "normal";
                    break;

                case Thumbnail.Size.Large:
                    _parameters["size"] = "large";
                    break;

                case Thumbnail.Size.Huge:
                    _parameters["size"] = "huge";
                    break;

                default:
                    throw new ArgumentOutOfRangeException("value");
                }
            }
        }

        public bool adjustVga
        {
            get
            {
                if (_parameters.ContainsKey("adjust_vga"))
                {
                    return _parameters["adjust_vga"] as string == "on";
                }
                return false;
            }

            set
            {
                if (value)
                {
                    _parameters["adjust_vga"] = "on";
                }
                else
                {
                    _parameters.Remove("adjust_vga");
                }

            }
        }
    }
}
