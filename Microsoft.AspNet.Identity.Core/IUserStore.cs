using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that exposes basic user management apis
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200000A RID: 10
	public interface IUserStore<TUser, in TKey> : IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Insert a new user
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600001F RID: 31
		Task CreateAsync(TUser user);

		/// <summary>
		///     Update a user
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000020 RID: 32
		Task UpdateAsync(TUser user);

		/// <summary>
		///     Delete a user
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000021 RID: 33
		Task DeleteAsync(TUser user);

		/// <summary>
		///     Finds a user
		/// </summary>
		/// <param name="userId"></param>
		/// <returns></returns>
		// Token: 0x06000022 RID: 34
		Task<TUser> FindByIdAsync(TKey userId);

		/// <summary>
		///     Find a user by name
		/// </summary>
		/// <param name="userName"></param>
		/// <returns></returns>
		// Token: 0x06000023 RID: 35
		Task<TUser> FindByNameAsync(string userName);
	}
}
