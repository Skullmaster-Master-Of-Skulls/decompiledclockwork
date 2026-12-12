using System;
using System.Runtime.InteropServices;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007C5 RID: 1989
	internal class MemoryBytes
	{
		// Token: 0x06005F32 RID: 24370 RVA: 0x00148834 File Offset: 0x00146A34
		internal MemoryBytes(string fileName, long offset, long fileSize)
		{
			this._bufferType = BufferType.TransmitFile;
			this._intptrData = IntPtr.Zero;
			this._fileHandle = IntPtr.Zero;
			this._fileSize = fileSize;
			this._fileName = fileName;
			this._offset = offset;
			this._size = IntPtr.Size;
		}

		// Token: 0x06005F33 RID: 24371 RVA: 0x00148884 File Offset: 0x00146A84
		internal MemoryBytes(byte[] data, int size)
			: this(data, size, false, 0L)
		{
		}

		// Token: 0x06005F34 RID: 24372 RVA: 0x00148894 File Offset: 0x00146A94
		internal MemoryBytes(byte[] data, int size, bool useTransmitFile, long fileSize)
		{
			if (AppSettings.CheckMemoryBytes && (size < 0 || size > data.Length))
			{
				throw new ArgumentOutOfRangeException("size");
			}
			this._size = size;
			this._arrayData = data;
			this._intptrData = IntPtr.Zero;
			this._fileHandle = IntPtr.Zero;
			if (useTransmitFile)
			{
				this._bufferType = BufferType.TransmitFile;
			}
			this._fileSize = fileSize;
		}

		// Token: 0x06005F35 RID: 24373 RVA: 0x001488F9 File Offset: 0x00146AF9
		internal MemoryBytes(IntPtr data, int size, BufferType bufferType)
		{
			this._size = size;
			this._arrayData = null;
			this._intptrData = data;
			this._fileHandle = IntPtr.Zero;
			this._bufferType = bufferType;
		}

		// Token: 0x17001B65 RID: 7013
		// (get) Token: 0x06005F36 RID: 24374 RVA: 0x00148928 File Offset: 0x00146B28
		internal long FileSize
		{
			get
			{
				return this._fileSize;
			}
		}

		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x06005F37 RID: 24375 RVA: 0x00148930 File Offset: 0x00146B30
		internal bool IsBufferFromUnmanagedPool
		{
			get
			{
				return this._bufferType == BufferType.UnmanagedPool;
			}
		}

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x06005F38 RID: 24376 RVA: 0x0014893B File Offset: 0x00146B3B
		internal BufferType BufferType
		{
			get
			{
				return this._bufferType;
			}
		}

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x06005F39 RID: 24377 RVA: 0x00148943 File Offset: 0x00146B43
		internal int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17001B69 RID: 7017
		// (get) Token: 0x06005F3A RID: 24378 RVA: 0x0014894B File Offset: 0x00146B4B
		internal bool UseTransmitFile
		{
			get
			{
				return this._bufferType == BufferType.TransmitFile;
			}
		}

		// Token: 0x06005F3B RID: 24379 RVA: 0x00148956 File Offset: 0x00146B56
		private void CloseHandle()
		{
			if (this._fileHandle != IntPtr.Zero && this._fileHandle != UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				UnsafeNativeMethods.CloseHandle(this._fileHandle);
				this._fileHandle = IntPtr.Zero;
			}
		}

		// Token: 0x06005F3C RID: 24380 RVA: 0x00148994 File Offset: 0x00146B94
		private static byte[] IntPtrToBytes(IntPtr p, long offset, long length)
		{
			byte[] array = new byte[16 + IntPtr.Size];
			for (int i = 0; i < 8; i++)
			{
				array[i] = (byte)((offset >> 8 * i) & 255L);
			}
			for (int j = 0; j < 8; j++)
			{
				array[8 + j] = (byte)((length >> 8 * j) & 255L);
			}
			if (IntPtr.Size == 4)
			{
				int num = p.ToInt32();
				for (int k = 0; k < 4; k++)
				{
					array[16 + k] = (byte)((num >> 8 * k) & 255);
				}
			}
			else
			{
				long num2 = p.ToInt64();
				for (int l = 0; l < 8; l++)
				{
					array[16 + l] = (byte)((num2 >> 8 * l) & 255L);
				}
			}
			return array;
		}

		// Token: 0x06005F3D RID: 24381 RVA: 0x00148A5C File Offset: 0x00146C5C
		private void SetHandle()
		{
			if (this._fileName != null)
			{
				this._fileHandle = UnsafeNativeMethods.GetFileHandleForTransmitFile(this._fileName);
			}
			if (this._fileHandle != IntPtr.Zero)
			{
				this._arrayData = MemoryBytes.IntPtrToBytes(this._fileHandle, this._offset, this._fileSize);
			}
		}

		// Token: 0x06005F3E RID: 24382 RVA: 0x00148AB1 File Offset: 0x00146CB1
		internal IntPtr LockMemory()
		{
			this.SetHandle();
			if (this._arrayData != null)
			{
				this._pinnedArrayData = GCHandle.Alloc(this._arrayData, GCHandleType.Pinned);
				return Marshal.UnsafeAddrOfPinnedArrayElement(this._arrayData, 0);
			}
			return this._intptrData;
		}

		// Token: 0x06005F3F RID: 24383 RVA: 0x00148AE6 File Offset: 0x00146CE6
		internal void UnlockMemory()
		{
			this.CloseHandle();
			if (this._arrayData != null)
			{
				this._pinnedArrayData.Free();
			}
		}

		// Token: 0x040031AC RID: 12716
		private int _size;

		// Token: 0x040031AD RID: 12717
		private byte[] _arrayData;

		// Token: 0x040031AE RID: 12718
		private GCHandle _pinnedArrayData;

		// Token: 0x040031AF RID: 12719
		private IntPtr _intptrData;

		// Token: 0x040031B0 RID: 12720
		private long _fileSize;

		// Token: 0x040031B1 RID: 12721
		private IntPtr _fileHandle;

		// Token: 0x040031B2 RID: 12722
		private string _fileName;

		// Token: 0x040031B3 RID: 12723
		private long _offset;

		// Token: 0x040031B4 RID: 12724
		private BufferType _bufferType;
	}
}
