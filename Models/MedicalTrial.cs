using System.ComponentModel.DataAnnotations;

namespace MedicalOffice.Models
{
	public class MedicalTrial
	{
		public int Id { get; set; }

		[Display(Name = "Trial Name")]
		[Required(ErrorMessage = "Trial name cannot be empty.")]
		[StringLength(200, ErrorMessage = "Trial name cannot be longer than 200.")]
		[DataType(DataType.MultilineText)]
		[DisplayFormat(NullDisplayText = "None")]
		public string TrialName { get; set; } = "";

		public virtual ICollection<Patient> Patients { get; set; }	= new HashSet<Patient>();
	}
}
