using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for TokenRequiresValidationException
	/// </summary>
	// Token: 0x0200001A RID: 26
	public class TokenRequiresValidationException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the TokenRequiresValidationException class.
		/// </summary>
		// Token: 0x0600005B RID: 91 RVA: 0x0000345C File Offset: 0x0000165C
		public TokenRequiresValidationException()
			: base(Strings.RequiresValidation)
		{
		}
	}
}
