using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that exposes an IQueryable roles
	/// </summary>
	/// <typeparam name="TRole"></typeparam>
	// Token: 0x02000013 RID: 19
	public interface IQueryableRoleStore<TRole> : IQueryableRoleStore<TRole, string>, IRoleStore<TRole, string>, IDisposable where TRole : IRole<string>
	{
	}
}
