using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x02000244 RID: 580
	internal abstract class KerberosBuffer : IDisposable
	{
		// Token: 0x06001158 RID: 4440 RVA: 0x0004C715 File Offset: 0x0004B715
		public KerberosBuffer(int size)
		{
			this._buffer = Marshal.AllocHGlobal(size);
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0004C734 File Offset: 0x0004B734
		~KerberosBuffer()
		{
			this.Dispose(false);
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0004C764 File Offset: 0x0004B764
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0004C770 File Offset: 0x0004B770
		private unsafe void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				lock (this)
				{
					if (!this._disposed && this._buffer != IntPtr.Zero)
					{
						try
						{
							SecBufferDesc* ptr = (SecBufferDesc*)(void*)this._buffer;
							SecBuffer* ptr2 = (SecBuffer*)(ptr + 1);
							if (ptr2->pvBuffer != IntPtr.Zero)
							{
								NativeMethods.FreeContextBuffer(ptr2->pvBuffer);
							}
						}
						finally
						{
							Marshal.FreeHGlobal(this._buffer);
							this._buffer = IntPtr.Zero;
						}
						this._disposed = true;
						if (disposing)
						{
							GC.SuppressFinalize(this);
						}
					}
				}
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x0004C82C File Offset: 0x0004B82C
		public IntPtr Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x040009C6 RID: 2502
		private IntPtr _buffer = IntPtr.Zero;

		// Token: 0x040009C7 RID: 2503
		private bool _disposed;
	}
}
