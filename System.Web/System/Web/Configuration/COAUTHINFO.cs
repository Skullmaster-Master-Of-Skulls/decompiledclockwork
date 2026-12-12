using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BE RID: 1726
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHINFO : IDisposable
	{
		// Token: 0x06005342 RID: 21314 RVA: 0x00124857 File Offset: 0x00122A57
		internal COAUTHINFO(RpcAuthent authent, RpcAuthor author, string serverprinc, RpcLevel level, RpcImpers impers, IntPtr ciptr)
		{
			this.authnsvc = authent;
			this.authzsvc = author;
			this.serverprincname = serverprinc;
			this.authnlevel = level;
			this.impersonationlevel = impers;
			this.authidentitydata = ciptr;
		}

		// Token: 0x06005343 RID: 21315 RVA: 0x0012488C File Offset: 0x00122A8C
		void IDisposable.Dispose()
		{
			this.authidentitydata = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06005344 RID: 21316 RVA: 0x001248A0 File Offset: 0x00122AA0
		~COAUTHINFO()
		{
		}

		// Token: 0x04002BCE RID: 11214
		internal RpcAuthent authnsvc;

		// Token: 0x04002BCF RID: 11215
		internal RpcAuthor authzsvc;

		// Token: 0x04002BD0 RID: 11216
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string serverprincname;

		// Token: 0x04002BD1 RID: 11217
		internal RpcLevel authnlevel;

		// Token: 0x04002BD2 RID: 11218
		internal RpcImpers impersonationlevel;

		// Token: 0x04002BD3 RID: 11219
		internal IntPtr authidentitydata;

		// Token: 0x04002BD4 RID: 11220
		internal int capabilities;
	}
}
