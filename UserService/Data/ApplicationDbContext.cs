using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data
{
    //Administra la conexion de base de  datos
    public class ApplicationDbContext: DbContext
    {
        //constructor Injection, instancia
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        //nombre de la db
        public DbSet<User> User => Set<User>();
        //configuramos  modelo de datos 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //validamos que no ingrese los mismo correo que sea unico
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
            
    }
}
