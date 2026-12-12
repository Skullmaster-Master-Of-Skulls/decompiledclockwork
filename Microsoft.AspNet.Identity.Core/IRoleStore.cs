using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that exposes basic role management
	/// </summary>
	/// <typeparam name="TRole"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000011 RID: 17
	public interface IRoleStore<TRole, in TKey> : IDisposable where TRole : IRole<TKey>
	{
		/// <summary>
		///     Create a new role
		/// </summary>
		/// <param name="role"></param>
		/// <returns></returns>
		// Token: 0x06000036 RID: 54
		Task CreateAsync(TRole role);

		/// <summary>
		///     Update a role
		/// </summary>
		/// <param name="role"></param>
		/// <returns></returns>
		// Token: 0x06000037 RID: 55
		Task UpdateAsync(TRole role);

		/// <summary>
		///     Delete a role
		/// </summary>
		/// <param name="role"></param>
		/// <returns></returns>
		// Token: 0x06000038 RID: 56
		Task DeleteAsync(TRole role);

		/// <summary>
		///     Find a role by id
		/// </summary>
		/// <param name="roleId"></param>
		/// <returns></returns>
		// Token: 0x06000039 RID: 57
		Task<TRole> FindByIdAsync(TKey roleId);

		/// <summary>
		///     Find a role by name
		/// </summary>
		/// <param name="roleName"></param>
		/// <returns></returns>
		// Token: 0x0600003A RID: 58
		Task<TRole> FindByNameAsync(string roleName);
	}
}
