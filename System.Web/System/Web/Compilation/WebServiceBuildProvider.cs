using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000860 RID: 2144
	internal class WebServiceBuildProvider : SimpleHandlerBuildProvider
	{
		// Token: 0x0600655C RID: 25948 RVA: 0x0016491C File Offset: 0x00162B1C
		protected override SimpleWebHandlerParser CreateParser()
		{
			return new WebServiceParser(base.VirtualPath);
		}
	}
}
