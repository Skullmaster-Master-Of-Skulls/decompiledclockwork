using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     TokenProvider that generates tokens from the user's security stamp and notifies a user via their phone number
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000024 RID: 36
	public class PhoneNumberTokenProvider<TUser> : PhoneNumberTokenProvider<TUser, string> where TUser : class, IUser<string>
	{
	}
}
