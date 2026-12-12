using System;

namespace Org.BouncyCastle.Asn1.X509
{
	/// CertPolicyId, used in the CertificatePolicies and PolicyMappings
	/// X509V3 Extensions.
	///
	/// <pre>
	///     CertPolicyId ::= OBJECT IDENTIFIER
	/// </pre>
	// Token: 0x02000561 RID: 1377
	public class CertPolicyID : DerObjectIdentifier
	{
		// Token: 0x06002F5A RID: 12122 RVA: 0x00125FF7 File Offset: 0x00124FF7
		public CertPolicyID(string id)
			: base(id)
		{
		}
	}
}
