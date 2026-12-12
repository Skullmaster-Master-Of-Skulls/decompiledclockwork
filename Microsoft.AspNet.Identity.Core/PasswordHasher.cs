using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Implements password hashing methods
	/// </summary>
	// Token: 0x0200003B RID: 59
	public class PasswordHasher : IPasswordHasher
	{
		/// <summary>
		///     Hash a password
		/// </summary>
		/// <param name="password"></param>
		/// <returns></returns>
		// Token: 0x060000EE RID: 238 RVA: 0x000066C4 File Offset: 0x000048C4
		public virtual string HashPassword(string password)
		{
			return Crypto.HashPassword(password);
		}

		/// <summary>
		///     Verify that a password matches the hashedPassword
		/// </summary>
		/// <param name="hashedPassword"></param>
		/// <param name="providedPassword"></param>
		/// <returns></returns>
		// Token: 0x060000EF RID: 239 RVA: 0x000066CC File Offset: 0x000048CC
		public virtual PasswordVerificationResult VerifyHashedPassword(string hashedPassword, string providedPassword)
		{
			if (Crypto.VerifyHashedPassword(hashedPassword, providedPassword))
			{
				return PasswordVerificationResult.Success;
			}
			return PasswordVerificationResult.Failed;
		}
	}
}
