using System;
using Org.BouncyCastle.Asn1.Nist;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200025D RID: 605
	internal class CmsAuthEnvelopedGenerator
	{
		// Token: 0x04000933 RID: 2355
		public static readonly string Aes128Ccm = NistObjectIdentifiers.IdAes128Ccm.Id;

		// Token: 0x04000934 RID: 2356
		public static readonly string Aes192Ccm = NistObjectIdentifiers.IdAes192Ccm.Id;

		// Token: 0x04000935 RID: 2357
		public static readonly string Aes256Ccm = NistObjectIdentifiers.IdAes256Ccm.Id;

		// Token: 0x04000936 RID: 2358
		public static readonly string Aes128Gcm = NistObjectIdentifiers.IdAes128Gcm.Id;

		// Token: 0x04000937 RID: 2359
		public static readonly string Aes192Gcm = NistObjectIdentifiers.IdAes192Gcm.Id;

		// Token: 0x04000938 RID: 2360
		public static readonly string Aes256Gcm = NistObjectIdentifiers.IdAes256Gcm.Id;
	}
}
