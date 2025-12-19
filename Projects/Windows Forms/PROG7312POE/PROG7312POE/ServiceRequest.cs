using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312POE
{
    public class ServiceRequest
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }

        // Helper function to get priority based on status
        public int GetPriority()
        {
            switch (Status)
            {
                case "In Progress":
                    return 1; // Highest priority
                case "Pending":
                    return 2; // Medium priority
                case "Completed":
                    return 3; // Lowest priority
                default:
                    return 4; // Catch-all for unknown statuses
            }
        }
    }

}
