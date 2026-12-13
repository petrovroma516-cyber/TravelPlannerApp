using System;
using System.IO;

namespace TravelPlannerApp.Models
{
    public class Trip
    {
        public int TripID { get; set; }
        public string Title { get; set; }
        public string Destination { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Budget { get; set; }
        public string ImagePath { get; set; }

        public string DisplayImagePath
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(ImagePath) && File.Exists(ImagePath))
                {
                    return ImagePath;
                }
                // Используем существующую картинку как заглушку по умолчанию
                return "pack://application:,,,/Images/ГорыСочи.jpg";
            }
        }
    }
}