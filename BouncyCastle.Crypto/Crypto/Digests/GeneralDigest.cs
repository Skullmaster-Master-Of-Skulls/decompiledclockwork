using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002BD RID: 701
	public abstract class GeneralDigest : IDigest, IMemoable
	{
		// Token: 0x0600111D RID: 4381 RVA: 0x00045360 File Offset: 0x00044360
		internal GeneralDigest()
		{
			this.xBuf = new byte[4];
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00045380 File Offset: 0x00044380
		internal GeneralDigest(GeneralDigest t)
		{
			this.xBuf = new byte[t.xBuf.Length];
			this.CopyIn(t);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x000453B0 File Offset: 0x000443B0
		protected void CopyIn(GeneralDigest t)
		{
			Array.Copy(t.xBuf, 0, this.xBuf, 0, t.xBuf.Length);
			this.xBufOff = t.xBufOff;
			this.byteCount = t.byteCount;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x000453F0 File Offset: 0x000443F0
		public void Update(byte input)
		{
			this.xBuf[this.xBufOff++] = input;
			if (this.xBufOff == this.xBuf.Length)
			{
				this.ProcessWord(this.xBuf, 0);
				this.xBufOff = 0;
			}
			this.byteCount += 1L;
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0004544C File Offset: 0x0004444C
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			length = Math.Max(0, length);
			int i = 0;
			if (this.xBufOff != 0)
			{
				while (i < length)
				{
					this.xBuf[this.xBufOff++] = input[inOff + i++];
					if (this.xBufOff == 4)
					{
						this.ProcessWord(this.xBuf, 0);
						this.xBufOff = 0;
						break;
					}
				}
			}
			int num = ((length - i) & -4) + i;
			while (i < num)
			{
				this.ProcessWord(input, inOff + i);
				i += 4;
			}
			while (i < length)
			{
				this.xBuf[this.xBufOff++] = input[inOff + i++];
			}
			this.byteCount += (long)length;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00045508 File Offset: 0x00044508
		public void Finish()
		{
			long num = this.byteCount << 3;
			this.Update(128);
			while (this.xBufOff != 0)
			{
				this.Update(0);
			}
			this.ProcessLength(num);
			this.ProcessBlock();
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00045548 File Offset: 0x00044548
		public virtual void Reset()
		{
			this.byteCount = 0L;
			this.xBufOff = 0;
			Array.Clear(this.xBuf, 0, this.xBuf.Length);
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00045578 File Offset: 0x00044578
		public int GetByteLength()
		{
			return 64;
		}

		// Token: 0x06001125 RID: 4389
		internal abstract void ProcessWord(byte[] input, int inOff);

		// Token: 0x06001126 RID: 4390
		internal abstract void ProcessLength(long bitLength);

		// Token: 0x06001127 RID: 4391
		internal abstract void ProcessBlock();

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001128 RID: 4392
		public abstract string AlgorithmName { get; }

		// Token: 0x06001129 RID: 4393
		public abstract int GetDigestSize();

		// Token: 0x0600112A RID: 4394
		public abstract int DoFinal(byte[] output, int outOff);

		// Token: 0x0600112B RID: 4395
		public abstract IMemoable Copy();

		// Token: 0x0600112C RID: 4396
		public abstract void Reset(IMemoable t);

		// Token: 0x04000AB2 RID: 2738
		private const int BYTE_LENGTH = 64;

		// Token: 0x04000AB3 RID: 2739
		private byte[] xBuf;

		// Token: 0x04000AB4 RID: 2740
		private int xBufOff;

		// Token: 0x04000AB5 RID: 2741
		private long byteCount;
	}
}
