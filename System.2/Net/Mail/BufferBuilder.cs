using System;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000259 RID: 601
	internal class BufferBuilder
	{
		// Token: 0x060016DE RID: 5854 RVA: 0x00075D39 File Offset: 0x00073F39
		internal BufferBuilder()
			: this(256)
		{
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x00075D46 File Offset: 0x00073F46
		internal BufferBuilder(int initialSize)
		{
			this.buffer = new byte[initialSize];
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x00075D5C File Offset: 0x00073F5C
		private void EnsureBuffer(int count)
		{
			if (count > this.buffer.Length - this.offset)
			{
				byte[] array = new byte[(this.buffer.Length * 2 > this.buffer.Length + count) ? (this.buffer.Length * 2) : (this.buffer.Length + count)];
				Buffer.BlockCopy(this.buffer, 0, array, 0, this.offset);
				this.buffer = array;
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x00075DC8 File Offset: 0x00073FC8
		internal void Append(byte value)
		{
			this.EnsureBuffer(1);
			byte[] array = this.buffer;
			int num = this.offset;
			this.offset = num + 1;
			array[num] = value;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00075DF5 File Offset: 0x00073FF5
		internal void Append(byte[] value)
		{
			this.Append(value, 0, value.Length);
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00075E02 File Offset: 0x00074002
		internal void Append(byte[] value, int offset, int count)
		{
			this.EnsureBuffer(count);
			Buffer.BlockCopy(value, offset, this.buffer, this.offset, count);
			this.offset += count;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00075E2D File Offset: 0x0007402D
		internal void Append(string value)
		{
			this.Append(value, false);
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x00075E37 File Offset: 0x00074037
		internal void Append(string value, bool allowUnicode)
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			this.Append(value, 0, value.Length, allowUnicode);
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00075E54 File Offset: 0x00074054
		internal void Append(string value, int offset, int count, bool allowUnicode)
		{
			if (allowUnicode)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(value.ToCharArray(), offset, count);
				this.Append(bytes);
				return;
			}
			this.Append(value, offset, count);
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00075E8C File Offset: 0x0007408C
		internal void Append(string value, int offset, int count)
		{
			this.EnsureBuffer(count);
			for (int i = 0; i < count; i++)
			{
				char c = value[offset + i];
				if (c > 'ÿ')
				{
					throw new FormatException(SR.GetString("MailHeaderFieldInvalidCharacter", new object[] { c }));
				}
				this.buffer[this.offset + i] = (byte)c;
			}
			this.offset += count;
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x00075EFC File Offset: 0x000740FC
		internal int Length
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00075F04 File Offset: 0x00074104
		internal byte[] GetBuffer()
		{
			return this.buffer;
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00075F0C File Offset: 0x0007410C
		internal void Reset()
		{
			this.offset = 0;
		}

		// Token: 0x0400175A RID: 5978
		private byte[] buffer;

		// Token: 0x0400175B RID: 5979
		private int offset;
	}
}
