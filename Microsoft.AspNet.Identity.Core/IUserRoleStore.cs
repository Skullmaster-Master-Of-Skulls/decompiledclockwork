using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that maps users to their roles
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200002C RID: 44
	public interface IUserRoleStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Adds a user to a role
		/// </summary>
		/// <param name="user"></param>
		/// <param name="roleName"></param>
		/// <returns></returns>
		// Token: 0x06000092 RID: 146
		Task AddToRoleAsync(TUser user, string roleName);

		/// <summary>
		///     Removes the role for the user
		/// </summary>
		/// <param name="user"></param>
		/// <param name="roleName"></param>
		/// <returns></returns>
		// Token: 0x06000093 RID: 147
		Task RemoveFromRoleAsync(TUser user, string roleName);

		/// <summary>
		///     Returns the roles for this user
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000094 RID: 148
		Task<IList<string>> GetRolesAsync(TUser user);

		/// <summary>
		///     Returns true if a user is in the role
		/// </summary>
		/// <param name="user"></param>
		/// <param name="roleName"></param>
		/// <returns></returns>
		// Token: 0x06000095 RID: 149
		Task<bool> IsInRoleAsync(TUser user, string roleName);
	}
}
