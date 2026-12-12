using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of error handling used for service method calls. 
	/// </summary>
	// Token: 0x02000240 RID: 576
	internal enum ServiceErrorHandling
	{
		/// <summary>
		/// Service method should return the error(s).
		/// </summary>
		// Token: 0x040011C0 RID: 4544
		ReturnErrors,
		/// <summary>
		/// Service method should throw exception when error occurs.
		/// </summary>
		// Token: 0x040011C1 RID: 4545
		ThrowOnError
	}
}
