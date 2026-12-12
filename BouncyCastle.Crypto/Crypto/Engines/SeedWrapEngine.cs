using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200032B RID: 811
	public class SeedWrapEngine : Rfc3394WrapEngine
	{
		// Token: 0x0600157C RID: 5500 RVA: 0x000748C8 File Offset: 0x000738C8
		public SeedWrapEngine()
			: base(new SeedEngine())
		{
		}
	}
}
