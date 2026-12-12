using System;
using System.Globalization;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000D6 RID: 214
	internal class BufferBuilder
	{
		// Token: 0x060006D9 RID: 1753 RVA: 0x0001E2F7 File Offset: 0x0001D2F7
		public BufferBuilder()
			: this(256)
		{
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001E304 File Offset: 0x0001D304
		public BufferBuilder(int initialSize)
		{
			this._buffer = new byte[initialSize];
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001E318 File Offset: 0x0001D318
		private void EnsureBuffer(int count)
		{
			if (count > this._buffer.Length - this._offset)
			{
				byte[] array = new byte[this._buffer.Length * 2];
				Buffer.BlockCopy(this._buffer, 0, array, 0, this._offset);
				this._buffer = array;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001E364 File Offset: 0x0001D364
		public void Append(byte value)
		{
			this.EnsureBuffer(1);
			this._buffer[this._offset++] = value;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001E394 File Offset: 0x0001D394
		public void Append(char value)
		{
			this.EnsureBuffer(1);
			if (value > 'ÿ')
			{
				throw new FormatException(SR.GetString("WSE2163"));
			}
			this._buffer[this._offset++] = (byte)value;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0001E3DA File Offset: 0x0001D3DA
		public void Append(int value)
		{
			this.Append(value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001E3EE File Offset: 0x0001D3EE
		public void Append(byte[] value)
		{
			this.Append(value, 0, value.Length);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001E3FB File Offset: 0x0001D3FB
		public void Append(byte[] value, int offset, int count)
		{
			this.EnsureBuffer(count);
			Buffer.BlockCopy(value, offset, this._buffer, this._offset, count);
			this._offset += count;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001E426 File Offset: 0x0001D426
		public void Append(char[] value)
		{
			this.Append(value, 0, value.Length);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0001E434 File Offset: 0x0001D434
		public void Append(char[] value, int offset, int count)
		{
			this.EnsureBuffer(count);
			for (int i = 0; i < count; i++)
			{
				char c = value[offset + i];
				if (c > 'ÿ')
				{
					throw new FormatException(SR.GetString("WSE2163"));
				}
				this._buffer[this._offset + i] = (byte)c;
			}
			this._offset += count;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0001E491 File Offset: 0x0001D491
		public void Append(string value)
		{
			this.Append(value, 0, value.Length);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0001E4A4 File Offset: 0x0001D4A4
		public void Append(string value, int offset, int count)
		{
			this.EnsureBuffer(count);
			for (int i = 0; i < count; i++)
			{
				char c = value[offset + i];
				if (c > 'ÿ')
				{
					throw new FormatException(SR.GetString("WSE2163"));
				}
				this._buffer[this._offset + i] = (byte)c;
			}
			this._offset += count;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0001E505 File Offset: 0x0001D505
		public int Length
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001E50D File Offset: 0x0001D50D
		public byte[] GetBuffer()
		{
			return this._buffer;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001E515 File Offset: 0x0001D515
		public void Reset()
		{
			this._offset = 0;
		}

		// Token: 0x0400056B RID: 1387
		private byte[] _buffer;

		// Token: 0x0400056C RID: 1388
		private int _offset;
	}
}
