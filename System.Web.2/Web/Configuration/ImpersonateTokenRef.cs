using System;

namespace System.Web.Configuration
{
	// Token: 0x02000208 RID: 520
	internal sealed class ImpersonateTokenRef : IDisposable
	{
		// Token: 0x06001C27 RID: 7207 RVA: 0x00080FD9 File Offset: 0x0007FFD9
		internal ImpersonateTokenRef(IntPtr token)
		{
			this._handle = token;
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001C28 RID: 7208 RVA: 0x00080FE8 File Offset: 0x0007FFE8
		internal IntPtr Handle
		{
			get
			{
				return this._handle;
			}
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x00080FF0 File Offset: 0x0007FFF0
		~ImpersonateTokenRef()
		{
			if (this._handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.CloseHandle(this._handle);
				this._handle = IntPtr.Zero;
			}
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00081040 File Offset: 0x00080040
		void IDisposable.Dispose()
		{
			if (this._handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.CloseHandle(this._handle);
				this._handle = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x040018BA RID: 6330
		private IntPtr _handle;
	}
}
