using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MedicalOffice.Models
{
	public class Condition
	{
		public int Id { get; set; }

		[Display(Name="Medical Condition")]
		[Required(ErrorMessage ="Condition Name cannot be empty.")]
		[StringLength(50,ErrorMessage ="Too big.")]
		public string ConditionName { get; set; } = string.Empty;

		[Display(Name ="History")]
		public ICollection<PatientCondition> PatientConditions { get; set; } = new HashSet<PatientCondition>();
	}
}
