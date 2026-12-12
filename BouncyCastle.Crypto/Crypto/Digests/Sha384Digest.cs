using System;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002CD RID: 717
	public class Sha384Digest : LongDigest
	{
		// Token: 0x06001251 RID: 4689 RVA: 0x00051A2C File Offset: 0x00050A2C
		public Sha384Digest()
		{
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00051A40 File Offset: 0x00050A40
		public Sha384Digest(Sha384Digest t)
			: base(t)
		{
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x00051A54 File Offset: 0x00050A54
		public override string AlgorithmName
		{
			get
			{
				return "SHA-384";
			}
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00051A68 File Offset: 0x00050A68
		public override int GetDigestSize()
		{
			return 48;
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x00051A78 File Offset: 0x00050A78
		public override int DoFinal(byte[] output, int outOff)
		{
			base.Finish();
			Pack.UInt64_To_BE(this.H1, output, outOff);
			Pack.UInt64_To_BE(this.H2, output, outOff + 8);
			Pack.UInt64_To_BE(this.H3, output, outOff + 16);
			Pack.UInt64_To_BE(this.H4, output, outOff + 24);
			Pack.UInt64_To_BE(this.H5, output, outOff + 32);
			Pack.UInt64_To_BE(this.H6, output, outOff + 40);
			this.Reset();
			return 48;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x00051AF0 File Offset: 0x00050AF0
		public override void Reset()
		{
			base.Reset();
			this.H1 = 14680500436340154072UL;
			this.H2 = 7105036623409894663UL;
			this.H3 = 10473403895298186519UL;
			this.H4 = 1526699215303891257UL;
			this.H5 = 7436329637833083697UL;
			this.H6 = 10282925794625328401UL;
			this.H7 = 15784041429090275239UL;
			this.H8 = 5167115440072839076UL;
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00051B7C File Offset: 0x00050B7C
		public override IMemoable Copy()
		{
			return new Sha384Digest(this);
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00051B90 File Offset: 0x00050B90
		public override void Reset(IMemoable other)
		{
			Sha384Digest sha384Digest = (Sha384Digest)other;
			base.CopyIn(sha384Digest);
		}

		// Token: 0x04000B68 RID: 2920
		private const int DigestLength = 48;
	}
}
