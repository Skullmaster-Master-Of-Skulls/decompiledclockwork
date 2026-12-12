using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     TokenProvider that generates time based codes using the user's security stamp
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000020 RID: 32
	public class TotpSecurityStampBasedTokenProvider<TUser, TKey> : IUserTokenProvider<TUser, TKey> where TUser : class, IUser<TKey> where TKey : IEquatable<TKey>
	{
		/// <summary>
		///     This token provider does not notify the user by default
		/// </summary>
		/// <param name="token"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600005E RID: 94 RVA: 0x0000294A File Offset: 0x00000B4A
		public virtual Task NotifyAsync(string token, UserManager<TUser, TKey> manager, TUser user)
		{
			return Task.FromResult<int>(0);
		}

		/// <summary>
		///     Returns true if the provider can generate tokens for the user, by default this is equal to
		///     manager.SupportsUserSecurityStamp
		/// </summary>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600005F RID: 95 RVA: 0x00002952 File Offset: 0x00000B52
		public virtual Task<bool> IsValidProviderForUserAsync(UserManager<TUser, TKey> manager, TUser user)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			return Task.FromResult<bool>(manager.SupportsUserSecurityStamp);
		}

		/// <summary>
		///     Generate a token for the user using their security stamp
		/// </summary>
		/// <param name="purpose"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000060 RID: 96 RVA: 0x00002B38 File Offset: 0x00000D38
		public virtual async Task<string> GenerateAsync(string purpose, UserManager<TUser, TKey> manager, TUser user)
		{
			SecurityToken token = await manager.CreateSecurityTokenAsync(user.Id).WithCurrentCulture<SecurityToken>();
			string modifier = await this.GetUserModifierAsync(purpose, manager, user).WithCurrentCulture<string>();
			return Rfc6238AuthenticationService.GenerateCode(token, modifier).ToString("D6", CultureInfo.InvariantCulture);
		}

		/// <summary>
		///     Validate the token for the user
		/// </summary>
		/// <param name="purpose"></param>
		/// <param name="token"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000061 RID: 97 RVA: 0x00002D78 File Offset: 0x00000F78
		public virtual async Task<bool> ValidateAsync(string purpose, string token, UserManager<TUser, TKey> manager, TUser user)
		{
			int code;
			bool flag;
			if (!int.TryParse(token, out code))
			{
				flag = false;
			}
			else
			{
				SecurityToken securityToken = await manager.CreateSecurityTokenAsync(user.Id).WithCurrentCulture<SecurityToken>();
				string modifier = await this.GetUserModifierAsync(purpose, manager, user).WithCurrentCulture<string>();
				flag = securityToken != null && Rfc6238AuthenticationService.ValidateCode(securityToken, code, modifier);
			}
			return flag;
		}

		/// <summary>
		///     Used for entropy in the token, uses the user.Id by default
		/// </summary>
		/// <param name="purpose"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000062 RID: 98 RVA: 0x00002DE0 File Offset: 0x00000FE0
		public virtual Task<string> GetUserModifierAsync(string purpose, UserManager<TUser, TKey> manager, TUser user)
		{
			return Task.FromResult<string>(string.Concat(new object[] { "Totp:", purpose, ":", user.Id }));
		}
	}
}
