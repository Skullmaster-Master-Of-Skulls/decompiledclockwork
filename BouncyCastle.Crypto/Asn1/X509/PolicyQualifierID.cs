using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200016C RID: 364
	public sealed class PolicyQualifierID : DerObjectIdentifier
	{
		// Token: 0x0600091C RID: 2332 RVA: 0x00024F70 File Offset: 0x00023F70
		private PolicyQualifierID(string id)
			: base(id)
		{
		}

		// Token: 0x0400061C RID: 1564
		private const string IdQt = "1.3.6.1.5.5.7.2";

		// Token: 0x0400061D RID: 1565
		public static readonly PolicyQualifierID IdQtCps = new PolicyQualifierID("1.3.6.1.5.5.7.2.1");

		// Token: 0x0400061E RID: 1566
		public static readonly PolicyQualifierID IdQtUnotice = new PolicyQualifierID("1.3.6.1.5.5.7.2.2");
	}
}
