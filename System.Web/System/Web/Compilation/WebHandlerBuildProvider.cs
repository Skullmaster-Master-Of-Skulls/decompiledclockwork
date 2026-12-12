using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000861 RID: 2145
	internal class WebHandlerBuildProvider : SimpleHandlerBuildProvider
	{
		// Token: 0x0600655E RID: 25950 RVA: 0x00164931 File Offset: 0x00162B31
		protected override SimpleWebHandlerParser CreateParser()
		{
			return new WebHandlerParser(base.VirtualPath);
		}
	}
}
