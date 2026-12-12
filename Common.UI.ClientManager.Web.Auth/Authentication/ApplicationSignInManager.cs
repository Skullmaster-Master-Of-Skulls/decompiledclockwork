using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using ClockWorkLogger;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using TechnoPro.ClockWorkServer.Contracts.DTO.Authentication;
using TechnoPro.Common.UI.ClientManager.Web.Core.Authentication;
using TechnoPro.Common.UI.Web.Entity.AuthenticationAuthorization;

namespace TechnoPro.Common.UI.ClientManager.Web.Auth.Authentication
{
	// Token: 0x02000010 RID: 16
	public class ApplicationSignInManager : SignInManager<ClockWorkApplicationUser, string>
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00004D61 File Offset: 0x00002F61
		public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager)
			: base(userManager, authenticationManager)
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004D70 File Offset: 0x00002F70
		public override Task<ClaimsIdentity> CreateUserIdentityAsync(ClockWorkApplicationUser user)
		{
			return user.GenerateUserIdentityAsync((ApplicationUserManager)base.UserManager);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004D94 File Offset: 0x00002F94
		public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
		{
			return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004DB8 File Offset: 0x00002FB8
		public override async Task<SignInStatus> PasswordSignInAsync(string userName, string password, bool isPersistent, bool shouldLockout)
		{
			CWLogger.Logger.Debug("ApplicationSignInManager::PasswordSignInAsync: ...");
			IWebAuthenticationAuthorizationWebClientManager wam = new WebAuthenticationAuthorizationWebClientManager();
			AuthenticationAndAuthorizationResultDTO foundUser = wam.TryToAuthenticateUser(userName, password);
			bool flag = foundUser != null;
			SignInStatus signInStatus;
			if (flag)
			{
				ClockWorkApplicationUser clockWorkApplicationUser = new ClockWorkApplicationUser();
				ClockWorkUserDTO clockWorkUser = foundUser.ClockWorkUser;
				clockWorkApplicationUser.UserName = ((clockWorkUser != null) ? clockWorkUser.StudentNumber : null);
				ClockWorkApplicationUser user = clockWorkApplicationUser;
				ICollection<IdentityUserClaim> claims = user.Claims;
				IdentityUserClaim identityUserClaim = new IdentityUserClaim();
				identityUserClaim.ClaimType = "pid";
				ClockWorkUserDTO clockWorkUser2 = foundUser.ClockWorkUser;
				identityUserClaim.ClaimValue = ((clockWorkUser2 != null) ? clockWorkUser2.ClockWorkPid : 0).ToString();
				claims.Add(identityUserClaim);
				await this.SignInAsync(user, isPersistent, true);
				signInStatus = SignInStatus.Success;
			}
			else
			{
				SignInStatus signInStatus2 = await Task.FromResult<SignInStatus>(SignInStatus.Failure);
				signInStatus = signInStatus2;
			}
			return signInStatus;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004E1C File Offset: 0x0000301C
		public override async Task SignInAsync(ClockWorkApplicationUser user, bool isPersistent, bool rememberBrowser)
		{
			IWebAuthenticationAuthorizationWebClientManager wam = new WebAuthenticationAuthorizationWebClientManager();
			ClockWorkIdentity clockworkIdentity = new ClockWorkIdentity
			{
				PersonId = ((user != null) ? user.PersonId : 0),
				AlternateContactId = ((user != null) ? user.AlternateContactId : 0),
				InstructorId = ((user != null) ? user.InstructorId : 0),
				IsAuthenticated = true,
				NotetakerId = ((user != null) ? user.NotetakerId : 0),
				StudentNumber = ((user != null) ? user.StudentNumber : null),
				UserName = ((user != null) ? user.UserName : null)
			};
			wam.SetCurrentClockWorkIdentity(clockworkIdentity);
		}
	}
}
