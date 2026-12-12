using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores a user's security stamp
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000017 RID: 23
	public interface IUserSecurityStampStore<TUser> : IUserSecurityStampStore<TUser, string>, IUserStore<TUser, string>, IDisposable where TUser : class, IUser<string>
	{
	}
}
