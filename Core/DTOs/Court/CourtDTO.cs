using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Court
{
    public class CourtDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsActive { get; set; }
        public decimal DefaultPrice { get; set; } = 0M;
        public List<CourtSceduleDTO> CourtScedules { get; set; } = new();
        public List<CourtExceptionDTO> CourtExceptions { get; set; } = new();
    }
}
