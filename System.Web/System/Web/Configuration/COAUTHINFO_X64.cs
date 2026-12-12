using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BF RID: 1727
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHINFO_X64 : IDisposable
	{
		// Token: 0x06005345 RID: 21317 RVA: 0x001248C8 File Offset: 0x00122AC8
		internal COAUTHINFO_X64(RpcAuthent authent, RpcAuthor author, string serverprinc, RpcLevel level, RpcImpers impers, IntPtr ciptr)
		{
			this.authnsvc = authent;
			this.authzsvc = author;
			this.serverprincname = serverprinc;
			this.authnlevel = level;
			this.impersonationlevel = impers;
			this.authidentitydata = ciptr;
		}

		// Token: 0x06005346 RID: 21318 RVA: 0x001248FD File Offset: 0x00122AFD
		void IDisposable.Dispose()
		{
			this.authidentitydata = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06005347 RID: 21319 RVA: 0x00124910 File Offset: 0x00122B10
		~COAUTHINFO_X64()
		{
		}

		// Token: 0x04002BD5 RID: 11221
		internal RpcAuthent authnsvc;

		// Token: 0x04002BD6 RID: 11222
		internal RpcAuthor authzsvc;

		// Token: 0x04002BD7 RID: 11223
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string serverprincname;

		// Token: 0x04002BD8 RID: 11224
		internal RpcLevel authnlevel;

		// Token: 0x04002BD9 RID: 11225
		internal RpcImpers impersonationlevel;

		// Token: 0x04002BDA RID: 11226
		internal IntPtr authidentitydata;

		// Token: 0x04002BDB RID: 11227
		internal int capabilities;

		// Token: 0x04002BDC RID: 11228
		internal int padding;
	}
}
