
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
    public DbSet<VeterinarianService> VeterinarianServices { get; set; }
    public DbSet<VeterinarianAvailability> VeterinarianAvailabilities { get; set; }
    public DbSet<ClinicWorkingHour> ClinicWorkingHours { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Decimal Precision Configuration
        builder.Entity<Appointment>()
            .Property(a => a.Price)
            .HasPrecision(9, 2);

        builder.Entity<Pet>()
            .Property(p => p.Weight)
            .HasPrecision(5, 2);

        builder.Entity<Service>()
            .Property(s => s.Price)
            .HasPrecision(9, 2);

        // Veterinarian - Specialty (Many-to-Many)
        builder.Entity<VeterinarianSpecialty>()
            .HasKey(vs => new { vs.VeterinarianId, vs.SpecialtyId });

        builder.Entity<VeterinarianSpecialty>()
     .HasOne(vs => vs.Veterinarian)
     .WithMany(v => v.VeterinarianSpecialties)
     .HasForeignKey(vs => vs.VeterinarianId);

        builder.Entity<VeterinarianSpecialty>()
            .HasOne(vs => vs.Specialty)
            .WithMany(s => s.VeterinarianSpecialties)
            .HasForeignKey(vs => vs.SpecialtyId);


        // Veterinarian - ApplicationUser (One-to-One)
        builder.Entity<Veterinarian>()
            .HasOne(v => v.User)
            .WithOne()
            .HasForeignKey<Veterinarian>(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Pet - ApplicationUser (Many-to-One)
        builder.Entity<Pet>()
            .HasOne(p => p.Owner)
            .WithMany()
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment - Pet
        builder.Entity<Appointment>()
            .HasOne(a => a.Pet)
            .WithMany()
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment - Service
        builder.Entity<Appointment>()
            .HasOne(a => a.Service)
            .WithMany()
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment - Veterinarian
        builder.Entity<Appointment>()
            .HasOne(a => a.Veterinarian)
            .WithMany()
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        // VaccinationRecord - Pet
        builder.Entity<VaccinationRecord>()
            .HasOne(v => v.Pet)
            .WithMany()
            .HasForeignKey(v => v.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        // Veterinarian - Service (Many-to-Many)
        builder.Entity<VeterinarianService>()
            .HasKey(vs => new { vs.VeterinarianId, vs.ServiceId });

        builder.Entity<VeterinarianService>()
            .HasOne(vs => vs.Veterinarian)
            .WithMany(v => v.VeterinarianServices)
            .HasForeignKey(vs => vs.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<VeterinarianService>()
            .HasOne(vs => vs.Service)
            .WithMany(s => s.VeterinarianServices)
            .HasForeignKey(vs => vs.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Veterinarian - Availability (One-to-Many)
        builder.Entity<VeterinarianAvailability>()
            .HasOne(a => a.Veterinarian)
            .WithMany(v => v.Availabilities)
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
