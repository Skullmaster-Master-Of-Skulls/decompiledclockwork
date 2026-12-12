using System;
using System.Linq;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface that exposes an IQueryable users
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000014 RID: 20
	public interface IQueryableUserStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     IQueryable users
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003C RID: 60
		IQueryable<TUser> Users { get; }
	}
}
