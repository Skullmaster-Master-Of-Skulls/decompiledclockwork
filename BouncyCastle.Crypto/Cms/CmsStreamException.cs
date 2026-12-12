using System;
using System.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200027E RID: 638
	[Serializable]
	public class CmsStreamException : IOException
	{
		// Token: 0x06000F99 RID: 3993 RVA: 0x0003EE38 File Offset: 0x0003DE38
		public CmsStreamException()
		{
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0003EE4C File Offset: 0x0003DE4C
		public CmsStreamException(string name)
			: base(name)
		{
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x0003EE60 File Offset: 0x0003DE60
		public CmsStreamException(string name, Exception e)
			: base(name, e)
		{
		}
	}
}
