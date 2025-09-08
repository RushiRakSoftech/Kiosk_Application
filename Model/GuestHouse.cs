using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Kiosk_Application.Model
{
    public class GuestHouse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } // e.g., "2 BHK Villa"
        public string GuestType { get; set; } // e.g., "Permanant"
        public int Beds { get; set; }
        public int Balconies { get; set; }
        public bool IsGatedCommunity { get; set; }
        public int? SinceYear { get; set; }
        public string[] Images { get; set; }
        public string[] Amenities { get; set; }
        //public string AvailableFrom { get; set; }
        public string Description { get; set; }
        public DateTime? AvailableFrom { get; set; }
        public string Status { get; set; }
        public string ImageUrl { get; set; }
    }
}