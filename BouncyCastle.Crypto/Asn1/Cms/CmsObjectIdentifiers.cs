using System;
using Org.BouncyCastle.Asn1.Pkcs;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200003E RID: 62
	public abstract class CmsObjectIdentifiers
	{
		// Token: 0x04000106 RID: 262
		public static readonly DerObjectIdentifier Data = PkcsObjectIdentifiers.Data;

		// Token: 0x04000107 RID: 263
		public static readonly DerObjectIdentifier SignedData = PkcsObjectIdentifiers.SignedData;

		// Token: 0x04000108 RID: 264
		public static readonly DerObjectIdentifier EnvelopedData = PkcsObjectIdentifiers.EnvelopedData;

		// Token: 0x04000109 RID: 265
		public static readonly DerObjectIdentifier SignedAndEnvelopedData = PkcsObjectIdentifiers.SignedAndEnvelopedData;

		// Token: 0x0400010A RID: 266
		public static readonly DerObjectIdentifier DigestedData = PkcsObjectIdentifiers.DigestedData;

		// Token: 0x0400010B RID: 267
		public static readonly DerObjectIdentifier EncryptedData = PkcsObjectIdentifiers.EncryptedData;

		// Token: 0x0400010C RID: 268
		public static readonly DerObjectIdentifier AuthenticatedData = PkcsObjectIdentifiers.IdCTAuthData;

		// Token: 0x0400010D RID: 269
		public static readonly DerObjectIdentifier CompressedData = PkcsObjectIdentifiers.IdCTCompressedData;

		// Token: 0x0400010E RID: 270
		public static readonly DerObjectIdentifier AuthEnvelopedData = PkcsObjectIdentifiers.IdCTAuthEnvelopedData;

		// Token: 0x0400010F RID: 271
		public static readonly DerObjectIdentifier timestampedData = PkcsObjectIdentifiers.IdCTTimestampedData;

		// Token: 0x04000110 RID: 272
		public static readonly DerObjectIdentifier id_ri = new DerObjectIdentifier("1.3.6.1.5.5.7.16");

		// Token: 0x04000111 RID: 273
		public static readonly DerObjectIdentifier id_ri_ocsp_response = CmsObjectIdentifiers.id_ri.Branch("2");

		// Token: 0x04000112 RID: 274
		public static readonly DerObjectIdentifier id_ri_scvp = CmsObjectIdentifiers.id_ri.Branch("4");
	}
}
