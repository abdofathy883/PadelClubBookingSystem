using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class CourtScedule
    {
        public int Id { get; set; }
        public int CourtId { get; set; }
        public Court Court { get; set; } = default!;
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan OpensAt { get; set; }
        public TimeSpan ClosesAt { get; set; }
        public int SlotDurationMinutes { get; set; }
    }
}
