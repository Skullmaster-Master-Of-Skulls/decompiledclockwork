using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200016F RID: 367
	public class ReasonFlags : DerBitString
	{
		// Token: 0x0600092A RID: 2346 RVA: 0x00025260 File Offset: 0x00024260
		public ReasonFlags(int reasons)
			: base(reasons)
		{
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00025274 File Offset: 0x00024274
		public ReasonFlags(DerBitString reasons)
			: base(reasons.GetBytes(), reasons.PadBits)
		{
		}

		// Token: 0x04000623 RID: 1571
		public const int Unused = 128;

		// Token: 0x04000624 RID: 1572
		public const int KeyCompromise = 64;

		// Token: 0x04000625 RID: 1573
		public const int CACompromise = 32;

		// Token: 0x04000626 RID: 1574
		public const int AffiliationChanged = 16;

		// Token: 0x04000627 RID: 1575
		public const int Superseded = 8;

		// Token: 0x04000628 RID: 1576
		public const int CessationOfOperation = 4;

		// Token: 0x04000629 RID: 1577
		public const int CertificateHold = 2;

		// Token: 0x0400062A RID: 1578
		public const int PrivilegeWithdrawn = 1;

		// Token: 0x0400062B RID: 1579
		public const int AACompromise = 32768;
	}
}
