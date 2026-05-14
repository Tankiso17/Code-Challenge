using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class WorkshopManager
    {
        private readonly WorkshopService _workshopService;
        private readonly RegistrationService _registrationService;

        public WorkshopManager(string workshopsFilePath, string registrationsFilePath)
        {
            var workshopRepo = new WorkshopRepository(workshopsFilePath);
            var registrationRepo = new RegistrationRepository(registrationsFilePath);

            _workshopService = new WorkshopService(workshopRepo);
            _registrationService = new RegistrationService(registrationRepo);
        }

        public List<WorkshopDisplayModel> GetAvailableWorkshops()
        {
            var openWorkshops = _workshopService.GetOpenWorkshops();
            var result = new List<WorkshopDisplayModel>();

            foreach (var workshop in openWorkshops)
            {
                var activeCount = _registrationService.GetActiveRegistrationCountForWorkshop(workshop.WorkshopId);
                var availableSpaces = workshop.Capacity.HasValue ? workshop.Capacity.Value - activeCount : int.MaxValue;

                result.Add(new WorkshopDisplayModel
                {
                    WorkshopId = workshop.WorkshopId,
                    Title = workshop.Title,
                    Category = workshop.Category,
                    Capacity = workshop.Capacity,
                    AvailableSpaces = availableSpaces,
                    Status = workshop.Status
                });
            }

            return result.Where(w => w.AvailableSpaces > 0).ToList();
        }

        public (bool success, string errorMessage, Registration registration) RegisterClient(
            string workshopId,
            string clientName,
            string clientEmail)
        {
            var workshop = _workshopService.GetWorkshopById(workshopId);
            var activeCount = _registrationService.GetActiveRegistrationCountForWorkshop(workshopId);

            var validation = _registrationService.ValidateRegistration(workshopId, clientName, clientEmail, workshop, activeCount);
            if (!validation.success)
            {
                return (false, validation.errorMessage, null);
            }

            var registration = _registrationService.AddRegistration(workshopId, clientName, clientEmail);
            return (true, null, registration);
        }

        public List<RegistrationDisplayModel> SearchRegistrationsByEmail(string email)
        {
            var registrations = _registrationService.SearchByEmail(email);
            var result = new List<RegistrationDisplayModel>();

            foreach (var reg in registrations)
            {
                var workshop = _workshopService.GetWorkshopById(reg.WorkshopId);
                result.Add(new RegistrationDisplayModel
                {
                    RegistrationId = reg.RegistrationId,
                    WorkshopId = reg.WorkshopId,
                    WorkshopTitle = workshop?.Title ?? "Unknown Workshop",
                    ClientName = reg.ClientName,
                    ClientEmail = reg.ClientEmail,
                    Status = reg.Status
                });
            }

            return result;
        }

        public (bool success, string errorMessage) CancelRegistration(string registrationId)
        {
            return _registrationService.CancelRegistration(registrationId);
        }

        public (bool success, string errorMessage, Workshop workshop) AddNewWorkshop(
            string title,
            string category,
            string capacityStr)
        {
            var validation = _workshopService.ValidateNewWorkshop(title, category, capacityStr);
            if (!validation.success)
            {
                return (false, validation.errorMessage, null);
            }

            var workshop = _workshopService.AddWorkshop(title, category, int.Parse(capacityStr));
            return (true, null, workshop);
        }

        public void RefreshData()
        {
            _workshopService.RefreshWorkshops();
            _registrationService.RefreshRegistrations();
        }
    }
}
