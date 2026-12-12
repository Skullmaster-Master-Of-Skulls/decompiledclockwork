using System;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003A3 RID: 931
	internal class ContentPlaceHolderBuilderFactory : IWebObjectFactory
	{
		// Token: 0x06002C66 RID: 11366 RVA: 0x00090A81 File Offset: 0x0008EC81
		object IWebObjectFactory.CreateInstance()
		{
			return new ContentPlaceHolderBuilder();
		}
	}
}
