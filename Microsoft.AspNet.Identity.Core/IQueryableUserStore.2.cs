using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that exposes an IQueryable users
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000015 RID: 21
	public interface IQueryableUserStore<TUser> : IQueryableUserStore<TUser, string>, IUserStore<TUser, string>, IDisposable where TUser : class, IUser<string>
	{
	}
}
