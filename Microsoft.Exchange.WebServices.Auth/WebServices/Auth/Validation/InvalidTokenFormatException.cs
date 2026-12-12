using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for InvalidTokenFormatException
	/// </summary>
	// Token: 0x02000013 RID: 19
	public class InvalidTokenFormatException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the InvalidTokenFormatException class.
		/// </summary>
		/// <param name="message">message describing actual count vs. expected field count</param>
		// Token: 0x06000051 RID: 81 RVA: 0x000033C2 File Offset: 0x000015C2
		public InvalidTokenFormatException(string message)
			: base(message)
		{
		}
	}
}
