using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006C9 RID: 1737
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COSERVERINFO : IDisposable
	{
		// Token: 0x060053CB RID: 21451 RVA: 0x00126528 File Offset: 0x00124728
		internal COSERVERINFO(string srvname, IntPtr authinf)
		{
			this.servername = srvname;
			this.authinfo = authinf;
		}

		// Token: 0x060053CC RID: 21452 RVA: 0x0012653E File Offset: 0x0012473E
		void IDisposable.Dispose()
		{
			this.authinfo = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x060053CD RID: 21453 RVA: 0x00126554 File Offset: 0x00124754
		~COSERVERINFO()
		{
		}

		// Token: 0x04002C13 RID: 11283
		internal int reserved1;

		// Token: 0x04002C14 RID: 11284
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string servername;

		// Token: 0x04002C15 RID: 11285
		internal IntPtr authinfo;

		// Token: 0x04002C16 RID: 11286
		internal int reserved2;
	}
}
