using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020002D1 RID: 721
	public interface IXof : IDigest
	{
		// Token: 0x06001274 RID: 4724
		int DoFinal(byte[] output, int outOff, int outLen);
	}
}
