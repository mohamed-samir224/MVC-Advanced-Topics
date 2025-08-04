using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.DomainModel.Identity
{
	public class AppUser : IdentityUser
	{
		public bool IsAgree { get; set; }
	}
}
