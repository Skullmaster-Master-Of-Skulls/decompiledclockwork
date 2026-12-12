using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for MetadataAccessException
	/// </summary>
	// Token: 0x02000017 RID: 23
	public class MetadataAccessException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the MetadataAccessException class.
		/// </summary>
		/// <param name="details">message describing the specific error encountered while retrieving the Metadocument</param>
		// Token: 0x06000058 RID: 88 RVA: 0x00003423 File Offset: 0x00001623
		public MetadataAccessException(string details)
			: base(string.Format(Strings.MetadataAccessFailure, details))
		{
		}
	}
}
