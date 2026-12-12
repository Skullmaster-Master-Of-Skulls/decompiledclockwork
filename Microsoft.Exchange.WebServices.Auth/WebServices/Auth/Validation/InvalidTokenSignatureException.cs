using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for InvalidTokenSignatureException
	/// </summary>
	// Token: 0x02000014 RID: 20
	public class InvalidTokenSignatureException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the InvalidTokenSignatureException class.
		/// </summary>
		// Token: 0x06000052 RID: 82 RVA: 0x000033CB File Offset: 0x000015CB
		public InvalidTokenSignatureException()
			: this(Strings.InvalidTokenSignatureException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the InvalidTokenSignatureException class.
		/// </summary>
		/// <param name="message">description of the reason for the exception</param>
		// Token: 0x06000053 RID: 83 RVA: 0x000033DD File Offset: 0x000015DD
		public InvalidTokenSignatureException(string message)
			: base(message)
		{
		}
	}
}
