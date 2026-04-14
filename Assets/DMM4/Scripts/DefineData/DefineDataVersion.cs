public struct DefineDataVersion
{
    //==========================================
    //バージョン情報
    //==========================================
    public const string Version = "0.1";// 
#if SB
    public const string VersionTemp = "v@[SB]";//
#else
    public const string VersionTemp = "v@";//
#endif
}