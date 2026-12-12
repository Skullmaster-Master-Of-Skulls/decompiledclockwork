using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores user specific claims
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000035 RID: 53
	public interface IUserClaimStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Returns the claims for the user with the issuer set
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x060000E5 RID: 229
		Task<IList<Claim>> GetClaimsAsync(TUser user);

		/// <summary>
		///     Add a new user claim
		/// </summary>
		/// <param name="user"></param>
		/// <param name="claim"></param>
		/// <returns></returns>
		// Token: 0x060000E6 RID: 230
		Task AddClaimAsync(TUser user, Claim claim);

		/// <summary>
		///     Remove a user claim
		/// </summary>
		/// <param name="user"></param>
		/// <param name="claim"></param>
		/// <returns></returns>
		// Token: 0x060000E7 RID: 231
		Task RemoveClaimAsync(TUser user, Claim claim);
	}
}
