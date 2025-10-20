using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class CourtException
    {
        public int Id { get; set; }
        public int CourtId { get; set; }
        public Court Court { get; set; } = default!;
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
    }
}
