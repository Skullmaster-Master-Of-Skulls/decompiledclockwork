using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores a user's password hash
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200001B RID: 27
	public interface IUserPasswordStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Set the user password hash
		/// </summary>
		/// <param name="user"></param>
		/// <param name="passwordHash"></param>
		/// <returns></returns>
		// Token: 0x06000047 RID: 71
		Task SetPasswordHashAsync(TUser user, string passwordHash);

		/// <summary>
		///     Get the user password hash
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000048 RID: 72
		Task<string> GetPasswordHashAsync(TUser user);

		/// <summary>
		///     Returns true if a user has a password set
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000049 RID: 73
		Task<bool> HasPasswordAsync(TUser user);
	}
}
