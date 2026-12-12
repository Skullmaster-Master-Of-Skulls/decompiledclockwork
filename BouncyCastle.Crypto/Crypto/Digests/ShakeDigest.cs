using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002D2 RID: 722
	public class ShakeDigest : KeccakDigest, IXof, IDigest
	{
		// Token: 0x06001275 RID: 4725 RVA: 0x00052390 File Offset: 0x00051390
		private static int CheckBitLength(int bitLength)
		{
			if (bitLength == 128 || bitLength == 256)
			{
				return bitLength;
			}
			throw new ArgumentException(bitLength + " not supported for SHAKE", "bitLength");
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000523CC File Offset: 0x000513CC
		public ShakeDigest()
			: this(128)
		{
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x000523E4 File Offset: 0x000513E4
		public ShakeDigest(int bitLength)
			: base(ShakeDigest.CheckBitLength(bitLength))
		{
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00052400 File Offset: 0x00051400
		public ShakeDigest(ShakeDigest source)
			: base(source)
		{
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x00052414 File Offset: 0x00051414
		public override string AlgorithmName
		{
			get
			{
				return "SHAKE" + this.fixedOutputLength;
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00052438 File Offset: 0x00051438
		public override int DoFinal(byte[] output, int outOff)
		{
			return this.DoFinal(output, outOff, this.GetDigestSize());
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00052454 File Offset: 0x00051454
		public virtual int DoFinal(byte[] output, int outOff, int outLen)
		{
			this.Absorb(new byte[] { 15 }, 0, 4L);
			this.Squeeze(output, outOff, (long)outLen * 8L);
			this.Reset();
			return outLen;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x0005248C File Offset: 0x0005148C
		protected override int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits)
		{
			return this.DoFinal(output, outOff, this.GetDigestSize(), partialByte, partialBits);
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x000524AC File Offset: 0x000514AC
		protected virtual int DoFinal(byte[] output, int outOff, int outLen, byte partialByte, int partialBits)
		{
			if (partialBits < 0 || partialBits > 7)
			{
				throw new ArgumentException("must be in the range [0,7]", "partialBits");
			}
			int num = ((int)partialByte & ((1 << partialBits) - 1)) | (15 << partialBits);
			int num2 = partialBits + 4;
			if (num2 >= 8)
			{
				this.oneByte[0] = (byte)num;
				this.Absorb(this.oneByte, 0, 8L);
				num2 -= 8;
				num >>= 8;
			}
			if (num2 > 0)
			{
				this.oneByte[0] = (byte)num;
				this.Absorb(this.oneByte, 0, (long)num2);
			}
			this.Squeeze(output, outOff, (long)outLen * 8L);
			this.Reset();
			return outLen;
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00052544 File Offset: 0x00051544
		public override IMemoable Copy()
		{
			return new ShakeDigest(this);
		}
	}
}
