using System.ComponentModel.DataAnnotations;

namespace MedicalOffice.Models
{
	public enum Coverage
	{
		Insurance,
		[Display(Name ="Out of Province")]
		OutOfProvince,
		International
	}
}
