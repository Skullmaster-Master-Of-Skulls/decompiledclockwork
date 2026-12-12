using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.X509
{
	// Token: 0x0200066E RID: 1646
	public class X509KeyUsage : Asn1Encodable
	{
		// Token: 0x06003430 RID: 13360 RVA: 0x0011C500 File Offset: 0x0011B500
		public X509KeyUsage(int usage)
		{
			this.usage = usage;
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x0011C51C File Offset: 0x0011B51C
		public override Asn1Object ToAsn1Object()
		{
			return new KeyUsage(this.usage);
		}

		// Token: 0x04001A0A RID: 6666
		public const int DigitalSignature = 128;

		// Token: 0x04001A0B RID: 6667
		public const int NonRepudiation = 64;

		// Token: 0x04001A0C RID: 6668
		public const int KeyEncipherment = 32;

		// Token: 0x04001A0D RID: 6669
		public const int DataEncipherment = 16;

		// Token: 0x04001A0E RID: 6670
		public const int KeyAgreement = 8;

		// Token: 0x04001A0F RID: 6671
		public const int KeyCertSign = 4;

		// Token: 0x04001A10 RID: 6672
		public const int CrlSign = 2;

		// Token: 0x04001A11 RID: 6673
		public const int EncipherOnly = 1;

		// Token: 0x04001A12 RID: 6674
		public const int DecipherOnly = 32768;

		// Token: 0x04001A13 RID: 6675
		private readonly int usage;
	}
}
