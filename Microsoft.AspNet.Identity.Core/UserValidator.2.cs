using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Validates users before they are saved
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000047 RID: 71
	public class UserValidator<TUser> : UserValidator<TUser, string> where TUser : class, IUser<string>
	{
		/// <summary>
		///     Constructor
		/// </summary>
		/// <param name="manager"></param>
		// Token: 0x060001AD RID: 429 RVA: 0x00010E3E File Offset: 0x0000F03E
		public UserValidator(UserManager<TUser, string> manager)
			: base(manager)
		{
		}
	}
}
