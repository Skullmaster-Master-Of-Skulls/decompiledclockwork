using System;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200024F RID: 591
	[Serializable]
	public class CmsAttributeTableGenerationException : CmsException
	{
		// Token: 0x06000E60 RID: 3680 RVA: 0x000387E8 File Offset: 0x000377E8
		public CmsAttributeTableGenerationException()
		{
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x000387FC File Offset: 0x000377FC
		public CmsAttributeTableGenerationException(string name)
			: base(name)
		{
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00038810 File Offset: 0x00037810
		public CmsAttributeTableGenerationException(string name, Exception e)
			: base(name, e)
		{
		}
	}
}
