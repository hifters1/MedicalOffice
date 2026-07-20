namespace MedicalOffice.Models
{
	public class DoctorSpecialty
	{
		// Simple No Load associative entity 
		public int DoctorId { get; set; }
		public Doctor? Doctor { get; set; }
		public int SpecialtyId { get; set; }
		public Specialty? Specialty { get; set; }
	}
}
