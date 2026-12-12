using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000432 RID: 1074
	public interface TlsHandshakeHash : IDigest
	{
		// Token: 0x06001CB8 RID: 7352
		void Init(TlsContext context);

		// Token: 0x06001CB9 RID: 7353
		TlsHandshakeHash NotifyPrfDetermined();

		// Token: 0x06001CBA RID: 7354
		void TrackHashAlgorithm(byte hashAlgorithm);

		// Token: 0x06001CBB RID: 7355
		void SealHashAlgorithms();

		// Token: 0x06001CBC RID: 7356
		TlsHandshakeHash StopTracking();

		// Token: 0x06001CBD RID: 7357
		IDigest ForkPrfHash();

		// Token: 0x06001CBE RID: 7358
		byte[] GetFinalHash(byte hashAlgorithm);
	}
}
