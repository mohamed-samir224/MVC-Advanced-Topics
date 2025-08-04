using Linkdev.IKEA.DAL.DomainModel;

namespace Linkdev.IkEA.PL.Services
{
	public interface IMailService
	{
		public void SendEmail(Email Email);
	}
}
