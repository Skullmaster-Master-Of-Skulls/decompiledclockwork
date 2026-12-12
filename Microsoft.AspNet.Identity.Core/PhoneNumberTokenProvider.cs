using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     TokenProvider that generates tokens from the user's security stamp and notifies a user via their phone number
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	/// <typeparam name="TKey"></typeparam>
	// Token: 0x02000023 RID: 35
	public class PhoneNumberTokenProvider<TUser, TKey> : TotpSecurityStampBasedTokenProvider<TUser, TKey> where TUser : class, IUser<TKey> where TKey : IEquatable<TKey>
	{
		/// <summary>
		///     Message contents which should contain a format string which the token will be the only argument
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003238 File Offset: 0x00001438
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003249 File Offset: 0x00001449
		public string MessageFormat
		{
			get
			{
				return this._body ?? "{0}";
			}
			set
			{
				this._body = value;
			}
		}

		/// <summary>
		///     Returns true if the user has a phone number set
		/// </summary>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x0600006F RID: 111 RVA: 0x00003410 File Offset: 0x00001610
		public override async Task<bool> IsValidProviderForUserAsync(UserManager<TUser, TKey> manager, TUser user)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			string phoneNumber = await manager.GetPhoneNumberAsync(user.Id).WithCurrentCulture<string>();
			return !string.IsNullOrWhiteSpace(phoneNumber) && await manager.IsPhoneNumberConfirmedAsync(user.Id).WithCurrentCulture<bool>();
		}

		/// <summary>
		///     Returns the phone number of the user for entropy in the token
		/// </summary>
		/// <param name="purpose"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000070 RID: 112 RVA: 0x00003590 File Offset: 0x00001790
		public override async Task<string> GetUserModifierAsync(string purpose, UserManager<TUser, TKey> manager, TUser user)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			string phoneNumber = await manager.GetPhoneNumberAsync(user.Id).WithCurrentCulture<string>();
			return "PhoneNumber:" + purpose + ":" + phoneNumber;
		}

		/// <summary>
		///     Notifies the user with a token via sms using the MessageFormat
		/// </summary>
		/// <param name="token"></param>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <returns></returns>
		// Token: 0x06000071 RID: 113 RVA: 0x000035F0 File Offset: 0x000017F0
		public override Task NotifyAsync(string token, UserManager<TUser, TKey> manager, TUser user)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			return manager.SendSmsAsync(user.Id, string.Format(CultureInfo.CurrentCulture, this.MessageFormat, new object[] { token }));
		}

		// Token: 0x04000012 RID: 18
		private string _body;
	}
}
