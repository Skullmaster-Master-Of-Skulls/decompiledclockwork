using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200025B RID: 603
	internal interface CmsSecureReadable
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000E9D RID: 3741
		AlgorithmIdentifier Algorithm { get; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000E9E RID: 3742
		object CryptoObject { get; }

		// Token: 0x06000E9F RID: 3743
		CmsReadable GetReadable(KeyParameter key);
	}
}
