using Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int SlotId { get; set; }
        public Slot Slot { get; set; } = default!;
        public required string UserId { get; set; }
        public AppUser User { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public BookingStatus Status { get; set; }
    }
}
