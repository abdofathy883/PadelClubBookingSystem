using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Court
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsActive { get; set; }
        public decimal DefaultPrice { get; set; } = 0M;
        public List<CourtScedule> CourtScedules { get; set; } = new();
        public List<CourtException> CourtExceptions { get; set; } = new();
    }
}
