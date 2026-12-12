using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface to generate user tokens
	/// </summary>
	// Token: 0x02000009 RID: 9
	public interface IUserTokenProvider<TUser, TKey> where TUser : class, IUser<TKey> where TKey : IEquatable<TKey>
	{
		/// <summary>
		///     Generate a token for a user with a specific purpose
		/// </summary>
		/// <param name="purpose"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600001B RID: 27
		Task<string> GenerateAsync(string purpose, UserManager<TUser, TKey> manager, TUser user);

		/// <summary>
		///     Validate a token for a user with a specific purpose
		/// </summary>
		/// <param name="purpose"></param>
		/// <param name="token"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600001C RID: 28
		Task<bool> ValidateAsync(string purpose, string token, UserManager<TUser, TKey> manager, TUser user);

		/// <summary>
		///     Notifies the user that a token has been generated, for example an email or sms could be sent, or 
		///     this can be a no-op
		/// </summary>
		/// <param name="token"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600001D RID: 29
		Task NotifyAsync(string token, UserManager<TUser, TKey> manager, TUser user);

		/// <summary>
		///     Returns true if provider can be used for this user, i.e. could require a user to have an email
		/// </summary>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600001E RID: 30
		Task<bool> IsValidProviderForUserAsync(UserManager<TUser, TKey> manager, TUser user);
	}
}
