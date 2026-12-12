using System;
using System.Text;
using System.Threading;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x02000099 RID: 153
	internal sealed class HttpResponseUnmanagedBufferElement : HttpBaseMemoryResponseBufferElement, IHttpResponseElement
	{
		// Token: 0x060007DA RID: 2010 RVA: 0x00022E9F File Offset: 0x00021E9F
		static HttpResponseUnmanagedBufferElement()
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				HttpResponseUnmanagedBufferElement.s_Pool = UnsafeIISMethods.MgdGetBufferPool(BufferingParams.INTEGRATED_MODE_BUFFER_SIZE);
				return;
			}
			HttpResponseUnmanagedBufferElement.s_Pool = UnsafeNativeMethods.BufferPoolGetPool(31744, 64);
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00022ECC File Offset: 0x00021ECC
		internal HttpResponseUnmanagedBufferElement()
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				this._data = UnsafeIISMethods.MgdGetBuffer(HttpResponseUnmanagedBufferElement.s_Pool);
				this._size = BufferingParams.INTEGRATED_MODE_BUFFER_SIZE;
			}
			else
			{
				this._data = UnsafeNativeMethods.BufferPoolGetBuffer(HttpResponseUnmanagedBufferElement.s_Pool);
				this._size = 31744;
			}
			if (this._data == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			this._free = this._size;
			this._recycle = true;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00022F4C File Offset: 0x00021F4C
		protected override void Finalize()
		{
			try
			{
				IntPtr intPtr = Interlocked.Exchange(ref this._data, IntPtr.Zero);
				if (intPtr != IntPtr.Zero)
				{
					if (HttpRuntime.UseIntegratedPipeline)
					{
						UnsafeIISMethods.MgdReturnBuffer(intPtr);
					}
					else
					{
						UnsafeNativeMethods.BufferPoolReleaseBuffer(intPtr);
					}
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00022FA8 File Offset: 0x00021FA8
		internal override HttpResponseBufferElement Clone()
		{
			int num = this._size - this._free;
			byte[] array = new byte[num];
			Misc.CopyMemory(this._data, 0, array, 0, num);
			return new HttpResponseBufferElement(array, num);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00022FE0 File Offset: 0x00021FE0
		internal override void Recycle()
		{
			if (this._recycle)
			{
				this.ForceRecycle();
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00022FF0 File Offset: 0x00021FF0
		private void ForceRecycle()
		{
			IntPtr intPtr = Interlocked.Exchange(ref this._data, IntPtr.Zero);
			if (intPtr != IntPtr.Zero)
			{
				this._free = 0;
				this._recycle = false;
				if (HttpRuntime.UseIntegratedPipeline)
				{
					UnsafeIISMethods.MgdReturnBuffer(intPtr);
				}
				else
				{
					UnsafeNativeMethods.BufferPoolReleaseBuffer(intPtr);
				}
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00023048 File Offset: 0x00022048
		internal override int Append(byte[] data, int offset, int size)
		{
			if (this._free == 0 || size == 0)
			{
				return 0;
			}
			int num = ((this._free >= size) ? size : this._free);
			Misc.CopyMemory(data, offset, this._data, this._size - this._free, num);
			this._free -= num;
			return num;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x000230A0 File Offset: 0x000220A0
		internal override int Append(IntPtr data, int offset, int size)
		{
			if (this._free == 0 || size == 0)
			{
				return 0;
			}
			int num = ((this._free >= size) ? size : this._free);
			Misc.CopyMemory(data, offset, this._data, this._size - this._free, num);
			this._free -= num;
			return num;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x000230F7 File Offset: 0x000220F7
		internal void AdjustSize(int size)
		{
			this._free -= size;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00023108 File Offset: 0x00022108
		internal override void AppendEncodedChars(char[] data, int offset, int size, Encoder encoder, bool flushEncoder)
		{
			int num = HttpResponseUnmanagedBufferElement.UnsafeAppendEncodedChars(data, offset, size, this._data, this._size - this._free, this._free, encoder, flushEncoder);
			this._free -= num;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0002314C File Offset: 0x0002214C
		private unsafe static int UnsafeAppendEncodedChars(char[] src, int srcOffset, int srcSize, IntPtr dest, int destOffset, int destSize, Encoder encoder, bool flushEncoder)
		{
			byte* ptr = (byte*)(void*)dest + destOffset;
			int bytes;
			fixed (char* ptr2 = src)
			{
				bytes = encoder.GetBytes(ptr2 + srcOffset, srcSize, ptr, destSize, flushEncoder);
			}
			return bytes;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00023195 File Offset: 0x00022195
		long IHttpResponseElement.GetSize()
		{
			return (long)(this._size - this._free);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x000231A8 File Offset: 0x000221A8
		byte[] IHttpResponseElement.GetBytes()
		{
			int num = this._size - this._free;
			if (num > 0)
			{
				byte[] array = new byte[num];
				Misc.CopyMemory(this._data, 0, array, 0, num);
				return array;
			}
			return null;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x000231E0 File Offset: 0x000221E0
		void IHttpResponseElement.Send(HttpWorkerRequest wr)
		{
			int num = this._size - this._free;
			if (num > 0)
			{
				wr.SendResponseFromMemory(this._data, num, true);
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00023210 File Offset: 0x00022210
		internal unsafe IntPtr FreeLocation
		{
			get
			{
				int num = this._size - this._free;
				byte* ptr = (byte*)this._data.ToPointer();
				ptr += num;
				return new IntPtr((void*)ptr);
			}
		}

		// Token: 0x04001173 RID: 4467
		private IntPtr _data;

		// Token: 0x04001174 RID: 4468
		private static IntPtr s_Pool;
	}
}
