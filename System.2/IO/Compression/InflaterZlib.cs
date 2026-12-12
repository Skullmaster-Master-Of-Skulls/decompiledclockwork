using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System.IO.Compression
{
	// Token: 0x02000422 RID: 1058
	internal class InflaterZlib : IInflater, IDisposable
	{
		// Token: 0x06002785 RID: 10117 RVA: 0x000B5FAC File Offset: 0x000B41AC
		internal InflaterZlib(int windowBits)
		{
			this._finished = false;
			this._isDisposed = false;
			this.InflateInit(windowBits);
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06002786 RID: 10118 RVA: 0x000B5FD4 File Offset: 0x000B41D4
		public int AvailableOutput
		{
			get
			{
				return (int)this._zlibStream.AvailOut;
			}
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x000B5FE1 File Offset: 0x000B41E1
		public bool Finished()
		{
			return this._finished;
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000B5FEC File Offset: 0x000B41EC
		public int Inflate(byte[] bytes, int offset, int length)
		{
			if (length == 0)
			{
				return 0;
			}
			int num2;
			try
			{
				int num;
				ZLibNative.ErrorCode errorCode = this.ReadInflateOutput(bytes, offset, length, ZLibNative.FlushCode.NoFlush, out num);
				if (errorCode == ZLibNative.ErrorCode.StreamEnd)
				{
					this._finished = true;
				}
				num2 = num;
			}
			finally
			{
				if (this._zlibStream.AvailIn == 0U && this._inputBufferHandle.IsAllocated)
				{
					this.DeallocateInputBufferHandle();
				}
			}
			return num2;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000B6050 File Offset: 0x000B4250
		public bool NeedsInput()
		{
			return this._zlibStream.AvailIn == 0U;
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000B6060 File Offset: 0x000B4260
		public void SetInput(byte[] inputBuffer, int startIndex, int count)
		{
			if (count == 0)
			{
				return;
			}
			object syncLock = this._syncLock;
			lock (syncLock)
			{
				this._inputBufferHandle = GCHandle.Alloc(inputBuffer, GCHandleType.Pinned);
				this._isValid = 1;
				this._zlibStream.NextIn = this._inputBufferHandle.AddrOfPinnedObject() + startIndex;
				this._zlibStream.AvailIn = (uint)count;
				this._finished = false;
			}
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x000B60E4 File Offset: 0x000B42E4
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			if (!this._isDisposed)
			{
				if (disposing)
				{
					this._zlibStream.Dispose();
				}
				if (this._inputBufferHandle.IsAllocated)
				{
					this.DeallocateInputBufferHandle();
				}
				this._isDisposed = true;
			}
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x000B6116 File Offset: 0x000B4316
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x000B6128 File Offset: 0x000B4328
		~InflaterZlib()
		{
			if (!Environment.HasShutdownStarted)
			{
				this.Dispose(false);
			}
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000B6160 File Offset: 0x000B4360
		[SecuritySafeCritical]
		private void InflateInit(int windowBits)
		{
			ZLibNative.ErrorCode errorCode;
			try
			{
				errorCode = ZLibNative.CreateZLibStreamForInflate(out this._zlibStream, windowBits);
			}
			catch (Exception ex)
			{
				throw new ZLibException(SR.GetString("ZLibErrorDLLLoadError"), ex);
			}
			switch (errorCode)
			{
			case ZLibNative.ErrorCode.VersionError:
				throw new ZLibException(SR.GetString("ZLibErrorVersionMismatch"), "inflateInit2_", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.MemError:
				throw new ZLibException(SR.GetString("ZLibErrorNotEnoughMemory"), "inflateInit2_", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.StreamError:
				throw new ZLibException(SR.GetString("ZLibErrorIncorrectInitParameters"), "inflateInit2_", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.Ok:
				return;
			}
			throw new ZLibException(SR.GetString("ZLibErrorUnexpected"), "inflateInit2_", (int)errorCode, this._zlibStream.GetErrorMessage());
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x000B624C File Offset: 0x000B444C
		private unsafe ZLibNative.ErrorCode ReadInflateOutput(byte[] outputBuffer, int offset, int length, ZLibNative.FlushCode flushCode, out int bytesRead)
		{
			object syncLock = this._syncLock;
			ZLibNative.ErrorCode errorCode2;
			lock (syncLock)
			{
				byte* ptr;
				if (outputBuffer == null || outputBuffer.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &outputBuffer[0];
				}
				this._zlibStream.NextOut = (IntPtr)((void*)ptr) + offset;
				this._zlibStream.AvailOut = (uint)length;
				ZLibNative.ErrorCode errorCode = this.Inflate(flushCode);
				bytesRead = length - (int)this._zlibStream.AvailOut;
				errorCode2 = errorCode;
			}
			return errorCode2;
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000B62E4 File Offset: 0x000B44E4
		[SecuritySafeCritical]
		private ZLibNative.ErrorCode Inflate(ZLibNative.FlushCode flushCode)
		{
			ZLibNative.ErrorCode errorCode;
			try
			{
				errorCode = this._zlibStream.Inflate(flushCode);
			}
			catch (Exception ex)
			{
				throw new ZLibException(SR.GetString("ZLibErrorDLLLoadError"), ex);
			}
			switch (errorCode)
			{
			case ZLibNative.ErrorCode.BufError:
				return errorCode;
			case ZLibNative.ErrorCode.MemError:
				throw new ZLibException(SR.GetString("ZLibErrorNotEnoughMemory"), "inflate_", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.DataError:
				throw new InvalidDataException(SR.GetString("GenericInvalidData"));
			case ZLibNative.ErrorCode.StreamError:
				throw new ZLibException(SR.GetString("ZLibErrorInconsistentStream"), "inflate_", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.Ok:
			case ZLibNative.ErrorCode.StreamEnd:
				return errorCode;
			}
			throw new ZLibException(SR.GetString("ZLibErrorUnexpected"), "inflate_", (int)errorCode, this._zlibStream.GetErrorMessage());
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x000B63C0 File Offset: 0x000B45C0
		private void DeallocateInputBufferHandle()
		{
			object syncLock = this._syncLock;
			lock (syncLock)
			{
				this._zlibStream.AvailIn = 0U;
				this._zlibStream.NextIn = ZLibNative.ZNullPtr;
				if (Interlocked.Exchange(ref this._isValid, 0) != 0)
				{
					this._inputBufferHandle.Free();
				}
			}
		}

		// Token: 0x04002168 RID: 8552
		private bool _finished;

		// Token: 0x04002169 RID: 8553
		private bool _isDisposed;

		// Token: 0x0400216A RID: 8554
		private ZLibNative.ZLibStreamHandle _zlibStream;

		// Token: 0x0400216B RID: 8555
		private GCHandle _inputBufferHandle;

		// Token: 0x0400216C RID: 8556
		private readonly object _syncLock = new object();

		// Token: 0x0400216D RID: 8557
		private int _isValid;
	}
}
