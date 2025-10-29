using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Kiosk_Application.Model
{
    public class GuestHouse
    {
        public int Id { get; set; }
        public string QuarterNo { get; set; }
        public string Type { get; set; } // e.g., "2 BHK Villa"
        public int Beds { get; set; }
        public int Balconies { get; set; }
        public bool IsGatedCommunity { get; set; }
        public string[] Images { get; set; }
        public string[] Amenities { get; set; }
        //public string AvailableFrom { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public int RankId { get; set; }
        public string Rank { get; set; }
        public int AreaId { get; set; }
        public string Area { get; set; }
        public bool IsSelected { get; set; }
        public string ImageUrl { get; set; }
        public string Occupant { get; set; }
        public DateTime? AllottedDate { get; set; }
        public string Unit { get; set; }
        public string RankType { get; set; }
    }
}