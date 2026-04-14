namespace DMM.Unity
{
    /// <summary>
    /// 'User.St'の結果を格納する構造体.
    /// </summary>
    public class UserStResult
    {
        public string code;
        public Result result;

        public struct Result
        {
            public string st;
        }
    }
}
