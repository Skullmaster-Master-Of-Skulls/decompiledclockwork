using System;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200024E RID: 590
	[Serializable]
	public class CmsException : Exception
	{
		// Token: 0x06000E5D RID: 3677 RVA: 0x000387A8 File Offset: 0x000377A8
		public CmsException()
		{
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x000387BC File Offset: 0x000377BC
		public CmsException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x000387D0 File Offset: 0x000377D0
		public CmsException(string msg, Exception e)
			: base(msg, e)
		{
		}
	}
}
