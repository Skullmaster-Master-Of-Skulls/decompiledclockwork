using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Interface for creating a ClaimsIdentity from a user
	/// </summary>
	/// <typeparam name="TUser"></typeparam>
	// Token: 0x02000019 RID: 25
	public interface IClaimsIdentityFactory<TUser> where TUser : class, IUser
	{
		/// <summary>
		///     Create a ClaimsIdentity from an user using a UserManager
		/// </summary>
		/// <param name="manager"></param>
		/// <param name="user"></param>
		/// <param name="authenticationType"></param>
		/// <returns></returns>
		// Token: 0x06000040 RID: 64
		Task<ClaimsIdentity> CreateAsync(UserManager<TUser> manager, TUser user, string authenticationType);
	}
}
