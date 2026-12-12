using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Crypto.Tls
{
	/// <remarks>
	/// A certificate verifyer, that will always return true.
	/// <pre>
	/// DO NOT USE THIS FILE UNLESS YOU KNOW EXACTLY WHAT YOU ARE DOING.
	/// </pre>
	/// </remarks>
	// Token: 0x02000189 RID: 393
	public class AlwaysValidVerifyer : ICertificateVerifyer
	{
		/// <summary>Return true.</summary>
		// Token: 0x06000F4D RID: 3917 RVA: 0x000584A9 File Offset: 0x000574A9
		public bool IsValid(X509CertificateStructure[] certs)
		{
			return true;
		}
	}
}
