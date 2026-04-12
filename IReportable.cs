using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal interface IReportable
    {
        string GenerateReport();
    }
}
//Interface 2: Any object that can produce a summary report of itself