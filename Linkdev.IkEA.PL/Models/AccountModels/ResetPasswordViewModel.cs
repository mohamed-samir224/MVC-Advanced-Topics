using System.ComponentModel.DataAnnotations;

namespace Linkdev.IkEA.PL.Models.AccountModels
{
	public class ResetPasswordViewModel
	{
		[Required(ErrorMessage = "Email is required")]
		[DataType(DataType.Password)]
		public string Password { get; set; }


		[Compare("Password")]

		public string ConfirmPassword { get; set; }
	}
}
