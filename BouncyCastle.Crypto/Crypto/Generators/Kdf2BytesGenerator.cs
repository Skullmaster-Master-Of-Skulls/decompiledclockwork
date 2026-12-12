using System;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x0200034D RID: 845
	public class Kdf2BytesGenerator : BaseKdfBytesGenerator
	{
		// Token: 0x0600165D RID: 5725 RVA: 0x0008076C File Offset: 0x0007F76C
		public Kdf2BytesGenerator(IDigest digest)
			: base(1, digest)
		{
		}
	}
}
