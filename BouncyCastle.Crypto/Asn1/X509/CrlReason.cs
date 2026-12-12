using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000157 RID: 343
	public class CrlReason : DerEnumerated
	{
		// Token: 0x06000871 RID: 2161 RVA: 0x00022194 File Offset: 0x00021194
		public CrlReason(int reason)
			: base(reason)
		{
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x000221A8 File Offset: 0x000211A8
		public CrlReason(DerEnumerated reason)
			: base(reason.Value.IntValue)
		{
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x000221C8 File Offset: 0x000211C8
		public override string ToString()
		{
			int intValue = base.Value.IntValue;
			string text = ((intValue < 0 || intValue > 10) ? "Invalid" : CrlReason.ReasonString[intValue]);
			return "CrlReason: " + text;
		}

		// Token: 0x040005B6 RID: 1462
		public const int Unspecified = 0;

		// Token: 0x040005B7 RID: 1463
		public const int KeyCompromise = 1;

		// Token: 0x040005B8 RID: 1464
		public const int CACompromise = 2;

		// Token: 0x040005B9 RID: 1465
		public const int AffiliationChanged = 3;

		// Token: 0x040005BA RID: 1466
		public const int Superseded = 4;

		// Token: 0x040005BB RID: 1467
		public const int CessationOfOperation = 5;

		// Token: 0x040005BC RID: 1468
		public const int CertificateHold = 6;

		// Token: 0x040005BD RID: 1469
		public const int RemoveFromCrl = 8;

		// Token: 0x040005BE RID: 1470
		public const int PrivilegeWithdrawn = 9;

		// Token: 0x040005BF RID: 1471
		public const int AACompromise = 10;

		// Token: 0x040005C0 RID: 1472
		private static readonly string[] ReasonString = new string[]
		{
			"Unspecified", "KeyCompromise", "CACompromise", "AffiliationChanged", "Superseded", "CessationOfOperation", "CertificateHold", "Unknown", "RemoveFromCrl", "PrivilegeWithdrawn",
			"AACompromise"
		};
	}
}
