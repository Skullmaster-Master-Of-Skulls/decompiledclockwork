using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000602 RID: 1538
	internal interface ICryptoServiceProvider
	{
		// Token: 0x06004D9B RID: 19867
		ICryptoService GetCryptoService(Purpose purpose, CryptoServiceOptions options = CryptoServiceOptions.None);
	}
}
