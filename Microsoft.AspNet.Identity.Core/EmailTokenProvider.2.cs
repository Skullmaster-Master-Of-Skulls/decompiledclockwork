using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     TokenProvider that generates tokens from the user's security stamp and notifies a user via their email
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000022 RID: 34
	public class EmailTokenProvider<TUser> : EmailTokenProvider<TUser, string> where TUser : class, IUser<string>
	{
	}
}
