namespace MedicalOffice.ViewModels
{
	public class CheckOptionVM
	{
		// Used for a checkbox
		public int Id { get; set; }
		public string DisplayText { get; set; } = string.Empty;
		public bool Checked { get; set; }
	}
}
