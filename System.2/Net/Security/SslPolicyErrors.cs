using System;

namespace System.Net.Security
{
	/// <summary>Enumerates Secure Socket Layer (SSL) policy errors.</summary>
	// Token: 0x02000358 RID: 856
	[Flags]
	[global::__DynamicallyInvokable]
	public enum SslPolicyErrors
	{
		/// <summary>No SSL policy errors.</summary>
		// Token: 0x04001CEB RID: 7403
		[global::__DynamicallyInvokable]
		None = 0,
		/// <summary>Certificate not available.</summary>
		// Token: 0x04001CEC RID: 7404
		[global::__DynamicallyInvokable]
		RemoteCertificateNotAvailable = 1,
		/// <summary>Certificate name mismatch.</summary>
		// Token: 0x04001CED RID: 7405
		[global::__DynamicallyInvokable]
		RemoteCertificateNameMismatch = 2,
		/// <summary>
		///   <see cref="P:System.Security.Cryptography.X509Certificates.X509Chain.ChainStatus" /> has returned a non empty array.</summary>
		// Token: 0x04001CEE RID: 7406
		[global::__DynamicallyInvokable]
		RemoteCertificateChainErrors = 4
	}
}
