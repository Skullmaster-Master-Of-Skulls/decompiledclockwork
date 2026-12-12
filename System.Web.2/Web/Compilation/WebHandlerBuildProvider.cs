using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000193 RID: 403
	internal class WebHandlerBuildProvider : SimpleHandlerBuildProvider
	{
		// Token: 0x0600111D RID: 4381 RVA: 0x0004CB45 File Offset: 0x0004BB45
		protected override SimpleWebHandlerParser CreateParser()
		{
			return new WebHandlerParser(base.VirtualPath);
		}
	}
}
