using System;

namespace System.IO.Compression
{
	// Token: 0x02000433 RID: 1075
	internal class InputBuffer
	{
		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x0600283A RID: 10298 RVA: 0x000B930C File Offset: 0x000B750C
		public int AvailableBits
		{
			get
			{
				return this.bitsInBuffer;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x0600283B RID: 10299 RVA: 0x000B9314 File Offset: 0x000B7514
		public int AvailableBytes
		{
			get
			{
				return this.end - this.start + this.bitsInBuffer / 8;
			}
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x000B932C File Offset: 0x000B752C
		public bool EnsureBitsAvailable(int count)
		{
			if (this.bitsInBuffer < count)
			{
				if (this.NeedsInput())
				{
					return false;
				}
				uint num = this.bitBuffer;
				byte[] array = this.buffer;
				int num2 = this.start;
				this.start = num2 + 1;
				this.bitBuffer = num | (array[num2] << (this.bitsInBuffer & 31));
				this.bitsInBuffer += 8;
				if (this.bitsInBuffer < count)
				{
					if (this.NeedsInput())
					{
						return false;
					}
					uint num3 = this.bitBuffer;
					byte[] array2 = this.buffer;
					num2 = this.start;
					this.start = num2 + 1;
					this.bitBuffer = num3 | (array2[num2] << (this.bitsInBuffer & 31));
					this.bitsInBuffer += 8;
				}
			}
			return true;
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x000B93E0 File Offset: 0x000B75E0
		public uint TryLoad16Bits()
		{
			if (this.bitsInBuffer < 8)
			{
				if (this.start < this.end)
				{
					uint num = this.bitBuffer;
					byte[] array = this.buffer;
					int num2 = this.start;
					this.start = num2 + 1;
					this.bitBuffer = num | (array[num2] << (this.bitsInBuffer & 31));
					this.bitsInBuffer += 8;
				}
				if (this.start < this.end)
				{
					uint num3 = this.bitBuffer;
					byte[] array2 = this.buffer;
					int num2 = this.start;
					this.start = num2 + 1;
					this.bitBuffer = num3 | (array2[num2] << (this.bitsInBuffer & 31));
					this.bitsInBuffer += 8;
				}
			}
			else if (this.bitsInBuffer < 16 && this.start < this.end)
			{
				uint num4 = this.bitBuffer;
				byte[] array3 = this.buffer;
				int num2 = this.start;
				this.start = num2 + 1;
				this.bitBuffer = num4 | (array3[num2] << (this.bitsInBuffer & 31));
				this.bitsInBuffer += 8;
			}
			return this.bitBuffer;
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000B94EF File Offset: 0x000B76EF
		private uint GetBitMask(int count)
		{
			return (1U << count) - 1U;
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x000B94FC File Offset: 0x000B76FC
		public int GetBits(int count)
		{
			if (!this.EnsureBitsAvailable(count))
			{
				return -1;
			}
			int num = (int)(this.bitBuffer & this.GetBitMask(count));
			this.bitBuffer >>= count;
			this.bitsInBuffer -= count;
			return num;
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x000B9544 File Offset: 0x000B7744
		public int CopyTo(byte[] output, int offset, int length)
		{
			int num = 0;
			while (this.bitsInBuffer > 0 && length > 0)
			{
				output[offset++] = (byte)this.bitBuffer;
				this.bitBuffer >>= 8;
				this.bitsInBuffer -= 8;
				length--;
				num++;
			}
			if (length == 0)
			{
				return num;
			}
			int num2 = this.end - this.start;
			if (length > num2)
			{
				length = num2;
			}
			Array.Copy(this.buffer, this.start, output, offset, length);
			this.start += length;
			return num + length;
		}

		// Token: 0x06002841 RID: 10305 RVA: 0x000B95D5 File Offset: 0x000B77D5
		public bool NeedsInput()
		{
			return this.start == this.end;
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x000B95E5 File Offset: 0x000B77E5
		public void SetInput(byte[] buffer, int offset, int length)
		{
			this.buffer = buffer;
			this.start = offset;
			this.end = offset + length;
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x000B95FE File Offset: 0x000B77FE
		public void SkipBits(int n)
		{
			this.bitBuffer >>= n;
			this.bitsInBuffer -= n;
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x000B961F File Offset: 0x000B781F
		public void SkipToByteBoundary()
		{
			this.bitBuffer >>= this.bitsInBuffer % 8;
			this.bitsInBuffer -= this.bitsInBuffer % 8;
		}

		// Token: 0x0400220F RID: 8719
		private byte[] buffer;

		// Token: 0x04002210 RID: 8720
		private int start;

		// Token: 0x04002211 RID: 8721
		private int end;

		// Token: 0x04002212 RID: 8722
		private uint bitBuffer;

		// Token: 0x04002213 RID: 8723
		private int bitsInBuffer;
	}
}
