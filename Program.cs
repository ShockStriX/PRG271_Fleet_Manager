using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            login login = new login();
            bool isLoggedIn = login.loginPrompt();

            if (isLoggedIn)
            {
                //Events for when files have been loaded
                FileManager.OnRoutesLoaded += (sender, e) => Console.WriteLine("Routes loaded successfully!");
                FileManager.OnJobsLoaded += (sender, e) => Console.WriteLine("Jobs loaded successfully!");
                FileManager.OnVehiclesLoaded += (sender, e) => Console.WriteLine("Vehicles loaded successfully!");

                Console.WriteLine("\nLoading fleet data...");
                List<Routes> routes = await FileManager.loadRoutes();
                List<Job> jobs = await FileManager.loadJobs();
                List<Vehicle> vehicles = await FileManager.loadVehicles(jobs, routes);

                Console.WriteLine($"\n{vehicles.Count} vehicle(s), {jobs.Count} job(s), {routes.Count} route(s) ready.");
                Console.Write("Press ENTER to open menu...");
                Console.ReadLine();

                Menu menu = new Menu(vehicles, jobs, routes);
                menu.Run(); //Initiates Main Menu 
            }
            else
            {
                Console.WriteLine("Access denied. Terminating...");
                return;
            } 
        }
    }
}
