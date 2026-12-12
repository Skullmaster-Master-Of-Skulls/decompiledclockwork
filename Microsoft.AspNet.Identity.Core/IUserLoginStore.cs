using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that maps users to login providers, i.e. Google, Facebook, Twitter, Microsoft
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000037 RID: 55
	public interface IUserLoginStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Adds a user login with the specified provider and key
		/// </summary>
		/// <param name="user"></param>
		/// <param name="login"></param>
		/// <returns></returns>
		// Token: 0x060000E8 RID: 232
		Task AddLoginAsync(TUser user, UserLoginInfo login);

		/// <summary>
		///     Removes the user login with the specified combination if it exists
		/// </summary>
		/// <param name="user"></param>
		/// <param name="login"></param>
		/// <returns></returns>
		// Token: 0x060000E9 RID: 233
		Task RemoveLoginAsync(TUser user, UserLoginInfo login);

		/// <summary>
		///     Returns the linked accounts for this user
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x060000EA RID: 234
		Task<IList<UserLoginInfo>> GetLoginsAsync(TUser user);

		/// <summary>
		///     Returns the user associated with this login
		/// </summary>
		/// <returns></returns>
		// Token: 0x060000EB RID: 235
		Task<TUser> FindAsync(UserLoginInfo login);
	}
}
