using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public interface IDmmRequest
    {
        DmmApi Api { get; }
    }
}
