using System;

namespace System.IO.Compression
{
	// Token: 0x0200041B RID: 1051
	internal class CopyEncoder
	{
		// Token: 0x06002754 RID: 10068 RVA: 0x000B55D0 File Offset: 0x000B37D0
		public void GetBlock(DeflateInput input, OutputBuffer output, bool isFinal)
		{
			int num = 0;
			if (input != null)
			{
				num = Math.Min(input.Count, output.FreeBytes - 5 - output.BitsInBuffer);
				if (num > 65531)
				{
					num = 65531;
				}
			}
			if (isFinal)
			{
				output.WriteBits(3, 1U);
			}
			else
			{
				output.WriteBits(3, 0U);
			}
			output.FlushBits();
			this.WriteLenNLen((ushort)num, output);
			if (input != null && num > 0)
			{
				output.WriteBytes(input.Buffer, input.StartIndex, num);
				input.ConsumeBytes(num);
			}
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x000B5650 File Offset: 0x000B3850
		private void WriteLenNLen(ushort len, OutputBuffer output)
		{
			output.WriteUInt16(len);
			ushort num = ~len;
			output.WriteUInt16(num);
		}

		// Token: 0x04002153 RID: 8531
		private const int PaddingSize = 5;

		// Token: 0x04002154 RID: 8532
		private const int MaxUncompressedBlockSize = 65536;
	}
}
