using System;

namespace System.Web.Configuration
{
	// Token: 0x0200070C RID: 1804
	internal sealed class ImpersonateTokenRef : IDisposable
	{
		// Token: 0x060056FE RID: 22270 RVA: 0x0012FF43 File Offset: 0x0012E143
		internal ImpersonateTokenRef(IntPtr token)
		{
			this._handle = token;
		}

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x060056FF RID: 22271 RVA: 0x0012FF52 File Offset: 0x0012E152
		internal IntPtr Handle
		{
			get
			{
				return this._handle;
			}
		}

		// Token: 0x06005700 RID: 22272 RVA: 0x0012FF5C File Offset: 0x0012E15C
		~ImpersonateTokenRef()
		{
			if (this._handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.CloseHandle(this._handle);
				this._handle = IntPtr.Zero;
			}
		}

		// Token: 0x06005701 RID: 22273 RVA: 0x0012FFAC File Offset: 0x0012E1AC
		void IDisposable.Dispose()
		{
			if (this._handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.CloseHandle(this._handle);
				this._handle = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x04002E33 RID: 11827
		private IntPtr _handle;
	}
}
