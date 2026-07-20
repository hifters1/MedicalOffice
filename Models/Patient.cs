using Microsoft.CodeAnalysis.CodeFixes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MedicalOffice.Models
{
	public class Patient : IValidatableObject
	{

		public int Id { get; set; }


		//Summary 
		[Display(Name = "Patient")]
		public string FullName
		{
			get
			{
				return FirstName +
					(string.IsNullOrEmpty(MiddleName) ? " " :
					(" " + (char?)MiddleName[0] + ". ").ToUpper()) +
					LastName;
			}

		}

		public string? Age
		{
			get
			{
				if (DoB == null) { return null; }
				DateTime today = DateTime.Today;
				int? a = today.Year - DoB?.Year -
					((today.Month < DoB?.Month ||
						(today.Month == DoB?.Month && today.Day < DoB?.Day) ? 1 : 0));
				return a?.ToString();
			}
		}

		[Display(Name = "Age (DoB)")]
		public string AgeSummary => (DoB == null) ? "Unknown" : Age + " (" + DoB.GetValueOrDefault().ToString("yyyy-MM-dd") + ")";

		[Display(Name = "Phone")]
		public string PhoneFormtted => "(" + Phone?.Substring(0, 3) + ") " +
				Phone?.Substring(3, 3) + "-" + Phone[6..];

		[RegularExpression("^\\d{10}$", ErrorMessage = "Insurance must be 10 digits.")]
		[StringLength(10)]
		public string? Insurance { get; set; }


		[Display(Name = "First Name")]
		[Required(ErrorMessage = "First name cannot be empty")]
		[StringLength(50, ErrorMessage = "First Name cannot be more than 50 characters long.")]
		public string FirstName { get; set; } = "";

		[Display(Name = "Middle Name")]
		[StringLength(50, ErrorMessage = "Middle name cannot be more than 50 charathers long.")]
		public string? MiddleName { get; set; }

		[Display(Name = "Last Name")]
		[Required(ErrorMessage = "Last name cannot be empty.")]
		[StringLength(50, ErrorMessage = "Last name cannot be more than 50 charaters long.")]
		public string LastName { get; set; } = "";

		[DataType(DataType.Date)]
		[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
		public DateTime? DoB { get; set; }


		[Display(Name = "Visits/year")]
		[Required(ErrorMessage = "Number of expected vists cannot be blank.")]
		[Range(1, 12, ErrorMessage = "Number of expected visits must be between 1 and 12.")]
		public byte ExpVisitsYr { get; set; } = 2;  //most common value

		[Required(ErrorMessage = "Phone number is required!")]
		[StringLength(10)]
		[RegularExpression("^\\d{10}$", ErrorMessage = "Please enter a valid 10 digit phone number.")]
		public string Phone { get; set; } = "";

		[StringLength(255)]
		[DataType(DataType.EmailAddress)]
		public string? EMail { get; set; }

		[Required(ErrorMessage = "You must select the Patient's Coverage.")]
		public Coverage Coverage { get; set; }

		[Display(Name ="Medical Trial")]
		public int? MedicalTrialId { get; set; }   // foriegn key - nullable
		[Display(Name ="Medical Trial")]
		public MedicalTrial? MedicalTrial { get; set; }  // one to many trials to patient

		[Required(ErrorMessage = "Primary doctor is required.")]
		[Display(Name = "Doctor")]
		public int DoctorId { get; set; }      // foreign key

		public Doctor? Doctor { get; set; }   // this establishes the one to many doctor -> patient relationship

		[Display(Name = "History")]
		public ICollection<PatientCondition> PatientConditions { get; set; } = new HashSet<PatientCondition>();

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			//The second argument (memberNames) is IEnumerable<string> that
			//identifies which object has a validation error.
			//If the error is with the entire object, use an empty string or
			//leave the argument out and the message will display in the validation summary.
			if (DoB.GetValueOrDefault() > DateTime.Today)
			{
				yield return new ValidationResult("Date of birth cannot be in the future.", ["DoB"]);
			}
			//OHID validation
			if (Coverage == Coverage.Insurance)
			{
				if (Insurance == null)
				{
					yield return new ValidationResult("Insurance cannot be blank since the patient has Insurance coverage.", ["Insurance"]);
				}
			}
			else
			{
				if (Insurance != null)
				{
					yield return new ValidationResult("Insurance must be blank since patient does not have Insurance coverage.", ["Insurance"]);
				}
			}
		}
	}
}
