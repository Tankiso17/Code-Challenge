using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class RegistrationService
    {
        private readonly RegistrationRepository _registrationRepository;
        private List<Registration> _registrations;

        public RegistrationService(RegistrationRepository registrationRepository)
        {
            _registrationRepository = registrationRepository;
            _registrations = _registrationRepository.LoadRegistrations();
        }

        public List<Registration> GetAllRegistrations()
        {
            return _registrations.ToList();
        }

        public List<Registration> GetRegistrationsByWorkshop(string workshopId)
        {
            return _registrations.Where(r => r.WorkshopId == workshopId).ToList();
        }

        public int GetActiveRegistrationCountForWorkshop(string workshopId)
        {
            return _registrations.Count(r => r.WorkshopId == workshopId && r.Status == "Active");
        }

        public string GenerateNextRegistrationId()
        {
            var maxId = 0;
            foreach (var registration in _registrations)
            {
                if (registration.RegistrationId.StartsWith("R") && registration.RegistrationId.Length > 1)
                {
                    if (int.TryParse(registration.RegistrationId.Substring(1), out int num))
                    {
                        if (num > maxId)
                            maxId = num;
                    }
                }
            }
            return $"R{(maxId + 1).ToString("D3")}";
        }

        public (bool success, string errorMessage) ValidateRegistration(
            string workshopId,
            string clientName,
            string clientEmail,
            Workshop workshop,
            int activeRegistrations)
        {
            // Validate workshop exists
            if (workshop == null)
                return (false, "Workshop not found.");

            // Validate workshop is Open
            if (workshop.Status != "Open")
                return (false, "Workshop is not open for registration.");

            // Validate available space
            if (workshop.Capacity.HasValue)
            {
                int availableSpaces = workshop.Capacity.Value - activeRegistrations;
                if (availableSpaces <= 0)
                    return (false, "No available spaces for this workshop.");
            }

            // Validate client name not empty
            if (string.IsNullOrWhiteSpace(clientName))
                return (false, "Client name cannot be empty.");

            // Validate client email not empty
            if (string.IsNullOrWhiteSpace(clientEmail))
                return (false, "Client email cannot be empty.");

            // Check for duplicate registration
            bool isDuplicate = _registrations.Any(r => r.WorkshopId == workshopId &&
                                                       r.ClientEmail.Equals(clientEmail, StringComparison.OrdinalIgnoreCase) &&
                                                       r.Status == "Active");
            if (isDuplicate)
                return (false, "Client already has an active registration for this workshop.");

            return (true, null);
        }

        public Registration AddRegistration(string workshopId, string clientName, string clientEmail)
        {
            var newId = GenerateNextRegistrationId();
            var registration = new Registration
            {
                RegistrationId = newId,
                WorkshopId = workshopId,
                ClientName = clientName.Trim(),
                ClientEmail = clientEmail.Trim(),
                Status = "Active"
            };

            _registrations.Add(registration);
            _registrationRepository.SaveRegistrations(_registrations);
            return registration;
        }

        public List<Registration> SearchByEmail(string emailSearch)
        {
            if (string.IsNullOrWhiteSpace(emailSearch))
                return new List<Registration>();

            return _registrations
                .Where(r => r.ClientEmail.Contains(emailSearch, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public (bool success, string errorMessage) CancelRegistration(string registrationId)
        {
            var registration = _registrations.FirstOrDefault(r => r.RegistrationId == registrationId);

            if (registration == null)
                return (false, "Registration not found.");

            if (registration.Status != "Active")
                return (false, "Only active registrations can be cancelled.");

            registration.Status = "Cancelled";
            _registrationRepository.SaveRegistrations(_registrations);
            return (true, null);
        }

        public Registration GetRegistrationById(string registrationId)
        {
            return _registrations.FirstOrDefault(r => r.RegistrationId == registrationId);
        }

        public void RefreshRegistrations()
        {
            _registrations = _registrationRepository.LoadRegistrations();
        }
    }
}
