using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000237 RID: 567
	public enum PublicKeyAlgorithmTag
	{
		// Token: 0x0400087A RID: 2170
		RsaGeneral = 1,
		// Token: 0x0400087B RID: 2171
		RsaEncrypt,
		// Token: 0x0400087C RID: 2172
		RsaSign,
		// Token: 0x0400087D RID: 2173
		ElGamalEncrypt = 16,
		// Token: 0x0400087E RID: 2174
		Dsa,
		// Token: 0x0400087F RID: 2175
		[Obsolete("Use 'ECDH' instead")]
		EC,
		// Token: 0x04000880 RID: 2176
		ECDH = 18,
		// Token: 0x04000881 RID: 2177
		ECDsa,
		// Token: 0x04000882 RID: 2178
		ElGamalGeneral,
		// Token: 0x04000883 RID: 2179
		DiffieHellman,
		// Token: 0x04000884 RID: 2180
		Experimental_1 = 100,
		// Token: 0x04000885 RID: 2181
		Experimental_2,
		// Token: 0x04000886 RID: 2182
		Experimental_3,
		// Token: 0x04000887 RID: 2183
		Experimental_4,
		// Token: 0x04000888 RID: 2184
		Experimental_5,
		// Token: 0x04000889 RID: 2185
		Experimental_6,
		// Token: 0x0400088A RID: 2186
		Experimental_7,
		// Token: 0x0400088B RID: 2187
		Experimental_8,
		// Token: 0x0400088C RID: 2188
		Experimental_9,
		// Token: 0x0400088D RID: 2189
		Experimental_10,
		// Token: 0x0400088E RID: 2190
		Experimental_11
	}
}
