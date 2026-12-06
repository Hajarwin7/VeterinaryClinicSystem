
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Models;

namespace VeterinaryClinicSystem.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // Database Tables
    public DbSet<Service> Services { get; set; }
    public DbSet<Veterinarian> Veterinarians { get; set; }
    public DbSet<Specialty> Specialties { get; set; }
    public DbSet<VeterinarianSpecialty> VeterinarianSpecialties { get; set; }
    public DbSet<Pet> Pets { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<VaccinationRecord> VaccinationRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Veterinarian - Specialty (Many-to-Many)
        builder.Entity<VeterinarianSpecialty>()
            .HasKey(vs => new { vs.VeterinarianId, vs.SpecialtyId });

        builder.Entity<VeterinarianSpecialty>()
            .HasOne(vs => vs.Veterinarian)
            .WithMany()
            .HasForeignKey(vs => vs.VeterinarianId);

        builder.Entity<VeterinarianSpecialty>()
            .HasOne(vs => vs.Specialty)
            .WithMany(s => s.VeterinarianSpecialties)
            .HasForeignKey(vs => vs.SpecialtyId);
    }
}
