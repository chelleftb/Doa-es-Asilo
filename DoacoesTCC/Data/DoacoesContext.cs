using DoacoesTCC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;

namespace DoacoesTCC.Data
{
    public class DoacoesContext : IdentityDbContext <User>
    {
        public DoacoesContext(DbContextOptions<DoacoesContext> options) : base(options) 
        {
        }
        public DbSet<Doacao> Doacoes { get; set; }
    }
   
}
