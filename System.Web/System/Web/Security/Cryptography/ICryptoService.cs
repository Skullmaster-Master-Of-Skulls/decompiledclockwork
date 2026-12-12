using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000607 RID: 1543
	internal interface ICryptoService
	{
		// Token: 0x06004DA6 RID: 19878
		byte[] Protect(byte[] clearData);

		// Token: 0x06004DA7 RID: 19879
		byte[] Unprotect(byte[] protectedData);
	}
}
