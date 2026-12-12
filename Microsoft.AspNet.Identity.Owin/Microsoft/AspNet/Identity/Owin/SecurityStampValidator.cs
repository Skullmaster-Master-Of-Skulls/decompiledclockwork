using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Owin.Security.Cookies;

namespace Microsoft.AspNet.Identity.Owin
{
	/// <summary>
	///     Static helper class used to configure a CookieAuthenticationProvider to validate a cookie against a user's security
	///     stamp
	/// </summary>
	// Token: 0x02000010 RID: 16
	public static class SecurityStampValidator
	{
		/// <summary>
		///     Can be used as the ValidateIdentity method for a CookieAuthenticationProvider which will check a user's security
		///     stamp after validateInterval
		///     Rejects the identity if the stamp changes, and otherwise will call regenerateIdentity to sign in a new
		///     ClaimsIdentity
		/// </summary>
		/// <typeparam name="TManager"></typeparam>
		/// <typeparam name="TUser"></typeparam>
		/// <param name="validateInterval"></param>
		/// <param name="regenerateIdentity"></param>
		/// <returns></returns>
		// Token: 0x06000055 RID: 85 RVA: 0x00003B3F File Offset: 0x00001D3F
		public static Func<CookieValidateIdentityContext, Task> OnValidateIdentity<TManager, TUser>(TimeSpan validateInterval, Func<TManager, TUser, Task<ClaimsIdentity>> regenerateIdentity) where TManager : UserManager<TUser, string> where TUser : class, IUser<string>
		{
			return SecurityStampValidator.OnValidateIdentity<TManager, TUser, string>(validateInterval, regenerateIdentity, (ClaimsIdentity id) => id.GetUserId());
		}

		/// <summary>
		///     Can be used as the ValidateIdentity method for a CookieAuthenticationProvider which will check a user's security
		///     stamp after validateInterval
		///     Rejects the identity if the stamp changes, and otherwise will call regenerateIdentity to sign in a new
		///     ClaimsIdentity
		/// </summary>
		/// <typeparam name="TManager"></typeparam>
		/// <typeparam name="TUser"></typeparam>
		/// <typeparam name="TKey"></typeparam>
		/// <param name="validateInterval"></param>
		/// <param name="regenerateIdentityCallback"></param>
		/// <param name="getUserIdCallback"></param>
		/// <returns></returns>
		// Token: 0x06000056 RID: 86 RVA: 0x0000401C File Offset: 0x0000221C
		public static Func<CookieValidateIdentityContext, Task> OnValidateIdentity<TManager, TUser, TKey>(TimeSpan validateInterval, Func<TManager, TUser, Task<ClaimsIdentity>> regenerateIdentityCallback, Func<ClaimsIdentity, TKey> getUserIdCallback) where TManager : UserManager<TUser, TKey> where TUser : class, IUser<TKey> where TKey : IEquatable<TKey>
		{
			if (getUserIdCallback == null)
			{
				throw new ArgumentNullException("getUserIdCallback");
			}
			return async delegate(CookieValidateIdentityContext context)
			{
				DateTimeOffset currentUtc = DateTimeOffset.UtcNow;
				if (context.Options != null && context.Options.SystemClock != null)
				{
					currentUtc = context.Options.SystemClock.UtcNow;
				}
				DateTimeOffset? issuedUtc = context.Properties.IssuedUtc;
				bool validate = issuedUtc == null;
				if (issuedUtc != null)
				{
					TimeSpan timeSpan = currentUtc.Subtract(issuedUtc.Value);
					validate = timeSpan > validateInterval;
				}
				if (validate)
				{
					TManager manager = context.OwinContext.GetUserManager<TManager>();
					TKey userId = getUserIdCallback(context.Identity);
					if (manager != null && userId != null)
					{
						TUser user = await manager.FindByIdAsync(userId).WithCurrentCulture<TUser>();
						bool reject = true;
						if (user != null && manager.SupportsUserSecurityStamp)
						{
							string securityStamp = context.Identity.FindFirstValue("AspNet.Identity.SecurityStamp");
							if (securityStamp == await manager.GetSecurityStampAsync(userId).WithCurrentCulture<string>())
							{
								reject = false;
								if (regenerateIdentityCallback != null)
								{
									ClaimsIdentity identity = await regenerateIdentityCallback(manager, user).WithCurrentCulture<ClaimsIdentity>();
									if (identity != null)
									{
										context.Properties.IssuedUtc = null;
										context.Properties.ExpiresUtc = null;
										context.OwinContext.Authentication.SignIn(context.Properties, new ClaimsIdentity[] { identity });
									}
								}
							}
						}
						if (reject)
						{
							context.RejectIdentity();
							context.OwinContext.Authentication.SignOut(new string[] { context.Options.AuthenticationType });
						}
					}
				}
			};
		}
	}
}
