using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000165 RID: 357
	public sealed class KeyPurposeID : DerObjectIdentifier
	{
		// Token: 0x060008F1 RID: 2289 RVA: 0x00024534 File Offset: 0x00023534
		private KeyPurposeID(string id)
			: base(id)
		{
		}

		// Token: 0x040005F9 RID: 1529
		private const string IdKP = "1.3.6.1.5.5.7.3";

		// Token: 0x040005FA RID: 1530
		public static readonly KeyPurposeID AnyExtendedKeyUsage = new KeyPurposeID(X509Extensions.ExtendedKeyUsage.Id + ".0");

		// Token: 0x040005FB RID: 1531
		public static readonly KeyPurposeID IdKPServerAuth = new KeyPurposeID("1.3.6.1.5.5.7.3.1");

		// Token: 0x040005FC RID: 1532
		public static readonly KeyPurposeID IdKPClientAuth = new KeyPurposeID("1.3.6.1.5.5.7.3.2");

		// Token: 0x040005FD RID: 1533
		public static readonly KeyPurposeID IdKPCodeSigning = new KeyPurposeID("1.3.6.1.5.5.7.3.3");

		// Token: 0x040005FE RID: 1534
		public static readonly KeyPurposeID IdKPEmailProtection = new KeyPurposeID("1.3.6.1.5.5.7.3.4");

		// Token: 0x040005FF RID: 1535
		public static readonly KeyPurposeID IdKPIpsecEndSystem = new KeyPurposeID("1.3.6.1.5.5.7.3.5");

		// Token: 0x04000600 RID: 1536
		public static readonly KeyPurposeID IdKPIpsecTunnel = new KeyPurposeID("1.3.6.1.5.5.7.3.6");

		// Token: 0x04000601 RID: 1537
		public static readonly KeyPurposeID IdKPIpsecUser = new KeyPurposeID("1.3.6.1.5.5.7.3.7");

		// Token: 0x04000602 RID: 1538
		public static readonly KeyPurposeID IdKPTimeStamping = new KeyPurposeID("1.3.6.1.5.5.7.3.8");

		// Token: 0x04000603 RID: 1539
		public static readonly KeyPurposeID IdKPOcspSigning = new KeyPurposeID("1.3.6.1.5.5.7.3.9");

		// Token: 0x04000604 RID: 1540
		public static readonly KeyPurposeID IdKPSmartCardLogon = new KeyPurposeID("1.3.6.1.4.1.311.20.2.2");
	}
}
