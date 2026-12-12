using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores whether two factor authentication is enabled for a user
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200000E RID: 14
	public interface IUserTwoFactorStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Sets whether two factor authentication is enabled for the user
		/// </summary>
		/// <param name="user"></param>
		/// <param name="enabled"></param>
		/// <returns></returns>
		// Token: 0x0600002F RID: 47
		Task SetTwoFactorEnabledAsync(TUser user, bool enabled);

		/// <summary>
		///     Returns whether two factor authentication is enabled for the user
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000030 RID: 48
		Task<bool> GetTwoFactorEnabledAsync(TUser user);
	}
}
