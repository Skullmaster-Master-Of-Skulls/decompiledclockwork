using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for MissingFieldException
	/// </summary>
	// Token: 0x02000018 RID: 24
	internal class MissingFieldException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the MissingFieldException class.
		/// </summary>
		/// <param name="fieldName">name of the missing field</param>
		// Token: 0x06000059 RID: 89 RVA: 0x0000343B File Offset: 0x0000163B
		public MissingFieldException(string fieldName)
			: base(string.Format(Strings.MissingField, fieldName))
		{
		}
	}
}
