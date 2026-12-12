using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002CE RID: 718
	public class Sha3Digest : KeccakDigest
	{
		// Token: 0x06001259 RID: 4697 RVA: 0x00051BAC File Offset: 0x00050BAC
		private static int CheckBitLength(int bitLength)
		{
			if (bitLength <= 256)
			{
				if (bitLength != 224 && bitLength != 256)
				{
					goto IL_002E;
				}
			}
			else if (bitLength != 384 && bitLength != 512)
			{
				goto IL_002E;
			}
			return bitLength;
			IL_002E:
			throw new ArgumentException(bitLength + " not supported for SHA-3", "bitLength");
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00051C04 File Offset: 0x00050C04
		public Sha3Digest()
			: this(256)
		{
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00051C1C File Offset: 0x00050C1C
		public Sha3Digest(int bitLength)
			: base(Sha3Digest.CheckBitLength(bitLength))
		{
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00051C38 File Offset: 0x00050C38
		public Sha3Digest(Sha3Digest source)
			: base(source)
		{
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x00051C4C File Offset: 0x00050C4C
		public override string AlgorithmName
		{
			get
			{
				return "SHA3-" + this.fixedOutputLength;
			}
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00051C70 File Offset: 0x00050C70
		public override int DoFinal(byte[] output, int outOff)
		{
			this.Absorb(new byte[] { 2 }, 0, 2L);
			return base.DoFinal(output, outOff);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00051C9C File Offset: 0x00050C9C
		protected override int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits)
		{
			if (partialBits < 0 || partialBits > 7)
			{
				throw new ArgumentException("must be in the range [0,7]", "partialBits");
			}
			int num = ((int)partialByte & ((1 << partialBits) - 1)) | (2 << partialBits);
			int num2 = partialBits + 2;
			if (num2 >= 8)
			{
				this.oneByte[0] = (byte)num;
				this.Absorb(this.oneByte, 0, 8L);
				num2 -= 8;
				num >>= 8;
			}
			return base.DoFinal(output, outOff, (byte)num, num2);
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00051D0C File Offset: 0x00050D0C
		public override IMemoable Copy()
		{
			return new Sha3Digest(this);
		}
	}
}
