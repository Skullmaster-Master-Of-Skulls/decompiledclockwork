using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x02000247 RID: 583
	internal sealed class KerberosCredential : IDisposable
	{
		// Token: 0x06001177 RID: 4471 RVA: 0x0004CE78 File Offset: 0x0004BE78
		internal KerberosCredential(CredentialUse usage)
		{
			string text = "";
			string text2 = "Kerberos";
			this._tsExpiry = new SECURITY_INTEGER();
			this._tsExpiry.LowPart = 0U;
			this._tsExpiry.HighPart = 0;
			this._credHandle = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SecHandle)));
			try
			{
				long num2;
				int num = NativeMethods.AcquireCredentialsHandleW(text, text2, (int)usage, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, this._credHandle, out num2);
				if ((long)num != 0L)
				{
					throw new SecurityException(SR.GetString("unsafe_UnableToAcquireKerberosCredentialHandle", new object[] { Utility.GetStatusMessage((uint)num) }));
				}
			}
			catch
			{
				if (this._credHandle != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(this._credHandle);
					this._credHandle = IntPtr.Zero;
					this._disposed = true;
				}
				throw;
			}
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0004CF78 File Offset: 0x0004BF78
		~KerberosCredential()
		{
			this.Dispose(false);
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0004CFA8 File Offset: 0x0004BFA8
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x0004CFB4 File Offset: 0x0004BFB4
		private void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				lock (this)
				{
					if (!this._disposed)
					{
						if (this._credHandle != IntPtr.Zero)
						{
							try
							{
								NativeMethods.FreeCredentialsHandle(this._credHandle);
							}
							finally
							{
								Marshal.FreeHGlobal(this._credHandle);
								this._credHandle = IntPtr.Zero;
							}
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

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0004D048 File Offset: 0x0004C048
		internal IntPtr CredentialHandle
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("KerberosCredential");
				}
				return this._credHandle;
			}
		}

		// Token: 0x040009D6 RID: 2518
		private IntPtr _credHandle = IntPtr.Zero;

		// Token: 0x040009D7 RID: 2519
		private SECURITY_INTEGER _tsExpiry;

		// Token: 0x040009D8 RID: 2520
		private bool _disposed;
	}
}
