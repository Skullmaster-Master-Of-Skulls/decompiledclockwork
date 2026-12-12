using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000242 RID: 578
	public enum SignatureSubpacketTag
	{
		// Token: 0x040008C3 RID: 2243
		CreationTime = 2,
		// Token: 0x040008C4 RID: 2244
		ExpireTime,
		// Token: 0x040008C5 RID: 2245
		Exportable,
		// Token: 0x040008C6 RID: 2246
		TrustSig,
		// Token: 0x040008C7 RID: 2247
		RegExp,
		// Token: 0x040008C8 RID: 2248
		Revocable,
		// Token: 0x040008C9 RID: 2249
		KeyExpireTime = 9,
		// Token: 0x040008CA RID: 2250
		Placeholder,
		// Token: 0x040008CB RID: 2251
		PreferredSymmetricAlgorithms,
		// Token: 0x040008CC RID: 2252
		RevocationKey,
		// Token: 0x040008CD RID: 2253
		IssuerKeyId = 16,
		// Token: 0x040008CE RID: 2254
		NotationData = 20,
		// Token: 0x040008CF RID: 2255
		PreferredHashAlgorithms,
		// Token: 0x040008D0 RID: 2256
		PreferredCompressionAlgorithms,
		// Token: 0x040008D1 RID: 2257
		KeyServerPreferences,
		// Token: 0x040008D2 RID: 2258
		PreferredKeyServer,
		// Token: 0x040008D3 RID: 2259
		PrimaryUserId,
		// Token: 0x040008D4 RID: 2260
		PolicyUrl,
		// Token: 0x040008D5 RID: 2261
		KeyFlags,
		// Token: 0x040008D6 RID: 2262
		SignerUserId,
		// Token: 0x040008D7 RID: 2263
		RevocationReason,
		// Token: 0x040008D8 RID: 2264
		Features,
		// Token: 0x040008D9 RID: 2265
		SignatureTarget,
		// Token: 0x040008DA RID: 2266
		EmbeddedSignature
	}
}
