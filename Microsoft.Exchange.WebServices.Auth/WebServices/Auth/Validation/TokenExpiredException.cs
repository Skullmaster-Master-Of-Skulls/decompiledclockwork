using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for TokenExpiredException
	/// </summary>
	// Token: 0x02000019 RID: 25
	public class TokenExpiredException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the TokenExpiredException class.
		/// </summary>
		/// <param name="message">message describing that the token is expired</param>
		// Token: 0x0600005A RID: 90 RVA: 0x00003453 File Offset: 0x00001653
		public TokenExpiredException(string message)
			: base(message)
		{
		}
	}
}
