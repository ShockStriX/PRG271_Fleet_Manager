using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class MonitoringService
    {
        private Thread _monitorThread;
        private bool _running = false;
        private List<Vehicle> _vehicles;
        private readonly object _lock = new object(); //Protects shares list access across threads

        public static event EventHandler<string> OnMaintenanceAlert; //Event creation for when a vehicle is flagged for high mileage

        public static event EventHandler<string> OnMonitoringCycle; //Event creation for the monitoring cycle starts again

        public MonitoringService(List<Vehicle> vehicles)
        {
            _vehicles = vehicles;
        }

        public void Start()
        {
            _running = true;
            _monitorThread = new Thread(Monitor) { IsBackground = true };
            _monitorThread.Start();
            Console.WriteLine("[Monitor] Background monitoring started.");
        }

        public void Stop()
        {
            _running = false;
        }

        private void Monitor() //Background task. This runs on a seperate thread that is independent of what the user is doing
        {
            Thread.Sleep(500);
            while (_running)
            {
                Thread.Sleep(200000); //Fires alerts every 3.33 minutes

                lock (_lock)
                {
                    int total = _vehicles.Count;
                    int highMileage = 0;

                    foreach (var v in _vehicles)
                    {
                        if (v._mileage > 200000)
                        {
                            highMileage++;
                            OnMaintenanceAlert?.Invoke(this, $"Vehicle ID {v._vehicleID} ({v._brand} {v._model}) has {v._mileage}km - maintenance required. ");
                        }
                    }

                    string cycleMsg = $"Fleet check: {total} vehicles tracked, {highMileage} flagged for maintenance.";
                    OnMonitoringCycle?.Invoke(this, cycleMsg);
                }

            }
        }

        public void UpdateVehicleList(List<Vehicle> updated)
        {
            lock (_lock)
            {
                _vehicles = updated;
            }
        }

    }
}
