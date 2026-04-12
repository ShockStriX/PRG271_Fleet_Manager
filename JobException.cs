using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class JobException : Exception //Custom Exception Handling when working with the Jobs objects
    {
        public int JobID { get; }

        public JobException(string message, int jobID) : base(message)
        {
            JobID = jobID;
        }

        public JobException(string message) : base(message)
        {
            JobID = -1;
        }
    }
}
