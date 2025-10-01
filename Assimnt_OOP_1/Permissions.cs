using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assimnt_OOP_1
{
    [Flags]
    public enum Permissions
    {
        None = 0,    
        Read = 1,  
        Write = 2, 
        Execute = 4,  
        Delete = 8
    }
}