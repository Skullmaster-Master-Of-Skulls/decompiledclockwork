using System;
using System.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200026D RID: 621
	public interface CmsProcessable
	{
		// Token: 0x06000EFA RID: 3834
		void Write(Stream outStream);

		// Token: 0x06000EFB RID: 3835
		[Obsolete]
		object GetContent();
	}
}
