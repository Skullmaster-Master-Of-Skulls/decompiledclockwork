using System;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Stores information which can be used to implement account lockout, including access failures and lockout status
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x0200000D RID: 13
	public interface IUserLockoutStore<TUser, in TKey> : IUserStore<TUser, TKey>, IDisposable where TUser : class, IUser<TKey>
	{
		/// <summary>
		///     Returns the DateTimeOffset that represents the end of a user's lockout, any time in the past should be considered
		///     not locked out.
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000028 RID: 40
		Task<DateTimeOffset> GetLockoutEndDateAsync(TUser user);

		/// <summary>
		///     Locks a user out until the specified end date (set to a past date, to unlock a user)
		/// </summary>
		/// <param name="user"></param>
		/// <param name="lockoutEnd"></param>
		/// <returns></returns>
		// Token: 0x06000029 RID: 41
		Task SetLockoutEndDateAsync(TUser user, DateTimeOffset lockoutEnd);

		/// <summary>
		///     Used to record when an attempt to access the user has failed
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600002A RID: 42
		Task<int> IncrementAccessFailedCountAsync(TUser user);

		/// <summary>
		///     Used to reset the access failed count, typically after the account is successfully accessed
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600002B RID: 43
		Task ResetAccessFailedCountAsync(TUser user);

		/// <summary>
		///     Returns the current number of failed access attempts.  This number usually will be reset whenever the password is
		///     verified or the account is locked out.
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600002C RID: 44
		Task<int> GetAccessFailedCountAsync(TUser user);

		/// <summary>
		///     Returns whether the user can be locked out.
		/// </summary>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600002D RID: 45
		Task<bool> GetLockoutEnabledAsync(TUser user);

		/// <summary>
		///     Sets whether the user can be locked out.
		/// </summary>
		/// <param name="user"></param>
		/// <param name="enabled"></param>
		/// <returns></returns>
		// Token: 0x0600002E RID: 46
		Task SetLockoutEnabledAsync(TUser user, bool enabled);
	}
}
