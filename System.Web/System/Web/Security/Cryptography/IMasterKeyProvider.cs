using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000603 RID: 1539
	internal interface IMasterKeyProvider
	{
		// Token: 0x06004D9C RID: 19868
		CryptographicKey GetEncryptionKey();

		// Token: 0x06004D9D RID: 19869
		CryptographicKey GetValidationKey();
	}
}
