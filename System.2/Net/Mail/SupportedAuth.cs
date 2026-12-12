using System;

namespace System.Net.Mail
{
	// Token: 0x02000296 RID: 662
	internal enum SupportedAuth
	{
		// Token: 0x04001870 RID: 6256
		None,
		// Token: 0x04001871 RID: 6257
		Login,
		// Token: 0x04001872 RID: 6258
		NTLM,
		// Token: 0x04001873 RID: 6259
		GSSAPI = 4,
		// Token: 0x04001874 RID: 6260
		WDigest = 8
	}
}
