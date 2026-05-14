using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class WorkshopService
    {
        private readonly WorkshopRepository _workshopRepository;
        private List<Workshop> _workshops;

        public WorkshopService(WorkshopRepository workshopRepository)
        {
            _workshopRepository = workshopRepository;
            _workshops = _workshopRepository.LoadWorkshops();
        }

        public List<Workshop> GetAllWorkshops()
        {
            return _workshops.ToList();
        }

        public List<Workshop> GetOpenWorkshops()
        {
            return _workshops.Where(w => w.Status == "Open").ToList();
        }

        public Workshop GetWorkshopById(string workshopId)
        {
            return _workshops.FirstOrDefault(w => w.WorkshopId == workshopId);
        }

        public string GenerateNextWorkshopId()
        {
            var maxId = 0;
            foreach (var workshop in _workshops)
            {
                if (workshop.WorkshopId.StartsWith("W") && workshop.WorkshopId.Length > 1)
                {
                    if (int.TryParse(workshop.WorkshopId.Substring(1), out int num))
                    {
                        if (num > maxId)
                            maxId = num;
                    }
                }
            }
            return $"W{(maxId + 1).ToString("D3")}";
        }

        public (bool success, string errorMessage) ValidateNewWorkshop(string title, string category, string capacityStr)
        {
            if (string.IsNullOrWhiteSpace(title))
                return (false, "Workshop title cannot be empty.");

            if (string.IsNullOrWhiteSpace(category))
                return (false, "Category cannot be empty.");

            if (!int.TryParse(capacityStr, out int capacity))
                return (false, "Capacity must be a valid number.");

            if (capacity <= 0)
                return (false, "Capacity must be greater than 0.");

            return (true, null);
        }

        public Workshop AddWorkshop(string title, string category, int capacity)
        {
            var newId = GenerateNextWorkshopId();
            var workshop = new Workshop
            {
                WorkshopId = newId,
                Title = title.Trim(),
                Category = category.Trim(),
                Capacity = capacity,
                Status = "Open"
            };

            _workshops.Add(workshop);
            _workshopRepository.SaveWorkshops(_workshops);
            return workshop;
        }

        public void RefreshWorkshops()
        {
            _workshops = _workshopRepository.LoadWorkshops();
        }
    }
}
