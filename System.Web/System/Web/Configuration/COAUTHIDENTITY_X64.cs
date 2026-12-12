using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BD RID: 1725
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHIDENTITY_X64
	{
		// Token: 0x06005341 RID: 21313 RVA: 0x001247D4 File Offset: 0x001229D4
		internal COAUTHIDENTITY_X64(string usr, string dom, string pwd)
		{
			this.user = usr;
			this.userlen = ((this.user == null) ? 0 : this.user.Length);
			this.domain = dom;
			this.domainlen = ((this.domain == null) ? 0 : this.domain.Length);
			this.password = pwd;
			this.passwordlen = ((this.password == null) ? 0 : this.password.Length);
		}

		// Token: 0x04002BC5 RID: 11205
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string user;

		// Token: 0x04002BC6 RID: 11206
		internal int userlen;

		// Token: 0x04002BC7 RID: 11207
		internal int padding1;

		// Token: 0x04002BC8 RID: 11208
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string domain;

		// Token: 0x04002BC9 RID: 11209
		internal int domainlen;

		// Token: 0x04002BCA RID: 11210
		internal int padding2;

		// Token: 0x04002BCB RID: 11211
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string password;

		// Token: 0x04002BCC RID: 11212
		internal int passwordlen;

		// Token: 0x04002BCD RID: 11213
		internal int flags = 2;
	}
}
