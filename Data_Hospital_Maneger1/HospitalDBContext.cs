using Data_Hospital_Maneger1.Entitita;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Hospital_Maneger1
{
    public class HospitalDBContext:DbContext
    {
        public HospitalDBContext(DbContextOptions<HospitalDBContext> options)
            : base(options)
        {
            
        }
        public DbSet<Hospital> Hospitals { get; set; }
    }
}
