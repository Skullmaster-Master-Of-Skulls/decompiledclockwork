using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200042B RID: 1067
	public interface TlsCipher
	{
		// Token: 0x06001CA7 RID: 7335
		int GetPlaintextLimit(int ciphertextLimit);

		// Token: 0x06001CA8 RID: 7336
		byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len);

		// Token: 0x06001CA9 RID: 7337
		byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len);
	}
}
