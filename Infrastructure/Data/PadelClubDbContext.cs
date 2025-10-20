using Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class PadelClubDbContext : IdentityDbContext<AppUser>
    {
        public PadelClubDbContext(DbContextOptions<PadelClubDbContext> options) : base(options)
        {

        }

        public DbSet<Court> Courts { get; set; }
        public DbSet<CourtScedule> CourtScedules { get; set; }
        public DbSet<CourtException> CourtExceptions { get; set; }
        public DbSet<Slot> Slots { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
