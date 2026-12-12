using System;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x0200007B RID: 123
	public class SubsequentMessage : DerInteger
	{
		// Token: 0x06000362 RID: 866 RVA: 0x0000D490 File Offset: 0x0000C490
		private SubsequentMessage(int value)
			: base(value)
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000D4A4 File Offset: 0x0000C4A4
		public static SubsequentMessage ValueOf(int value)
		{
			if (value == 0)
			{
				return SubsequentMessage.encrCert;
			}
			if (value == 1)
			{
				return SubsequentMessage.challengeResp;
			}
			throw new ArgumentException("unknown value: " + value, "value");
		}

		// Token: 0x040001DB RID: 475
		public static readonly SubsequentMessage encrCert = new SubsequentMessage(0);

		// Token: 0x040001DC RID: 476
		public static readonly SubsequentMessage challengeResp = new SubsequentMessage(1);
	}
}
