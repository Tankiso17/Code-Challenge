using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class Workshop
    {
        public string WorkshopId { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public int? Capacity { get; set; }
        public string Status { get; set; }
    }
}
