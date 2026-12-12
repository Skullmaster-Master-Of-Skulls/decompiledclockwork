using System;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000286 RID: 646
	internal interface RecipientInfoGenerator
	{
		// Token: 0x06000FC0 RID: 4032
		RecipientInfo Generate(KeyParameter contentEncryptionKey, SecureRandom random);
	}
}
