using System;

namespace Org.BouncyCastle.Bcpg
{
	/// <remarks>Public Key Algorithm tag numbers.</remarks>
	// Token: 0x020004CD RID: 1229
	public enum PublicKeyAlgorithmTag
	{
		// Token: 0x04001D2D RID: 7469
		RsaGeneral = 1,
		// Token: 0x04001D2E RID: 7470
		RsaEncrypt,
		// Token: 0x04001D2F RID: 7471
		RsaSign,
		// Token: 0x04001D30 RID: 7472
		ElGamalEncrypt = 16,
		// Token: 0x04001D31 RID: 7473
		Dsa,
		// Token: 0x04001D32 RID: 7474
		EC,
		// Token: 0x04001D33 RID: 7475
		ECDsa,
		// Token: 0x04001D34 RID: 7476
		ElGamalGeneral,
		// Token: 0x04001D35 RID: 7477
		DiffieHellman,
		// Token: 0x04001D36 RID: 7478
		Experimental_1 = 100,
		// Token: 0x04001D37 RID: 7479
		Experimental_2,
		// Token: 0x04001D38 RID: 7480
		Experimental_3,
		// Token: 0x04001D39 RID: 7481
		Experimental_4,
		// Token: 0x04001D3A RID: 7482
		Experimental_5,
		// Token: 0x04001D3B RID: 7483
		Experimental_6,
		// Token: 0x04001D3C RID: 7484
		Experimental_7,
		// Token: 0x04001D3D RID: 7485
		Experimental_8,
		// Token: 0x04001D3E RID: 7486
		Experimental_9,
		// Token: 0x04001D3F RID: 7487
		Experimental_10,
		// Token: 0x04001D40 RID: 7488
		Experimental_11
	}
}
