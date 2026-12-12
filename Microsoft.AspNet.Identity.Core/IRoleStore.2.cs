using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that exposes basic role management
	/// </summary>
	/// <typeparam name="TRole"></typeparam>
	// Token: 0x02000029 RID: 41
	public interface IRoleStore<TRole> : IRoleStore<TRole, string>, IDisposable where TRole : IRole<string>
	{
	}
}
