using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class Menu
    {
        private List<Vehicle> _vehicles;
        private List<Job> _jobs;
        private List<Routes> _routes;
        private VehicleManager _vehicleManager;
        private JobManager _jobManager;
        private RouteManager _routeManager;
        private MonitoringService _monitor;

        public Menu(List<Vehicle> vehicles, List<Job> jobs, List<Routes> routes)
        {
            _vehicles = vehicles;
            _jobs = jobs;
            _routes = routes;
            _vehicleManager = new VehicleManager();
            _jobManager = new JobManager();
            _routeManager = new RouteManager();
            _monitor = new MonitoringService(_vehicles);

            //Subscribes to VehicleManager events
            VehicleManager.OnVehicleAdded += (s, msg) => Console.WriteLine($"\n[EVENT] {msg}");
            VehicleManager.OnVehicleRemoved += (s, msg) => Console.WriteLine($"\n[EVENT] {msg}");

            // Subscribe to monitoring events
            MonitoringService.OnMaintenanceAlert += (s, msg) => Console.WriteLine($"\n[ALERT] {msg}");
            MonitoringService.OnMonitoringCycle += (s, msg) => Console.WriteLine($"\n[MONITOR] {msg}");

            _monitor.Start(); //Starts background process
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                //Console.sleep(500);  --FIX
                PrintHeader();
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ViewAllVehicles(); break;
                    case "2": AddVehicle(); break;
                    case "3": RemoveVehicle(); break;
                    case "4": UpdateMileage(); break;
                    case "5": ViewJobs(); break;
                    case "6": AddJob(); break;
                    case "7": RemoveJob(); break;
                    case "8": ViewRoutes(); break;
                    case "9": FleetSummary(); break;
                    case "0":
                        _monitor.Stop();
                        Console.WriteLine("Shutting down RoadLink. Goodbye.");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }

                if (running)
                {
                    Console.Write("\nPress ENTER to return to the Main Menu");
                    Console.ReadLine();
                }
            }
        }

        private void PrintHeader()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║      RoadLink Fleet Manager      ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║  --- Vehicle Management ---      ║");
            Console.WriteLine("║  1. View All Vehicles            ║");
            Console.WriteLine("║  2. Add Vehicle                  ║");
            Console.WriteLine("║  3. Remove Vehicle               ║");
            Console.WriteLine("║  4. Update Vehicle Mileage       ║");
            Console.WriteLine("║  --- Job Management ---          ║");
            Console.WriteLine("║  5. View Jobs                    ║");
            Console.WriteLine("║  6. Add Job                      ║");
            Console.WriteLine("║  7. Remove Job                   ║");
            Console.WriteLine("║  --- Route Management ---        ║");
            Console.WriteLine("║  8. View Routes                  ║");
            Console.WriteLine("║  --- Reports ---                 ║");
            Console.WriteLine("║  9. Fleet Summary Report         ║");
            Console.WriteLine("║  0. Exit                         ║");
            Console.WriteLine("╚══════════════════════════════════╝");
            Console.Write("Select option: ");
        }

        private void ViewAllVehicles()
        {
            _vehicleManager.DisplayAll(_vehicles);
        }

        private void AddVehicle()
        {
            try
            {
                Vehicle v = _vehicleManager.BuildVehicle(_jobs, _routes);
                _vehicleManager.Add(v, _vehicles);
                _monitor.UpdateVehicleList(_vehicles); // Keep the monitor's reference in sync
            }
            catch (VehicleException ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("[ERROR] Invalid input. Please enter numbers where required.");
            }
        }

        private void RemoveVehicle()
        {
            Console.Write("Enter Vehicle ID to remove: ");
            try
            {
                int id = int.Parse(Console.ReadLine());
                _vehicleManager.Remove(id, _vehicles);
                _monitor.UpdateVehicleList(_vehicles);
            }
            catch (VehicleException ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("[ERROR] Please enter a valid number.");
            }
        }

        private void UpdateMileage()
        {
            try
            {
                _vehicleManager.UpdateMileage(_vehicles);
            }
            catch (VehicleException ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("[ERROR] Please enter a valid number.");
            }
        }

        private void ViewJobs()
        {
            if (_jobs.Count == 0) { Console.WriteLine("No jobs loaded."); return; }
            Console.WriteLine("\n--- Jobs ---");
            foreach (var j in _jobs)
                Console.WriteLine($"Job ID: {j._jobID} | Route ID: {j._currentRoute}");
            Console.WriteLine($"Total: {_jobs.Count} job(s)");
        }

        private void AddJob()
        {
            try
            {
                Job j = _jobManager.BuildJob(_routes);
                _jobManager.Add(j, _jobs);
            }
            catch (JobException ex) { Console.WriteLine($"[ERROR] {ex.Message}"); }
            catch (FormatException) { Console.WriteLine("[ERROR] Invalid input. Please enter numbers where required."); }
        }
        private void RemoveJob()
        {
            Console.Write("Enter Job ID to remove: ");
            try
            {
                int id = int.Parse(Console.ReadLine());
                _jobManager.Remove(id, _jobs);
            }
            catch (JobException ex) { Console.WriteLine($"[ERROR] {ex.Message}"); }
            catch (FormatException) { Console.WriteLine("[ERROR] Please enter a valid number."); }
        }

        private void ViewRoutes()
        {
            if (_routes.Count == 0) { Console.WriteLine("No routes loaded."); return; }
            Console.WriteLine("\n--- Routes ---");
            foreach (var r in _routes)
            {
                var locs = new[] { r._loc1, r._loc2, r._loc3, r._loc4, r._loc5 }
                    .Where(l => !string.IsNullOrEmpty(l));
                Console.WriteLine($"Route {r._routeID}: {string.Join(" -> ", locs)} | {r._totalKms}km total | {r._avgKms:F1}km avg");
            }
            Console.WriteLine($"Total: {_routes.Count} route(s)");
        }

        private void FleetSummary()
        {
            Console.WriteLine("\n=== Fleet Summary Report ===");
            Console.WriteLine($"Total Vehicles : {_vehicles.Count}");
            Console.WriteLine($"Total Jobs     : {_jobs.Count}");
            Console.WriteLine($"Total Routes   : {_routes.Count}");

            if (_vehicles.Count > 0)
            {
                // LINQ usage for the bonus feature
                var byType = _vehicles.GroupBy(v => v._type)
                    .Select(g => new { Type = g.Key, Count = g.Count() });

                Console.WriteLine("\nBy Type:");
                foreach (var group in byType)
                    Console.WriteLine($"  {group.Type}: {group.Count}");

                double avgMileage = _vehicles.Average(v => v._mileage);
                int highMileageCount = _vehicles.Count(v => v._mileage > 200000);
                Vehicle oldest = _vehicles.OrderByDescending(v => v._age).First();

                Console.WriteLine($"\nAverage Mileage    : {avgMileage:F0}km");
                Console.WriteLine($"High Mileage (200k+): {highMileageCount} vehicle(s)");
                Console.WriteLine($"Oldest Vehicle     : {oldest._brand} {oldest._model} ({oldest._year}) — {oldest._age} year(s) old");
            }
        }

    }
}
