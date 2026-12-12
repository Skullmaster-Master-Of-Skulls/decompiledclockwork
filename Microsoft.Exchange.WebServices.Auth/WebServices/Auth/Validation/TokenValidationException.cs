using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for TokenValidationException
	/// </summary>
	// Token: 0x02000011 RID: 17
	public abstract class TokenValidationException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the TokenValidationException class
		/// </summary>
		// Token: 0x0600004D RID: 77 RVA: 0x0000339E File Offset: 0x0000159E
		public TokenValidationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the TokenValidationException class
		/// </summary>
		/// <param name="message">message to show</param>
		/// <param name="innerException">Inner exceptioin object.</param>
		// Token: 0x0600004E RID: 78 RVA: 0x000033A6 File Offset: 0x000015A6
		public TokenValidationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the TokenValidationException class
		/// </summary>
		/// <param name="message">information about the exceptions cause</param>
		// Token: 0x0600004F RID: 79 RVA: 0x000033B0 File Offset: 0x000015B0
		public TokenValidationException(string message)
			: base(message)
		{
		}
	}
}
