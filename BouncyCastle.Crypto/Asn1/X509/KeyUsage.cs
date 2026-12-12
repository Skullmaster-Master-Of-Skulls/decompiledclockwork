using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000166 RID: 358
	public class KeyUsage : DerBitString
	{
		// Token: 0x060008F3 RID: 2291 RVA: 0x0002460C File Offset: 0x0002360C
		public new static KeyUsage GetInstance(object obj)
		{
			if (obj is KeyUsage)
			{
				return (KeyUsage)obj;
			}
			if (obj is X509Extension)
			{
				return KeyUsage.GetInstance(X509Extension.ConvertValueToObject((X509Extension)obj));
			}
			return new KeyUsage(DerBitString.GetInstance(obj));
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0002464C File Offset: 0x0002364C
		public KeyUsage(int usage)
			: base(usage)
		{
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00024660 File Offset: 0x00023660
		private KeyUsage(DerBitString usage)
			: base(usage.GetBytes(), usage.PadBits)
		{
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00024680 File Offset: 0x00023680
		public override string ToString()
		{
			byte[] bytes = this.GetBytes();
			if (bytes.Length == 1)
			{
				return "KeyUsage: 0x" + ((int)(bytes[0] & byte.MaxValue)).ToString("X");
			}
			return "KeyUsage: 0x" + (((int)(bytes[1] & byte.MaxValue) << 8) | (int)(bytes[0] & byte.MaxValue)).ToString("X");
		}

		// Token: 0x04000605 RID: 1541
		public const int DigitalSignature = 128;

		// Token: 0x04000606 RID: 1542
		public const int NonRepudiation = 64;

		// Token: 0x04000607 RID: 1543
		public const int KeyEncipherment = 32;

		// Token: 0x04000608 RID: 1544
		public const int DataEncipherment = 16;

		// Token: 0x04000609 RID: 1545
		public const int KeyAgreement = 8;

		// Token: 0x0400060A RID: 1546
		public const int KeyCertSign = 4;

		// Token: 0x0400060B RID: 1547
		public const int CrlSign = 2;

		// Token: 0x0400060C RID: 1548
		public const int EncipherOnly = 1;

		// Token: 0x0400060D RID: 1549
		public const int DecipherOnly = 32768;
	}
}
