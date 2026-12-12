using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that maps users to their roles
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x0200002D RID: 45
	public interface IUserRoleStore<TUser> : IUserRoleStore<TUser, string>, IUserStore<TUser, string>, IDisposable where TUser : class, IUser<string>
	{
	}
}
