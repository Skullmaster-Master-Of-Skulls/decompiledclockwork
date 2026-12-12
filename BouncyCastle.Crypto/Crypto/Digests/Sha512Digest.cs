using System;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002CF RID: 719
	public class Sha512Digest : LongDigest
	{
		// Token: 0x06001261 RID: 4705 RVA: 0x00051D20 File Offset: 0x00050D20
		public Sha512Digest()
		{
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x00051D34 File Offset: 0x00050D34
		public Sha512Digest(Sha512Digest t)
			: base(t)
		{
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x00051D48 File Offset: 0x00050D48
		public override string AlgorithmName
		{
			get
			{
				return "SHA-512";
			}
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x00051D5C File Offset: 0x00050D5C
		public override int GetDigestSize()
		{
			return 64;
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x00051D6C File Offset: 0x00050D6C
		public override int DoFinal(byte[] output, int outOff)
		{
			base.Finish();
			Pack.UInt64_To_BE(this.H1, output, outOff);
			Pack.UInt64_To_BE(this.H2, output, outOff + 8);
			Pack.UInt64_To_BE(this.H3, output, outOff + 16);
			Pack.UInt64_To_BE(this.H4, output, outOff + 24);
			Pack.UInt64_To_BE(this.H5, output, outOff + 32);
			Pack.UInt64_To_BE(this.H6, output, outOff + 40);
			Pack.UInt64_To_BE(this.H7, output, outOff + 48);
			Pack.UInt64_To_BE(this.H8, output, outOff + 56);
			this.Reset();
			return 64;
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x00051E04 File Offset: 0x00050E04
		public override void Reset()
		{
			base.Reset();
			this.H1 = 7640891576956012808UL;
			this.H2 = 13503953896175478587UL;
			this.H3 = 4354685564936845355UL;
			this.H4 = 11912009170470909681UL;
			this.H5 = 5840696475078001361UL;
			this.H6 = 11170449401992604703UL;
			this.H7 = 2270897969802886507UL;
			this.H8 = 6620516959819538809UL;
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x00051E90 File Offset: 0x00050E90
		public override IMemoable Copy()
		{
			return new Sha512Digest(this);
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x00051EA4 File Offset: 0x00050EA4
		public override void Reset(IMemoable other)
		{
			Sha512Digest sha512Digest = (Sha512Digest)other;
			base.CopyIn(sha512Digest);
		}

		// Token: 0x04000B69 RID: 2921
		private const int DigestLength = 64;
	}
}
