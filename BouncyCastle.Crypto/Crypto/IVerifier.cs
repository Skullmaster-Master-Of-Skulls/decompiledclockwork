using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200038D RID: 909
	public interface IVerifier
	{
		// Token: 0x060018BF RID: 6335
		bool IsVerified(byte[] data);

		// Token: 0x060018C0 RID: 6336
		bool IsVerified(byte[] source, int off, int length);
	}
}
