using System;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x020000C0 RID: 192
	public class NetscapeCertType : DerBitString
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x00014794 File Offset: 0x00013794
		public NetscapeCertType(int usage)
			: base(usage)
		{
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000147A8 File Offset: 0x000137A8
		public NetscapeCertType(DerBitString usage)
			: base(usage.GetBytes(), usage.PadBits)
		{
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000147C8 File Offset: 0x000137C8
		public override string ToString()
		{
			byte[] bytes = this.GetBytes();
			return "NetscapeCertType: 0x" + ((int)(bytes[0] & byte.MaxValue)).ToString("X");
		}

		// Token: 0x0400031E RID: 798
		public const int SslClient = 128;

		// Token: 0x0400031F RID: 799
		public const int SslServer = 64;

		// Token: 0x04000320 RID: 800
		public const int Smime = 32;

		// Token: 0x04000321 RID: 801
		public const int ObjectSigning = 16;

		// Token: 0x04000322 RID: 802
		public const int Reserved = 8;

		// Token: 0x04000323 RID: 803
		public const int SslCA = 4;

		// Token: 0x04000324 RID: 804
		public const int SmimeCA = 2;

		// Token: 0x04000325 RID: 805
		public const int ObjectSigningCA = 1;
	}
}
