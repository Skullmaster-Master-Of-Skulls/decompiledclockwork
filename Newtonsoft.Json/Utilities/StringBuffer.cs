using System;

namespace Newtonsoft.Json.Utilities
{
	/// <summary>
	/// Builds a string. Unlike <see cref="T:System.Text.StringBuilder" /> this class lets you reuse its internal buffer.
	/// </summary>
	// Token: 0x0200005F RID: 95
	internal struct StringBuffer
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0001881C File Offset: 0x00016A1C
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00018824 File Offset: 0x00016A24
		public int Position
		{
			get
			{
				return this._position;
			}
			set
			{
				this._position = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001882D File Offset: 0x00016A2D
		public bool IsEmpty
		{
			get
			{
				return this._buffer == null;
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00018838 File Offset: 0x00016A38
		public StringBuffer(IArrayPool<char> bufferPool, int initalSize)
		{
			this = new StringBuffer(BufferUtils.RentBuffer(bufferPool, initalSize));
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00018847 File Offset: 0x00016A47
		private StringBuffer(char[] buffer)
		{
			this._buffer = buffer;
			this._position = 0;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00018858 File Offset: 0x00016A58
		public void Append(IArrayPool<char> bufferPool, char value)
		{
			if (this._position == this._buffer.Length)
			{
				this.EnsureSize(bufferPool, 1);
			}
			char[] buffer = this._buffer;
			int position = this._position;
			this._position = position + 1;
			buffer[position] = value;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00018898 File Offset: 0x00016A98
		public void Append(IArrayPool<char> bufferPool, char[] buffer, int startIndex, int count)
		{
			if (this._position + count >= this._buffer.Length)
			{
				this.EnsureSize(bufferPool, count);
			}
			Array.Copy(buffer, startIndex, this._buffer, this._position, count);
			this._position += count;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x000188E5 File Offset: 0x00016AE5
		public void Clear(IArrayPool<char> bufferPool)
		{
			if (this._buffer != null)
			{
				BufferUtils.ReturnBuffer(bufferPool, this._buffer);
				this._buffer = null;
			}
			this._position = 0;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001890C File Offset: 0x00016B0C
		private void EnsureSize(IArrayPool<char> bufferPool, int appendLength)
		{
			char[] array = BufferUtils.RentBuffer(bufferPool, (this._position + appendLength) * 2);
			if (this._buffer != null)
			{
				Array.Copy(this._buffer, array, this._position);
				BufferUtils.ReturnBuffer(bufferPool, this._buffer);
			}
			this._buffer = array;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00018957 File Offset: 0x00016B57
		public override string ToString()
		{
			return this.ToString(0, this._position);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00018966 File Offset: 0x00016B66
		public string ToString(int start, int length)
		{
			return new string(this._buffer, start, length);
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x00018975 File Offset: 0x00016B75
		public char[] InternalBuffer
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x040001F3 RID: 499
		private char[] _buffer;

		// Token: 0x040001F4 RID: 500
		private int _position;
	}
}
