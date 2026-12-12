using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000388 RID: 904
	public interface IBlockResult
	{
		// Token: 0x060018B1 RID: 6321
		byte[] Collect();

		// Token: 0x060018B2 RID: 6322
		int Collect(byte[] destination, int offset);
	}
}
