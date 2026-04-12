using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class JobManager : IManageable<Job>
    {
        public static event EventHandler<string> OnJobAdded;
        public static event EventHandler<string> OnJobRemoved;

        public void Add(Job job, List<Job> jobs) 
        {
            if (jobs.Any(j => j._jobID == job._jobID))
                throw new JobException($"Job with ID {job._jobID} already exists.", job._jobID);

            jobs.Add(job);
            OnJobAdded?.Invoke(this, $"Job ID {job._jobID} added.");
        }

        public void Remove(int id, List<Job> jobs)
        {
            Job target = jobs.FirstOrDefault(j => j._jobID == id);

            if (target == null)
                throw new JobException($"Job ID {id} not found.", id);

            jobs.Remove(target);
            OnJobRemoved?.Invoke(this, $"Job ID {id} removed.");
        }

        public void DisplayAll(List<Job> jobs)
        {
            if (jobs.Count == 0)
            {
                Console.WriteLine("No jobs found.");
                return;
            }

            Console.WriteLine("\n--- Jobs ---");
            foreach (var j in jobs)
                Console.WriteLine($"Job ID: {j._jobID} | Route ID: {j._currentRoute}");

            Console.WriteLine($"Total: {jobs.Count} job(s)\n");
        }

        public Job BuildJob(List<Routes> routes)
        {
            Console.Write("Job ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Route ID: ");
            int routeID = int.Parse(Console.ReadLine());

            if (!routes.Any(r => r._routeID == routeID))
                throw new JobException($"Route ID {routeID} does not exist. Job not created.", id);

            return new Job(id, routeID);
        }
    }
}
