using atividade_23_09.Models;
using Microsoft.EntityFrameworkCore;

namespace atividade_23_09.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options): base(options) 
        {
        
        }
        public DbSet<EmpresaClasse> Empresa {  get; set; }
    }
}
