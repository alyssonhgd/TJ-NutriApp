using BlazorApp1.Data.Classes;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace BlazorApp1.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
     : base(options)
        {
        }



        public DbSet<Paciente> Pacientes { get; set; } = null!;
        public DbSet<Foto> Fotos { get; set; } = null!;
        public DbSet<Plano> Planos { get; set; } = null!;
        public DbSet<Checkin> Checkins { get; set; } = null!;

        

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Name = "Paciente",
                NormalizedName = "PACIENTE",
                Id = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),

            });

            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Name = "Admin",
                NormalizedName = "ADMIN",
                Id = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            builder.Entity<Paciente>()
        .HasOne(p => p.Foto)
        .WithOne(f => f.Paciente)
        .HasForeignKey<Foto>(f => f.PacienteId);


            builder.Entity<Foto>()
        .HasOne(f => f.Paciente)
        .WithOne(p => p.Foto)
        .HasForeignKey<Foto>(f => f.PacienteId)
        .OnDelete(DeleteBehavior.SetNull);
        }

    }
}
