using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006CA RID: 1738
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COSERVERINFO_X64 : IDisposable
	{
		// Token: 0x060053CE RID: 21454 RVA: 0x0012657C File Offset: 0x0012477C
		internal COSERVERINFO_X64(string srvname, IntPtr authinf)
		{
			this.servername = srvname;
			this.authinfo = authinf;
		}

		// Token: 0x060053CF RID: 21455 RVA: 0x00126592 File Offset: 0x00124792
		void IDisposable.Dispose()
		{
			this.authinfo = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x060053D0 RID: 21456 RVA: 0x001265A8 File Offset: 0x001247A8
		~COSERVERINFO_X64()
		{
		}

		// Token: 0x04002C17 RID: 11287
		internal int reserved1;

		// Token: 0x04002C18 RID: 11288
		internal int padding1;

		// Token: 0x04002C19 RID: 11289
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string servername;

		// Token: 0x04002C1A RID: 11290
		internal IntPtr authinfo;

		// Token: 0x04002C1B RID: 11291
		internal int reserved2;

		// Token: 0x04002C1C RID: 11292
		internal int padding2;
	}
}
