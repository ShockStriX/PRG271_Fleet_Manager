using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class VehicleManager : IManageable<Vehicle>
    {
        public static event EventHandler<string> OnVehicleAdded;
        public static event EventHandler<string> OnVehicleRemoved;

        public void Add(Vehicle vehicle, List<Vehicle> vehicles)
        {
            if (vehicles.Any(v => v._vehicleID == vehicle._vehicleID))
                throw new VehicleException($"Vehicle with ID {vehicle._vehicleID} already exists.", vehicle._vehicleID); //Custom exception handling

            if (vehicle._mileage < 0)
                throw new VehicleException("Mileage cannot be negative.", vehicle._vehicleID);

            vehicles.Add(vehicle);
            OnVehicleAdded?.Invoke(this, $"Vehicle ID {vehicle._vehicleID} added to fleet.");
        }

        public void Remove(int vehicleID, List<Vehicle> vehicles)
        {
            Vehicle target = vehicles.FirstOrDefault(v => v._vehicleID == vehicleID);

            if (target == null)
                throw new VehicleException($"Vehicle ID {vehicleID} not found.", vehicleID);

            vehicles.Remove(target);
            OnVehicleRemoved?.Invoke(this, $"Vehicle ID {vehicleID} removed from fleet.");
        }

        public void DisplayAll(List<Vehicle> vehicles)
        {
            if (vehicles.Count == 0)
            {
                Console.WriteLine("No vehicles found in fleet.");
                return;
            }

            Console.WriteLine("\n--- Fleet Vehicles ---");

            foreach (Vehicle v in vehicles)
                Console.WriteLine(v.GenerateReport());

            Console.WriteLine($"Total: {vehicles.Count} vehicle(s)\n");
        }

        public Vehicle BuildVehicle(List<Job> jobs, List<Routes> routes) //Creates a new Vehicle Object from user input
        {
            Console.WriteLine("\nCreate new vehicle");
            Console.WriteLine("\nVehicle type: 1: Bakkie  2: Van  3: Workhorse");
            Console.Write("Choice: ");
            string typeChoice = Console.ReadLine();

            Console.Write("Vehicle ID (410): ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Year: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Brand: ");
            string brand = Console.ReadLine();

            Console.Write("Model: ");
            string model = Console.ReadLine();

            Console.Write("License Plate: ");
            string plate = Console.ReadLine();

            Console.Write("Mileage: ");
            int mileage = int.Parse(Console.ReadLine());

            Console.Write("Job ID (0 if unassinged): ");
            int jobID = int.Parse(Console.ReadLine());

            if (jobID != 0 && !jobs.Any(j => j._jobID == jobID))
                throw new VehicleException($"Job ID {jobID} does not exist. Vehicle not created.", id);

            Vehicle v;
            switch (typeChoice)
            {
                case "1": v = new Bakkie(id, mileage, jobID, year, brand, model, plate); break;
                case "2": v = new Van(id, mileage, jobID, year, brand, model, plate); break;
                case "3": v = new Workhorse(id, mileage, jobID, year, brand, model, plate); break;
                default: throw new VehicleException("Invalid vehicle type selected", id);
            }

            if (jobID != 0) //Chooses a random location from the assigned route for demo purposes
            {
                Job job = jobs.FirstOrDefault(j => j._jobID == jobID);
                if (job != null)
                {
                    Routes route = routes.FirstOrDefault(r => r._routeID == job._currentRoute);
                    if (route != null)
                    {
                        List<string> locations = new[] { route._loc1, route._loc2, route._loc3, route._loc4, route._loc5 }
                            .Where(loc => !string.IsNullOrEmpty(loc))
                            .ToList();
                        v._currentLocation = locations[new Random().Next(locations.Count)];
                    }
                }
            }
            else
            {
                v._currentLocation = "Unknown";
            }

            return v;
        }

        public void UpdateMileage(List<Vehicle> vehicles)
        {
            Console.Write("Enter a Vehicle ID to update: ");
            int id = int.Parse(Console.ReadLine());

            Vehicle target = vehicles.FirstOrDefault(v => v._vehicleID == id);
            if (target == null)
                throw new VehicleException($"Vehicle ID {id} not found.", id);

            Console.Write($"Current mileage: {target._mileage}km. New mileage: ");
            int newMileage = int.Parse(Console.ReadLine());

            if (newMileage < target._mileage)
                throw new VehicleException("New mileage cannot be less than current mileage.", id);

            target._mileage = newMileage;
            Console.WriteLine($"Mileage updated to {newMileage}km.");
            Console.ReadLine();
        }
    }
}
