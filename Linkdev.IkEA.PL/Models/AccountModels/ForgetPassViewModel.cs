using System.ComponentModel.DataAnnotations;

namespace Linkdev.IkEA.PL.Models.AccountModels
{
	public class ForgetPassViewModel
	{
		[Required]
		public string Email { get; set; } = null!;
	}
}
