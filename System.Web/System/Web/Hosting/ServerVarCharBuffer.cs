using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	// Token: 0x020007C6 RID: 1990
	internal class ServerVarCharBuffer
	{
		// Token: 0x06005F41 RID: 24385 RVA: 0x00148B14 File Offset: 0x00146D14
		internal ServerVarCharBuffer()
		{
			this._charBuffer = (char[])ServerVarCharBuffer.s_CharBufferAllocator.GetBuffer();
			this._recyclable = true;
		}

		// Token: 0x06005F42 RID: 24386 RVA: 0x00148B38 File Offset: 0x00146D38
		internal void Dispose()
		{
			if (this._pinned)
			{
				this._pinnedCharBufferHandle.Free();
				this._pinned = false;
			}
			if (this._recyclable && this._charBuffer != null)
			{
				ServerVarCharBuffer.s_CharBufferAllocator.ReuseBuffer(this._charBuffer);
			}
			this._charBuffer = null;
		}

		// Token: 0x17001B6A RID: 7018
		// (get) Token: 0x06005F43 RID: 24387 RVA: 0x00148B86 File Offset: 0x00146D86
		internal IntPtr PinnedAddress
		{
			get
			{
				if (!this._pinned)
				{
					this._pinnedCharBufferHandle = GCHandle.Alloc(this._charBuffer, GCHandleType.Pinned);
					this._pinnedAddr = Marshal.UnsafeAddrOfPinnedArrayElement(this._charBuffer, 0);
					this._pinned = true;
				}
				return this._pinnedAddr;
			}
		}

		// Token: 0x17001B6B RID: 7019
		// (get) Token: 0x06005F44 RID: 24388 RVA: 0x00148BC1 File Offset: 0x00146DC1
		internal int Length
		{
			get
			{
				return this._charBuffer.Length;
			}
		}

		// Token: 0x06005F45 RID: 24389 RVA: 0x00148BCB File Offset: 0x00146DCB
		internal void Resize(int newSize)
		{
			if (this._pinned)
			{
				this._pinnedCharBufferHandle.Free();
				this._pinned = false;
			}
			this._charBuffer = new char[newSize];
			this._recyclable = false;
		}

		// Token: 0x040031B5 RID: 12725
		private const int BUFFER_SIZE = 1024;

		// Token: 0x040031B6 RID: 12726
		private const int MAX_FREE_BUFFERS = 64;

		// Token: 0x040031B7 RID: 12727
		private static CharBufferAllocator s_CharBufferAllocator = new CharBufferAllocator(1024, 64);

		// Token: 0x040031B8 RID: 12728
		private bool _recyclable;

		// Token: 0x040031B9 RID: 12729
		private char[] _charBuffer;

		// Token: 0x040031BA RID: 12730
		private bool _pinned;

		// Token: 0x040031BB RID: 12731
		private GCHandle _pinnedCharBufferHandle;

		// Token: 0x040031BC RID: 12732
		private IntPtr _pinnedAddr;
	}
}
