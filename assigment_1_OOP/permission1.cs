using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_1_OOP
{
    [Flags]
    internal enum permission1 :Byte
    {
        Delete = 1,
        Execute = 2,
        Read = 4,
        Write = 8

    }
}
