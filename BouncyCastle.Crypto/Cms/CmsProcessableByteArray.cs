using System;
using System.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200026F RID: 623
	public class CmsProcessableByteArray : CmsProcessable, CmsReadable
	{
		// Token: 0x06000EFD RID: 3837 RVA: 0x0003B298 File Offset: 0x0003A298
		public CmsProcessableByteArray(byte[] bytes)
		{
			this.bytes = bytes;
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0003B2B4 File Offset: 0x0003A2B4
		public virtual Stream GetInputStream()
		{
			return new MemoryStream(this.bytes, false);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0003B2D0 File Offset: 0x0003A2D0
		public virtual void Write(Stream zOut)
		{
			zOut.Write(this.bytes, 0, this.bytes.Length);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0003B2F4 File Offset: 0x0003A2F4
		[Obsolete]
		public virtual object GetContent()
		{
			return this.bytes.Clone();
		}

		// Token: 0x0400095F RID: 2399
		private readonly byte[] bytes;
	}
}
