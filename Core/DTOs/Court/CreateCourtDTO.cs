using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTOs.Court
{
    public class CreateCourtDTO
    {
        public required string Name { get; set; }
        public bool IsActive { get; set; }
        public decimal DefaultPrice { get; set; }
        public List<CreateCourtSceduleDTO> CourtScedules { get; set; } = new();
        public List<CreateCourtException> CourtExceptions { get; set; } = new();
    }
}
