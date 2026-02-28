using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace EventDriven.Shared
{
    public static class GlobalJsonOptions
    {
       public static JsonSerializerOptions GlobalOptions => new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };
    }
}
