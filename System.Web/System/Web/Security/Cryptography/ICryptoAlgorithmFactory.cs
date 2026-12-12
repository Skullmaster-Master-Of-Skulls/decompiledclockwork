using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000606 RID: 1542
	internal interface ICryptoAlgorithmFactory
	{
		// Token: 0x06004DA4 RID: 19876
		SymmetricAlgorithm GetEncryptionAlgorithm();

		// Token: 0x06004DA5 RID: 19877
		KeyedHashAlgorithm GetValidationAlgorithm();
	}
}
