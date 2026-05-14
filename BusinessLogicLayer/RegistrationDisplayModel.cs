using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class RegistrationDisplayModel
    {
        public string RegistrationId { get; set; }
        public string WorkshopId { get; set; }
        public string WorkshopTitle { get; set; }
        public string ClientName { get; set; }
        public string ClientEmail { get; set; }
        public string Status { get; set; }
    }
}
