using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaChamadosAPI.Models;

namespace SistemaChamadosAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }   

        public DbSet<Chamado> ChamadosDB { get; set; } 
    }
}