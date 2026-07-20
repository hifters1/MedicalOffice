using System.ComponentModel.DataAnnotations;

namespace MedicalOffice.Models
{
	public class Doctor
	{
		public int Id { get; set; }

		//Summary 
		[Display(Name = "Doctor")]
		public string Summary
		{
			get
			{
				return "Dr. " + FirstName +
					(string.IsNullOrEmpty(MiddleName) ? " " :
					(" " + (char?)MiddleName[0] + ". ").ToUpper()) +
					LastName;
			}
		}

		public string FormalName
		{
			get
			{
				return LastName + ", " + FirstName +
					(string.IsNullOrEmpty(MiddleName) ? "" :
					(" " + (char?)MiddleName[0] + ". ").ToUpper());
			}
		}


		[Display(Name ="First Name")]
		[Required(ErrorMessage ="First name cannot be empty")]
		[StringLength(50, ErrorMessage ="First Name cannot be more than 50 characters long.")]
		public string FirstName { get; set; } = "";
		
		[Display(Name = "Middle Name")]
		[StringLength(50, ErrorMessage = "Middle name cannot be more than 50 charathers long.")]
		public string? MiddleName { get; set; }
		
		[Display(Name = "Last Name")]
		[Required(ErrorMessage = "Last name cannot be empty.")]
		[StringLength(50, ErrorMessage = "Last name cannot be more than 50 charaters long.")]
		public string LastName { get; set; } = "";
		
		public ICollection<Patient> Patients { get; set; } = new HashSet<Patient>();

		[Display(Name = "Specialties")]
		public ICollection<DoctorSpecialty> DoctorSpecialties { get; set; } = new HashSet<DoctorSpecialty>();
	}
}
