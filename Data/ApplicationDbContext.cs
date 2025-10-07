using BlazorBienesRaices.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlazorBienesRaices.Data
{
    public class ApplicationDbContext: IdentityDbContext
    {
       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
       {
       }
    
    public DbSet<Categoria> Categoria { get; set; }

    public DbSet<Propiedad> Propiedad{ get; set; }
    
    public DbSet<ImagenPropiedad> ImagenPropiedad { get; set; }
    }
}
