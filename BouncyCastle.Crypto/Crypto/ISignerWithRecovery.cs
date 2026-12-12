using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020003FE RID: 1022
	public interface ISignerWithRecovery : ISigner
	{
		// Token: 0x06001B31 RID: 6961
		bool HasFullMessage();

		// Token: 0x06001B32 RID: 6962
		byte[] GetRecoveredMessage();

		// Token: 0x06001B33 RID: 6963
		void UpdateWithRecoveredMessage(byte[] signature);
	}
}
