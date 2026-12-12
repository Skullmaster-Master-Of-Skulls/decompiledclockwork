using System;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x02000629 RID: 1577
	public class BufferedDecoder
	{
		// Token: 0x060031C4 RID: 12740 RVA: 0x0010C640 File Offset: 0x0010B640
		public BufferedDecoder(ITranslator translator, int bufferSize)
		{
			this.translator = translator;
			if (bufferSize % translator.GetEncodedBlockSize() != 0)
			{
				throw new ArgumentException("buffer size not multiple of input block size");
			}
			this.buffer = new byte[bufferSize];
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x0010C67C File Offset: 0x0010B67C
		public int ProcessByte(byte input, byte[] output, int outOff)
		{
			int num = 0;
			this.buffer[this.bufOff++] = input;
			if (this.bufOff == this.buffer.Length)
			{
				num = this.translator.Decode(this.buffer, 0, this.buffer.Length, output, outOff);
				this.bufOff = 0;
			}
			return num;
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x0010C6DC File Offset: 0x0010B6DC
		public int ProcessBytes(byte[] input, int inOff, int len, byte[] outBytes, int outOff)
		{
			if (len < 0)
			{
				throw new ArgumentException("Can't have a negative input length!");
			}
			int num = 0;
			int num2 = this.buffer.Length - this.bufOff;
			if (len > num2)
			{
				Array.Copy(input, inOff, this.buffer, this.bufOff, num2);
				num += this.translator.Decode(this.buffer, 0, this.buffer.Length, outBytes, outOff);
				this.bufOff = 0;
				len -= num2;
				inOff += num2;
				outOff += num;
				int num3 = len - len % this.buffer.Length;
				num += this.translator.Decode(input, inOff, num3, outBytes, outOff);
				len -= num3;
				inOff += num3;
			}
			if (len != 0)
			{
				Array.Copy(input, inOff, this.buffer, this.bufOff, len);
				this.bufOff += len;
			}
			return num;
		}

		// Token: 0x0400183C RID: 6204
		internal byte[] buffer;

		// Token: 0x0400183D RID: 6205
		internal int bufOff;

		// Token: 0x0400183E RID: 6206
		internal ITranslator translator;
	}
}
