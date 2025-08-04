namespace Linkdev.IkEA.PL.Models.AccountModels
{
	public class SignInViewModel
	{
		public string Email { get; set; } = null!;

		public string Password { get; set; } = null!;

		public bool RemmemberMe { get; set; }
	}
}
