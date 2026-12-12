using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D0 RID: 464
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	internal struct AuthIdentity
	{
		// Token: 0x0600125E RID: 4702 RVA: 0x00062454 File Offset: 0x00060654
		internal AuthIdentity(string userName, string password, string domain)
		{
			this.UserName = userName;
			this.UserNameLength = ((userName == null) ? 0 : userName.Length);
			this.Password = password;
			this.PasswordLength = ((password == null) ? 0 : password.Length);
			this.Domain = domain;
			this.DomainLength = ((domain == null) ? 0 : domain.Length);
			this.Flags = 2;
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x000624B3 File Offset: 0x000606B3
		public override string ToString()
		{
			return ValidationHelper.ToString(this.Domain) + "\\" + ValidationHelper.ToString(this.UserName);
		}

		// Token: 0x040014B4 RID: 5300
		internal string UserName;

		// Token: 0x040014B5 RID: 5301
		internal int UserNameLength;

		// Token: 0x040014B6 RID: 5302
		internal string Domain;

		// Token: 0x040014B7 RID: 5303
		internal int DomainLength;

		// Token: 0x040014B8 RID: 5304
		internal string Password;

		// Token: 0x040014B9 RID: 5305
		internal int PasswordLength;

		// Token: 0x040014BA RID: 5306
		internal int Flags;
	}
}
