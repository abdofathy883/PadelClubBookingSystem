using AutoMapper;
using Core.DTOs.Court;
using Core.Interfaces;
using Core.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class CourtService : ICourtService
    {
        private readonly PadelClubDbContext context;
        private readonly IMapper mapper;
        public CourtService(
            PadelClubDbContext padel,
            IMapper _mapper
            )
        {
            context = padel;
            mapper = _mapper;
        }

        public async Task<CourtDTO> CreateCourtAsync(CreateCourtDTO courtDTO)
        {
            var existingCourt = await context.Courts
                .FirstOrDefaultAsync(c => c.Name.ToLower() == courtDTO.Name.ToLower());

            if (existingCourt is null)
                throw new Exception("Court with the same name already exists.");

            var court = new Court
            {
                Name = courtDTO.Name,
                IsActive = courtDTO.IsActive,
                DefaultPrice = courtDTO.DefaultPrice,

            };
            await context.Courts.AddAsync(court);
            await context.SaveChangesAsync();
            return mapper.Map<CourtDTO>(court);
        }

        public async Task<List<CourtDTO>> GetAllCourts()
        {
            var courts = await context.Courts
                .Include(c => c.CourtScedules)
                .Include(c => c.CourtExceptions)
                .ToListAsync();
            return mapper.Map<List<CourtDTO>>(courts);
        }
    }
}
