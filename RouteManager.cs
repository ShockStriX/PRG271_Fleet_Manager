using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal class RouteManager : IManageable<Routes>
    {
        public void Add(Routes item, List<Routes> list)
        {
            throw new NotSupportedException("Routes are fixed and cannot be added manually.");
        }

        public void Remove(int id, List<Routes> list)
        {
            throw new NotSupportedException("Routes are fixed and cannot be removed manually.");
        }

        public void DisplayAll(List<Routes> routes)
        {
            if (routes.Count == 0)
            {
                Console.WriteLine("No routes found.");
                return;
            }

            Console.WriteLine("\n--- Routes ---");
            foreach (var r in routes)
            {
                var locs = new[] { r._loc1, r._loc2, r._loc3, r._loc4, r._loc5 }
                    .Where(l => !string.IsNullOrEmpty(l));
                Console.WriteLine($"Route {r._routeID}: {string.Join(" -> ", locs)} | {r._totalKms}km total | {r._avgKms:F1}km avg");
            }

            Console.WriteLine($"Total: {routes.Count} route(s)\n");
        }
    }
}
