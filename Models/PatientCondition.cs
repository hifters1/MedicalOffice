namespace MedicalOffice.Models
{
	public class PatientCondition
	{
		// Simple No Load associative entity
		public int ConditionId { get; set; }
		public Condition? Condition { get; set; }

		public int PatientId { get; set; }
		public Patient? Patient { get; set; }
	}
}
