using System;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Specifies how much of the X.509 certificate chain should be included in the X.509 data.</summary>
	// Token: 0x02000463 RID: 1123
	public enum X509IncludeOption
	{
		/// <summary>No X.509 chain information is included.</summary>
		// Token: 0x0400259A RID: 9626
		None,
		/// <summary>The entire X.509 chain is included except for the root certificate.</summary>
		// Token: 0x0400259B RID: 9627
		ExcludeRoot,
		/// <summary>Only the end certificate is included in the X.509 chain information.</summary>
		// Token: 0x0400259C RID: 9628
		EndCertOnly,
		/// <summary>The entire X.509 chain is included.</summary>
		// Token: 0x0400259D RID: 9629
		WholeChain
	}
}
