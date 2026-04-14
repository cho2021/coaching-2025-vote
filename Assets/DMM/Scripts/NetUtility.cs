using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using UnityEngine;

namespace DMM.Unity
{
    using Parameter = KeyValuePair<string, string>;

    public static class NetUtility
    {
        public static string EscapeHtmlString(string value)
        {
            return WWW.EscapeURL(value);
        }

        public static string UnescapeHtmlString(string value)
        {
            return WWW.UnEscapeURL(value);
        }

        public static string EscapeUriDataString(string value)
        {
            return Uri.EscapeDataString(value);
        }

        public static string EscapeUriString(string value)
        {
            return Uri.EscapeUriString(value);
        }

        public static string UnescapeUriDataString(string value)
        {
            return Uri.UnescapeDataString(value);
        }

        public static string UnescapeUriString(string value)
        {
            return Uri.UnescapeDataString(value);
        }

        public static string EncodeQuery(this IEnumerable<Parameter> map)
        {
            return EncodeQuery(map, false, "");
        }

        public static string EncodeQuery(this IEnumerable<Parameter> map, string quote)
        {
            return EncodeQuery(map, false, quote);
        }

        public static string EncodeQuery(this IEnumerable<Parameter> map, bool normarize)
        {
            return EncodeQuery(map, normarize, "");
        }

        public static string EncodeQuery(this IEnumerable<Parameter> map, bool normarize, string quote)
        {
            if (map == null)
            {
                throw new ArgumentNullException("map");
            }
            if (quote == null)
            {
                throw new ArgumentNullException("quote");
            }
            var sep = quote + "&" + quote;
            if (normarize)
            {
                return quote + String.Join(sep,
                    map.Select(p => new Parameter(Uri.EscapeDataString(p.Key), Uri.EscapeDataString(p.Value)))
                    .OrderBy(p => p.Key)
                    .Select(p => p.Key + "=" + p.Value).ToArray()) + quote;
            }
            else
            {
                return quote + String.Join(sep, map.Select(p => Uri.EscapeDataString(p.Key) + "=" + Uri.EscapeDataString(p.Value)).ToArray()) + quote;
            }
        }

        public static IEnumerable<Parameter> ParseQueryString(string query)
        {
            if (query == null)
            {
                throw new ArgumentNullException("query");
            }
            query = query.TrimStart('?');
            if (query == "")
            {
                return new Parameter[0];
            }
            return query.Split('&').Select(s =>
            {
                var t = s.Split('=');
                if (t.Length == 2)
                {
                    return new Parameter(t[0], t[1]);
                }
                else
                {
                    return new Parameter(t[0], null);
                }
            });
        }

        public static byte[] StringToAscii(string s)
        {
            byte[] retval = new byte[s.Length];
            for (int ix = 0; ix < s.Length; ++ix)
            {
                char ch = s[ix];
                if (ch <= 0x7f) retval[ix] = (byte)ch;
                else retval[ix] = (byte)'?';
            }
            return retval;
        }

        public static void AppendEncodedPath(this UriBuilder uri, string path)
        {
            if (!String.IsNullOrEmpty(path))
            {
                path = NetUtility.EscapeUriString(path);
                if (uri.Path.EndsWith("/"))
                {
                    uri.Path += path;
                }
                else
                {
                    uri.Path += "/" + path;
                }
            }
        }
    }
}
