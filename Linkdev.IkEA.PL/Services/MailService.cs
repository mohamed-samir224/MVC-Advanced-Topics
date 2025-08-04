using Linkdev.IkEA.PL.Helper;
using Linkdev.IKEA.DAL.DomainModel;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.Options;
using MimeKit;
using NuGet.Protocol.Plugins;
//using System.Net.Mail;

namespace Linkdev.IkEA.PL.Services
{
	public class MailService : IMailService
	{
		private MailSetting _options;

		public MailService(IOptions<MailSetting> options)
		{
			_options = options.Value;

		}

		public void SendEmail(Email email)
		{
			var mail = new MimeMessage();

			mail.Sender = MailboxAddress.Parse(_options.Email);
			mail.Subject = email.Subject;


			mail.To.Add(MailboxAddress.Parse(email.To));
			mail.From.Add(new MailboxAddress(_options.DisplayName, _options.Email));

			var UrlBody = new BodyBuilder();
			UrlBody.TextBody = email.Body;

			mail.Body = UrlBody.ToMessageBody();

			try
			{
				using var smtp = new SmtpClient();

				smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;
				smtp.Connect(_options.Host, _options.Port, MailKit.Security.SecureSocketOptions.StartTls);
				// Only for development/testing - bypass certificate validation

				// Authenticate and send email
				//smtp.Authenticate(_options.Email, _options.Password);
				smtp.Authenticate(_options.Email, _options.Password);
				smtp.Send(mail);
				smtp.Disconnect(true);

			}
			catch (Exception ex)
			{
				Console.WriteLine($"{ex.Message}");
				throw;
			}

		}
			



		
	}
}
