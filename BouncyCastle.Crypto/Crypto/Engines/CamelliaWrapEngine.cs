using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200030B RID: 779
	public class CamelliaWrapEngine : Rfc3394WrapEngine
	{
		// Token: 0x06001419 RID: 5145 RVA: 0x00065A30 File Offset: 0x00064A30
		public CamelliaWrapEngine()
			: base(new CamelliaEngine())
		{
		}
	}
}
