using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Creates a ClaimsIdentity from a User
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000033 RID: 51
	public class ClaimsIdentityFactory<TUser> : ClaimsIdentityFactory<TUser, string> where TUser : class, IUser<string>
	{
	}
}
