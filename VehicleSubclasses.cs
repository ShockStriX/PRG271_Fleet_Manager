using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class Bakkie : Vehicle
    {
        public Bakkie(int _vehicleID, int _mileage, int _currentJob, int _year, string _brand, string _model, string _licensePlate)
            : base(_vehicleID, _mileage, _currentJob, _year, _brand, _model, _licensePlate)
        {
            this.type = "Bakkie";
        }

        // Polymorphism: each vehicle type overrides GenerateReport() with type-specific output
        public override string GenerateReport()
        {
            return $"[BAKKIE] ID: {_vehicleID} | {_year} {_brand} {_model} | " +
                   $"Plate: {_licensePlate} | Mileage: {_mileage}km | Age: {_age}yr(s) | " +
                   $"Job: {(_currentJob == 0 ? "Unassigned" : _currentJob.ToString())} | " +
                   $"Current Location: {_currentLocation ?? "Unknown"}";
        }
    }

    internal class Van : Vehicle
    {
        public Van(int _vehicleID, int _mileage, int _currentJob, int _year, string _brand, string _model, string _licensePlate)
            : base(_vehicleID, _mileage, _currentJob, _year, _brand, _model, _licensePlate)
        {
            this.type = "Van";
        }

        public override string GenerateReport()
        {
            return $"[VAN]    ID: {_vehicleID} | {_year} {_brand} {_model} | " +
                   $"Plate: {_licensePlate} | Mileage: {_mileage}km | Age: {_age}yr(s) | " +
                   $"Job: {(_currentJob == 0 ? "Unassigned" : _currentJob.ToString())} | " +
                   $"Current Location: {_currentLocation ?? "Unknown"}";
        }
    }

    internal class Workhorse : Vehicle
    {
        public Workhorse(int _vehicleID, int _mileage, int _currentJob, int _year, string _brand, string _model, string _licensePlate)
            : base(_vehicleID, _mileage, _currentJob, _year, _brand, _model, _licensePlate)
        {
            this.type = "Workhorse";
        }

        public override string GenerateReport()
        {
            string mileageWarning = _mileage > 200000 ? " ⚠ HIGH MILEAGE" : ""; //Flag to warn of high mileage
            return $"[WKHRS]  ID: {_vehicleID} | {_year} {_brand} {_model} | " +
                   $"Plate: {_licensePlate} | Mileage: {_mileage}km{mileageWarning} | Age: {_age}yr(s) | " +
                   $"Job: {(_currentJob == 0 ? "Unassigned" : _currentJob.ToString())} | " +
                   $"Current Location: {_currentLocation ?? "Unknown"}";
        }
    }
}
