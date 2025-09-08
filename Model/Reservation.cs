using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Kiosk_Application.Model
{
    public class Reservation
    {
        public int Id { get; set; }               // Auto-increment primary key
        public string GuestHouseName { get; set; }
        public string FullName { get; set; }
        public string Rank { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Purpose { get; set; }
        public string ReservationStatus { get; set; }
        public int GuestHouseId { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}