using System;

namespace DMM.Unity
{
    /// <summary>
    /// LitJsonの設定.
    /// </summary>
    static class JsonMapperSettings
    {
        internal static void Initialize()
        {
            DMM.Unity.Json.JsonMapper.RegisterImporter<string, int>(x => int.Parse(x));
            DMM.Unity.Json.JsonMapper.RegisterImporter<int, string>(x => x.ToString());
            DMM.Unity.Json.JsonMapper.RegisterImporter<bool, string>(x => x.ToString());
            DMM.Unity.Json.JsonMapper.RegisterImporter<string, DateTime>(x =>
                {
                    try
                    {
                        return DateTime.Parse(x);
                    }
                    catch
                    {
                        return new DateTime();
                    }
                });
        }
    }
}
