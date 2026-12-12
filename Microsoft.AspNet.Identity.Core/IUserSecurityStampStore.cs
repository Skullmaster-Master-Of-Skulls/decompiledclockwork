using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores a user's security stamp
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000016 RID: 22
	public interface IUserSecurityStampStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Set the security stamp for the user
		/// </summary>
		/// <param name="user"></param>
		/// <param name="stamp"></param>
		/// <returns></returns>
		// Token: 0x0600003D RID: 61
		Task SetSecurityStampAsync(TUser user, string stamp);

		/// <summary>
		///     Get the user security stamp
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600003E RID: 62
		Task<string> GetSecurityStampAsync(TUser user);
	}
}
