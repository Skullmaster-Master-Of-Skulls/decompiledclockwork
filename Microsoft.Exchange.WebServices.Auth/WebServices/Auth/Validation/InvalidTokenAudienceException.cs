using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for InvalidTokenAudienceException
	/// </summary>
	// Token: 0x02000012 RID: 18
	public class InvalidTokenAudienceException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the InvalidTokenAudienceException class.
		/// </summary>
		/// <param name="message">message describing that the audience is invalid</param>
		// Token: 0x06000050 RID: 80 RVA: 0x000033B9 File Offset: 0x000015B9
		public InvalidTokenAudienceException(string message)
			: base(message)
		{
		}
	}
}
