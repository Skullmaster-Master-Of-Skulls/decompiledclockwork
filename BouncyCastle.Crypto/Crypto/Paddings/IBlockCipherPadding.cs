using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000391 RID: 913
	public interface IBlockCipherPadding
	{
		// Token: 0x060018C8 RID: 6344
		void Init(SecureRandom random);

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060018C9 RID: 6345
		string PaddingName { get; }

		// Token: 0x060018CA RID: 6346
		int AddPadding(byte[] input, int inOff);

		// Token: 0x060018CB RID: 6347
		int PadCount(byte[] input);
	}
}
