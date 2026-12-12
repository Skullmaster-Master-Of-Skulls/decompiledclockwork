using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     UserManager for users where the primary key for the User is of type string
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000045 RID: 69
	public class UserManager<TUser> : UserManager<TUser, string> where TUser : class, IUser<string>
	{
		/// <summary>
		///     Constructor
		/// </summary>
		/// <param name="store"></param>
		// Token: 0x060001A2 RID: 418 RVA: 0x0001063C File Offset: 0x0000E83C
		public UserManager(IUserStore<TUser> store)
			: base(store)
		{
		}
	}
}
