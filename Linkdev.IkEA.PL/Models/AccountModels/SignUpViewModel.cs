using Microsoft.AspNetCore.Identity;

namespace Linkdev.IkEA.PL.Models.AccountModels
{
	public class SignUpViewModel //: IdentityUser
	{
		public string UserName { get; set; }
		public string Email {  get; set; }
		public string Password { get; set; }

		public string ConfirmPassword {  get; set; } 

		public bool IsAgree { get; set; }	
	}
}
