using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Slot
    {
        public int Id { get; set; }
        public int CourtId { get; set; }
        public Court Court { get; set; } = default!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal? Price { get; set; }
        public bool IsBooked { get; set; }
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
    }
}
