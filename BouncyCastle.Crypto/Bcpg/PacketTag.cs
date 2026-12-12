using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000236 RID: 566
	public enum PacketTag
	{
		// Token: 0x04000863 RID: 2147
		Reserved,
		// Token: 0x04000864 RID: 2148
		PublicKeyEncryptedSession,
		// Token: 0x04000865 RID: 2149
		Signature,
		// Token: 0x04000866 RID: 2150
		SymmetricKeyEncryptedSessionKey,
		// Token: 0x04000867 RID: 2151
		OnePassSignature,
		// Token: 0x04000868 RID: 2152
		SecretKey,
		// Token: 0x04000869 RID: 2153
		PublicKey,
		// Token: 0x0400086A RID: 2154
		SecretSubkey,
		// Token: 0x0400086B RID: 2155
		CompressedData,
		// Token: 0x0400086C RID: 2156
		SymmetricKeyEncrypted,
		// Token: 0x0400086D RID: 2157
		Marker,
		// Token: 0x0400086E RID: 2158
		LiteralData,
		// Token: 0x0400086F RID: 2159
		Trust,
		// Token: 0x04000870 RID: 2160
		UserId,
		// Token: 0x04000871 RID: 2161
		PublicSubkey,
		// Token: 0x04000872 RID: 2162
		UserAttribute = 17,
		// Token: 0x04000873 RID: 2163
		SymmetricEncryptedIntegrityProtected,
		// Token: 0x04000874 RID: 2164
		ModificationDetectionCode,
		// Token: 0x04000875 RID: 2165
		Experimental1 = 60,
		// Token: 0x04000876 RID: 2166
		Experimental2,
		// Token: 0x04000877 RID: 2167
		Experimental3,
		// Token: 0x04000878 RID: 2168
		Experimental4
	}
}
