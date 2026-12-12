using System;
using System.Text;

namespace System.Web.Hosting
{
	// Token: 0x020007C2 RID: 1986
	internal class RecyclableCharBuffer
	{
		// Token: 0x06005F20 RID: 24352 RVA: 0x001482F6 File Offset: 0x001464F6
		internal RecyclableCharBuffer()
		{
			this._charBuffer = (char[])RecyclableCharBuffer.s_CharBufferAllocator.GetBuffer();
			this._size = this._charBuffer.Length;
			this._freePos = 0;
			this._recyclable = true;
		}

		// Token: 0x06005F21 RID: 24353 RVA: 0x00148330 File Offset: 0x00146530
		internal void Dispose()
		{
			if (this._recyclable)
			{
				if (this._charBuffer != null)
				{
					RecyclableCharBuffer.s_CharBufferAllocator.ReuseBuffer(this._charBuffer);
				}
				if (this._byteBuffer != null)
				{
					RecyclableCharBuffer.s_ByteBufferAllocator.ReuseBuffer(this._byteBuffer);
				}
			}
			this._charBuffer = null;
			this._byteBuffer = null;
		}

		// Token: 0x06005F22 RID: 24354 RVA: 0x00148384 File Offset: 0x00146584
		private void Grow(int newSize)
		{
			if (newSize <= this._size)
			{
				return;
			}
			if (newSize < this._size * 2)
			{
				newSize = this._size * 2;
			}
			char[] array = new char[newSize];
			if (this._freePos > 0)
			{
				Array.Copy(this._charBuffer, array, this._freePos);
			}
			this._charBuffer = array;
			this._size = newSize;
			this._recyclable = false;
		}

		// Token: 0x06005F23 RID: 24355 RVA: 0x001483E8 File Offset: 0x001465E8
		internal void Append(char ch)
		{
			if (this._freePos >= this._size)
			{
				this.Grow(this._freePos + 1);
			}
			char[] charBuffer = this._charBuffer;
			int freePos = this._freePos;
			this._freePos = freePos + 1;
			charBuffer[freePos] = ch;
		}

		// Token: 0x06005F24 RID: 24356 RVA: 0x0014842C File Offset: 0x0014662C
		internal void Append(string s)
		{
			int length = s.Length;
			int num = this._freePos + length;
			if (num > this._size)
			{
				this.Grow(num);
			}
			s.CopyTo(0, this._charBuffer, this._freePos, length);
			this._freePos = num;
		}

		// Token: 0x06005F25 RID: 24357 RVA: 0x00148474 File Offset: 0x00146674
		internal byte[] GetEncodedBytesBuffer()
		{
			return this.GetEncodedBytesBuffer(Encoding.UTF8);
		}

		// Token: 0x06005F26 RID: 24358 RVA: 0x00148484 File Offset: 0x00146684
		internal byte[] GetEncodedBytesBuffer(Encoding encoding)
		{
			if (this._byteBuffer != null)
			{
				return this._byteBuffer;
			}
			if (encoding == null)
			{
				encoding = Encoding.UTF8;
			}
			this.Append('\0');
			if (this._recyclable)
			{
				this._byteBuffer = (byte[])RecyclableCharBuffer.s_ByteBufferAllocator.GetBuffer();
				if (this._freePos > 0)
				{
					encoding.GetBytes(this._charBuffer, 0, this._freePos, this._byteBuffer, 0);
				}
			}
			else
			{
				this._byteBuffer = encoding.GetBytes(this._charBuffer, 0, this._freePos);
			}
			return this._byteBuffer;
		}

		// Token: 0x06005F27 RID: 24359 RVA: 0x00148513 File Offset: 0x00146713
		public override string ToString()
		{
			if (this._charBuffer == null || this._freePos <= 0)
			{
				return null;
			}
			return new string(this._charBuffer, 0, this._freePos);
		}

		// Token: 0x04003196 RID: 12694
		private const int BUFFER_SIZE = 1024;

		// Token: 0x04003197 RID: 12695
		private const int MAX_FREE_BUFFERS = 64;

		// Token: 0x04003198 RID: 12696
		private static CharBufferAllocator s_CharBufferAllocator = new CharBufferAllocator(1024, 64);

		// Token: 0x04003199 RID: 12697
		private static UbyteBufferAllocator s_ByteBufferAllocator = new UbyteBufferAllocator(Encoding.UTF8.GetMaxByteCount(1024), 64);

		// Token: 0x0400319A RID: 12698
		private char[] _charBuffer;

		// Token: 0x0400319B RID: 12699
		private int _size;

		// Token: 0x0400319C RID: 12700
		private int _freePos;

		// Token: 0x0400319D RID: 12701
		private bool _recyclable;

		// Token: 0x0400319E RID: 12702
		private byte[] _byteBuffer;
	}
}
