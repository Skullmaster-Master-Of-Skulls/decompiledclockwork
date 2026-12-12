using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that maps users to login providers, i.e. Google, Facebook, Twitter, Microsoft
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000038 RID: 56
	public interface IUserLoginStore<TUser> : IUserLoginStore<TUser, string>, IUserStore<TUser, string>, IDisposable where TUser : class, IUser<string>
	{
	}
}
