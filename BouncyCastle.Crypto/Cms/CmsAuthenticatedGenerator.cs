using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000254 RID: 596
	public class CmsAuthenticatedGenerator : CmsEnvelopedGenerator
	{
		// Token: 0x06000E7D RID: 3709 RVA: 0x00038FFC File Offset: 0x00037FFC
		public CmsAuthenticatedGenerator()
		{
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00039010 File Offset: 0x00038010
		public CmsAuthenticatedGenerator(SecureRandom rand)
			: base(rand)
		{
		}
	}
}
