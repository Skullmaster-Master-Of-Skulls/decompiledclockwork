using System;

namespace System.IO.Compression
{
	// Token: 0x02000435 RID: 1077
	internal class OutputBuffer
	{
		// Token: 0x0600284F RID: 10319 RVA: 0x000B96A2 File Offset: 0x000B78A2
		internal void UpdateBuffer(byte[] output)
		{
			this.byteBuffer = output;
			this.pos = 0;
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x000B96B2 File Offset: 0x000B78B2
		internal int BytesWritten
		{
			get
			{
				return this.pos;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x000B96BA File Offset: 0x000B78BA
		internal int FreeBytes
		{
			get
			{
				return this.byteBuffer.Length - this.pos;
			}
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000B96CC File Offset: 0x000B78CC
		internal void WriteUInt16(ushort value)
		{
			byte[] array = this.byteBuffer;
			int num = this.pos;
			this.pos = num + 1;
			array[num] = (byte)value;
			byte[] array2 = this.byteBuffer;
			num = this.pos;
			this.pos = num + 1;
			array2[num] = (byte)(value >> 8);
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x000B9710 File Offset: 0x000B7910
		internal void WriteBits(int n, uint bits)
		{
			this.bitBuf |= bits << this.bitCount;
			this.bitCount += n;
			if (this.bitCount >= 16)
			{
				byte[] array = this.byteBuffer;
				int num = this.pos;
				this.pos = num + 1;
				array[num] = (byte)this.bitBuf;
				byte[] array2 = this.byteBuffer;
				num = this.pos;
				this.pos = num + 1;
				array2[num] = (byte)(this.bitBuf >> 8);
				this.bitCount -= 16;
				this.bitBuf >>= 16;
			}
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x000B97AC File Offset: 0x000B79AC
		internal void FlushBits()
		{
			while (this.bitCount >= 8)
			{
				byte[] array = this.byteBuffer;
				int num = this.pos;
				this.pos = num + 1;
				array[num] = (byte)this.bitBuf;
				this.bitCount -= 8;
				this.bitBuf >>= 8;
			}
			if (this.bitCount > 0)
			{
				byte[] array2 = this.byteBuffer;
				int num = this.pos;
				this.pos = num + 1;
				array2[num] = (byte)this.bitBuf;
				this.bitBuf = 0U;
				this.bitCount = 0;
			}
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x000B9835 File Offset: 0x000B7A35
		internal void WriteBytes(byte[] byteArray, int offset, int count)
		{
			if (this.bitCount == 0)
			{
				Array.Copy(byteArray, offset, this.byteBuffer, this.pos, count);
				this.pos += count;
				return;
			}
			this.WriteBytesUnaligned(byteArray, offset, count);
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x000B986C File Offset: 0x000B7A6C
		private void WriteBytesUnaligned(byte[] byteArray, int offset, int count)
		{
			for (int i = 0; i < count; i++)
			{
				byte b = byteArray[offset + i];
				this.WriteByteUnaligned(b);
			}
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000B9892 File Offset: 0x000B7A92
		private void WriteByteUnaligned(byte b)
		{
			this.WriteBits(8, (uint)b);
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x000B989C File Offset: 0x000B7A9C
		internal int BitsInBuffer
		{
			get
			{
				return this.bitCount / 8 + 1;
			}
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x000B98A8 File Offset: 0x000B7AA8
		internal OutputBuffer.BufferState DumpState()
		{
			OutputBuffer.BufferState bufferState;
			bufferState.pos = this.pos;
			bufferState.bitBuf = this.bitBuf;
			bufferState.bitCount = this.bitCount;
			return bufferState;
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x000B98DD File Offset: 0x000B7ADD
		internal void RestoreState(OutputBuffer.BufferState state)
		{
			this.pos = state.pos;
			this.bitBuf = state.bitBuf;
			this.bitCount = state.bitCount;
		}

		// Token: 0x04002218 RID: 8728
		private byte[] byteBuffer;

		// Token: 0x04002219 RID: 8729
		private int pos;

		// Token: 0x0400221A RID: 8730
		private uint bitBuf;

		// Token: 0x0400221B RID: 8731
		private int bitCount;

		// Token: 0x0200082A RID: 2090
		internal struct BufferState
		{
			// Token: 0x040035C6 RID: 13766
			internal int pos;

			// Token: 0x040035C7 RID: 13767
			internal uint bitBuf;

			// Token: 0x040035C8 RID: 13768
			internal int bitCount;
		}
	}
}
