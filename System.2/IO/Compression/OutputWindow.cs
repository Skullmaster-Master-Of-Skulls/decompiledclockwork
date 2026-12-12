using System;

namespace System.IO.Compression
{
	// Token: 0x02000436 RID: 1078
	internal class OutputWindow
	{
		// Token: 0x0600285C RID: 10332 RVA: 0x000B990C File Offset: 0x000B7B0C
		public void Write(byte b)
		{
			byte[] array = this.window;
			int num = this.end;
			this.end = num + 1;
			array[num] = b;
			this.end &= 32767;
			this.bytesUsed++;
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x000B9954 File Offset: 0x000B7B54
		public void WriteLengthDistance(int length, int distance)
		{
			this.bytesUsed += length;
			int num = (this.end - distance) & 32767;
			int num2 = 32768 - length;
			if (num > num2 || this.end >= num2)
			{
				while (length-- > 0)
				{
					byte[] array = this.window;
					int num3 = this.end;
					this.end = num3 + 1;
					array[num3] = this.window[num++];
					this.end &= 32767;
					num &= 32767;
				}
				return;
			}
			if (length <= distance)
			{
				Array.Copy(this.window, num, this.window, this.end, length);
				this.end += length;
				return;
			}
			while (length-- > 0)
			{
				byte[] array2 = this.window;
				int num3 = this.end;
				this.end = num3 + 1;
				array2[num3] = this.window[num++];
			}
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x000B9A3C File Offset: 0x000B7C3C
		public int CopyFrom(InputBuffer input, int length)
		{
			length = Math.Min(Math.Min(length, 32768 - this.bytesUsed), input.AvailableBytes);
			int num = 32768 - this.end;
			int num2;
			if (length > num)
			{
				num2 = input.CopyTo(this.window, this.end, num);
				if (num2 == num)
				{
					num2 += input.CopyTo(this.window, 0, length - num);
				}
			}
			else
			{
				num2 = input.CopyTo(this.window, this.end, length);
			}
			this.end = (this.end + num2) & 32767;
			this.bytesUsed += num2;
			return num2;
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x000B9ADD File Offset: 0x000B7CDD
		public int FreeBytes
		{
			get
			{
				return 32768 - this.bytesUsed;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x000B9AEB File Offset: 0x000B7CEB
		public int AvailableBytes
		{
			get
			{
				return this.bytesUsed;
			}
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x000B9AF4 File Offset: 0x000B7CF4
		public int CopyTo(byte[] output, int offset, int length)
		{
			int num;
			if (length > this.bytesUsed)
			{
				num = this.end;
				length = this.bytesUsed;
			}
			else
			{
				num = (this.end - this.bytesUsed + length) & 32767;
			}
			int num2 = length;
			int num3 = length - num;
			if (num3 > 0)
			{
				Array.Copy(this.window, 32768 - num3, output, offset, num3);
				offset += num3;
				length = num;
			}
			Array.Copy(this.window, num - length, output, offset, length);
			this.bytesUsed -= num2;
			return num2;
		}

		// Token: 0x0400221C RID: 8732
		private const int WindowSize = 32768;

		// Token: 0x0400221D RID: 8733
		private const int WindowMask = 32767;

		// Token: 0x0400221E RID: 8734
		private byte[] window = new byte[32768];

		// Token: 0x0400221F RID: 8735
		private int end;

		// Token: 0x04002220 RID: 8736
		private int bytesUsed;
	}
}
