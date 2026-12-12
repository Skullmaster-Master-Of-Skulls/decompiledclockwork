using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the types of Autodiscover endpoints that are available.
	/// </summary>
	// Token: 0x020001E4 RID: 484
	[Flags]
	internal enum AutodiscoverEndpoints
	{
		/// <summary>
		/// No endpoints available.
		/// </summary>
		// Token: 0x04000D2C RID: 3372
		None = 0,
		/// <summary>
		/// The "legacy" Autodiscover endpoint.
		/// </summary>
		// Token: 0x04000D2D RID: 3373
		Legacy = 1,
		/// <summary>
		/// The SOAP endpoint.
		/// </summary>
		// Token: 0x04000D2E RID: 3374
		Soap = 2,
		/// <summary>
		/// The WS-Security endpoint.
		/// </summary>
		// Token: 0x04000D2F RID: 3375
		WsSecurity = 4,
		/// <summary>
		/// The WS-Security/SymmetricKey endpoint.
		/// </summary>
		// Token: 0x04000D30 RID: 3376
		WSSecuritySymmetricKey = 8,
		/// <summary>
		/// The WS-Security/X509Cert endpoint.
		/// </summary>
		// Token: 0x04000D31 RID: 3377
		WSSecurityX509Cert = 16,
		/// <summary>
		/// The OAuth endpoint
		/// </summary>
		// Token: 0x04000D32 RID: 3378
		OAuth = 32
	}
}
