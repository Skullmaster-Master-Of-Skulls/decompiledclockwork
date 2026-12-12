using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that exposes basic user management apis
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x0200003A RID: 58
	public interface IUserStore<TUser> : IUserStore<TUser, string>, IDisposable where TUser : class, IUser<string>
	{
	}
}
