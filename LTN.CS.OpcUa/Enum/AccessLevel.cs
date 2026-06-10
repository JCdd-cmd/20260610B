using System;
using System.Collections.Generic;
using System.Text;

namespace LTN.CS.OpcUa.Enum
{
    [Flags]
    public enum AccessLevel : ushort
    {
        None = 0,
        CurrentRead = 1,
        CurrentWrite = 2,
        CurrentReadOrWrite = 3,
        HistoryRead = 4,
        HistoryWrite = 8,
        HistoryReadOrWrite = 12,
        SemanticChange = 16,
        StatusWrite = 32,
        TimestampWrite = 64
    }
}
