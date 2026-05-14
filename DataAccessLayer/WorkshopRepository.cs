using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class WorkshopRepository
    {
        private readonly string _filePath;

        public WorkshopRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<Workshop> LoadWorkshops()
        {
            var workshops = new List<Workshop>();

            if (!File.Exists(_filePath))
                return workshops;

            using (var reader = new StreamReader(_filePath))
            {
                string headerLine = reader.ReadLine(); // Skip header

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    try
                    {
                        var workshop = ParseWorkshopLine(line);
                        if (workshop != null)
                        {
                            workshops.Add(workshop);
                        }
                    }
                    catch
                    {
                        // Skip invalid records
                        continue;
                    }
                }
            }

            return workshops;
        }

        private Workshop ParseWorkshopLine(string line)
        {
            var parts = line.Split(',');

            // Skip malformed lines - must have at least 5 fields
            if (parts.Length < 5)
                return null;

            // Handle lines with extra fields - only take first 5
            var workshopId = parts[0].Trim();
            var title = parts[1].Trim();
            var category = parts[2].Trim();
            var capacityStr = parts[3].Trim();
            var status = parts[4].Trim();

            // Skip if Workshop ID is empty or doesn't start with W
            if (string.IsNullOrEmpty(workshopId) || !workshopId.StartsWith("W"))
                return null;

            // Skip if required fields are empty
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(category))
                return null;

            int? capacity = null;
            if (!string.IsNullOrEmpty(capacityStr))
            {
                if (int.TryParse(capacityStr, out int cap))
                {
                    capacity = cap;
                }
                // If capacity is invalid, keep as null
            }

            // Only Open and Closed are valid statuses
            if (status != "Open" && status != "Closed")
                return null;

            return new Workshop
            {
                WorkshopId = workshopId,
                Title = title,
                Category = category,
                Capacity = capacity,
                Status = status
            };
        }

        public void SaveWorkshops(List<Workshop> workshops)
        {
            using (var writer = new StreamWriter(_filePath))
            {
                writer.WriteLine("workshopId,title,category,capacity,status");

                foreach (var workshop in workshops)
                {
                    writer.WriteLine($"{workshop.WorkshopId},{workshop.Title},{workshop.Category},{workshop.Capacity?.ToString() ?? ""},{workshop.Status}");
                }
            }
        }
    }
}
