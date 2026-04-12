using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class VehicleException : Exception
    {
        public int VehicleID { get; }

        public VehicleException(string message, int vehicleID) : base(message)
        {
            VehicleID = vehicleID;
        }

        public VehicleException(string message) : base(message)
        {
            VehicleID = -1;
        }
    }
}
//This is used for custom exception handling for when logical (user) errors occur, such as invalid and duplicate values