using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BC RID: 1724
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHIDENTITY
	{
		// Token: 0x06005340 RID: 21312 RVA: 0x00124750 File Offset: 0x00122950
		internal COAUTHIDENTITY(string usr, string dom, string pwd)
		{
			this.user = usr;
			this.userlen = ((this.user == null) ? 0 : this.user.Length);
			this.domain = dom;
			this.domainlen = ((this.domain == null) ? 0 : this.domain.Length);
			this.password = pwd;
			this.passwordlen = ((this.password == null) ? 0 : this.password.Length);
		}

		// Token: 0x04002BBE RID: 11198
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string user;

		// Token: 0x04002BBF RID: 11199
		internal int userlen;

		// Token: 0x04002BC0 RID: 11200
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string domain;

		// Token: 0x04002BC1 RID: 11201
		internal int domainlen;

		// Token: 0x04002BC2 RID: 11202
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string password;

		// Token: 0x04002BC3 RID: 11203
		internal int passwordlen;

		// Token: 0x04002BC4 RID: 11204
		internal int flags = 2;
	}
}
