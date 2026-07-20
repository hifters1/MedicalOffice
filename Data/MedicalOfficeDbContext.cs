using MedicalOffice.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalOffice.Data
{
	public class MedicalOfficeDbContext : DbContext
	{
		public MedicalOfficeDbContext(DbContextOptions<MedicalOfficeDbContext> options) : base(options) { }

		public DbSet<Doctor> Doctors { get; set; }
		public DbSet<Patient> Patients { get; set; }
		public DbSet<MedicalTrial> MedicalTrials { get; set; }
		public DbSet<PatientCondition> PatientConditions { get; set; }
		public DbSet<Condition> Conditions { get; set; }
		public DbSet<Specialty> Specialties { get; set; }
		public DbSet<DoctorSpecialty> DoctorSpecialties { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			//Prevent cascade delete from Doctor to Patient
			//prevents deleting a Doctor with patients assigned
			modelBuilder.Entity<Doctor>()
				.HasMany<Patient>(d => d.Patients)
				.WithOne(p => p.Doctor)
				.HasForeignKey(p => p.DoctorId)
				.OnDelete(DeleteBehavior.Restrict);  // Prevent cascading delete when
													 // deleting a doctor with patients assigned

			// Add this to prevent the cascade deleting of a Condition
			// that is still in a Patient's history of PatientConditions
			// Note: Allow cascade delete from Patient to PatientCondition
			modelBuilder.Entity<PatientCondition>()
				.HasOne(pc => pc.Condition)
				.WithMany(c => c.PatientConditions)
				.HasForeignKey(pc => pc.ConditionId)
				.OnDelete(DeleteBehavior.Restrict);

			// Add this to prevent cascade delete
			modelBuilder.Entity<Specialty>()
				.HasMany<DoctorSpecialty>(p => p.DoctorSpecialties)
				.WithOne(c => c.Specialty)
				.HasForeignKey(c => c.SpecialtyId)
				.OnDelete(DeleteBehavior.Restrict);

			//Add unique index to Insurance
			modelBuilder.Entity<Patient>()
				.HasIndex(p => p.Insurance)
				.IsUnique();

			//Many to Many intersection of Patients and Conditions
			modelBuilder.Entity<PatientCondition>()
				.HasKey(t => new { t.ConditionId, t.PatientId });  // Primary key

			// Many to Many Doctor Specialty primary key
			modelBuilder.Entity<DoctorSpecialty>()
				.HasKey(t => new { t.DoctorId, t.SpecialtyId });

			//Unique index based on DoB,LastName,FirstName
			modelBuilder.Entity<Patient>()
				.HasIndex(p => new { p.DoB, p.LastName, p.FirstName })
				.IsUnique();
		}
	}
}
