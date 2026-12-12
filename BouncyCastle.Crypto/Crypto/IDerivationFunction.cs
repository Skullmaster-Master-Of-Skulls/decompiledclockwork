using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020002AA RID: 682
	public interface IDerivationFunction
	{
		// Token: 0x060010BE RID: 4286
		void Init(IDerivationParameters parameters);

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060010BF RID: 4287
		IDigest Digest { get; }

		// Token: 0x060010C0 RID: 4288
		int GenerateBytes(byte[] output, int outOff, int length);
	}
}
