using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000307 RID: 775
	public class AesWrapEngine : Rfc3394WrapEngine
	{
		// Token: 0x060013DD RID: 5085 RVA: 0x00060EF0 File Offset: 0x0005FEF0
		public AesWrapEngine()
			: base(new AesEngine())
		{
		}
	}
}
