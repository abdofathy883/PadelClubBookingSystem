using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Court
{
    public class CourtSceduleDTO
    {
        public int Id { get; set; }
        public int CourtId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan OpensAt { get; set; }
        public TimeSpan ClosesAt { get; set; }
        public int SlotDurationMinutes { get; set; }
    }
}
