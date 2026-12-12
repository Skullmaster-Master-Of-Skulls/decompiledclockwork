using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores a user's email
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200000F RID: 15
	public interface IUserEmailStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Set the user email
		/// </summary>
		/// <param name="user"></param>
		/// <param name="email"></param>
		/// <returns></returns>
		// Token: 0x06000031 RID: 49
		Task SetEmailAsync(TUser user, string email);

		/// <summary>
		///     Get the user email
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000032 RID: 50
		Task<string> GetEmailAsync(TUser user);

		/// <summary>
		///     Returns true if the user email is confirmed
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000033 RID: 51
		Task<bool> GetEmailConfirmedAsync(TUser user);

		/// <summary>
		///     Sets whether the user email is confirmed
		/// </summary>
		/// <param name="user"></param>
		/// <param name="confirmed"></param>
		/// <returns></returns>
		// Token: 0x06000034 RID: 52
		Task SetEmailConfirmedAsync(TUser user, bool confirmed);

		/// <summary>
		///     Returns the user associated with this email
		/// </summary>
		/// <param name="email"></param>
		/// <returns></returns>
		// Token: 0x06000035 RID: 53
		Task<TUser> FindByEmailAsync(string email);
	}
}
