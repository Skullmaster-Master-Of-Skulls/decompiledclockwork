using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200035D RID: 861
	public interface IMac
	{
		// Token: 0x060016FA RID: 5882
		void Init(ICipherParameters parameters);

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060016FB RID: 5883
		string AlgorithmName { get; }

		// Token: 0x060016FC RID: 5884
		int GetMacSize();

		// Token: 0x060016FD RID: 5885
		void Update(byte input);

		// Token: 0x060016FE RID: 5886
		void BlockUpdate(byte[] input, int inOff, int len);

		// Token: 0x060016FF RID: 5887
		int DoFinal(byte[] output, int outOff);

		// Token: 0x06001700 RID: 5888
		void Reset();
	}
}
