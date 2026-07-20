using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MedicalOffice.Models
{
	public class Specialty
	{
		public int Id { get; set; }

		[Display(Name="Medical Specialty")]
		[Required(ErrorMessage ="Specialty cannot be empty.")]
		[StringLength(100, ErrorMessage ="Too Big!")]
		public string SpecialtyName { get; set; } = string.Empty;

		[Display(Name ="Doctors")]
		public ICollection<DoctorSpecialty> DoctorSpecialties { get; set; } = new HashSet<DoctorSpecialty>();
	}
}
