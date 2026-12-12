using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Abstraction for password hashing methods
	/// </summary>
	// Token: 0x02000039 RID: 57
	public interface IPasswordHasher
	{
		/// <summary>
		///     Hash a password
		/// </summary>
		/// <param name="password"></param>
		/// <returns></returns>
		// Token: 0x060000EC RID: 236
		string HashPassword(string password);

		/// <summary>
		///     Verify that a password matches the hashed password
		/// </summary>
		/// <param name="hashedPassword"></param>
		/// <param name="providedPassword"></param>
		/// <returns></returns>
		// Token: 0x060000ED RID: 237
		PasswordVerificationResult VerifyHashedPassword(string hashedPassword, string providedPassword);
	}
}
