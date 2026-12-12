using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for InvalidTokenVersionException
	/// </summary>
	// Token: 0x02000015 RID: 21
	public class InvalidTokenVersionException : InvalidTokenFormatException
	{
		/// <summary>
		/// Initializes a new instance of the InvalidTokenVersionException class.
		/// </summary>
		/// <param name="message">message describing actual token version vs. expected version</param>
		// Token: 0x06000054 RID: 84 RVA: 0x000033E6 File Offset: 0x000015E6
		public InvalidTokenVersionException(string message)
			: base(message)
		{
		}
	}
}
