using Core.DTOs.Court;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface ICourtService
    {
        Task<List<CourtDTO>> GetAllCourts();
        Task<CourtDTO> CreateCourtAsync(CreateCourtDTO courtDTO);
    }
}
