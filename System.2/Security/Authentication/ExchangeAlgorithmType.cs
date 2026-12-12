using System;

namespace System.Security.Authentication
{
	/// <summary>Specifies the algorithm used to create keys shared by the client and server.</summary>
	// Token: 0x0200043C RID: 1084
	[global::__DynamicallyInvokable]
	public enum ExchangeAlgorithmType
	{
		/// <summary>No key exchange algorithm is used.</summary>
		// Token: 0x0400222B RID: 8747
		[global::__DynamicallyInvokable]
		None,
		/// <summary>The RSA public-key signature algorithm.</summary>
		// Token: 0x0400222C RID: 8748
		[global::__DynamicallyInvokable]
		RsaSign = 9216,
		/// <summary>The RSA public-key exchange algorithm.</summary>
		// Token: 0x0400222D RID: 8749
		[global::__DynamicallyInvokable]
		RsaKeyX = 41984,
		/// <summary>The Diffie Hellman ephemeral key exchange algorithm.</summary>
		// Token: 0x0400222E RID: 8750
		[global::__DynamicallyInvokable]
		DiffieHellman = 43522
	}
}
