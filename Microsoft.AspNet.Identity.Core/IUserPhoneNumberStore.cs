using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores a user's phone number
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200000B RID: 11
	public interface IUserPhoneNumberStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Set the user's phone number
		/// </summary>
		/// <param name="user"></param>
		/// <param name="phoneNumber"></param>
		/// <returns></returns>
		// Token: 0x06000024 RID: 36
		Task SetPhoneNumberAsync(TUser user, string phoneNumber);

		/// <summary>
		///     Get the user phone number
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000025 RID: 37
		Task<string> GetPhoneNumberAsync(TUser user);

		/// <summary>
		///     Returns true if the user phone number is confirmed
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000026 RID: 38
		Task<bool> GetPhoneNumberConfirmedAsync(TUser user);

		/// <summary>
		///     Sets whether the user phone number is confirmed
		/// </summary>
		/// <param name="user"></param>
		/// <param name="confirmed"></param>
		/// <returns></returns>
		// Token: 0x06000027 RID: 39
		Task SetPhoneNumberConfirmedAsync(TUser user, bool confirmed);
	}
}
