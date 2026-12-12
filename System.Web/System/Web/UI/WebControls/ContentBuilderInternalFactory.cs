using System;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200039F RID: 927
	internal class ContentBuilderInternalFactory : IWebObjectFactory
	{
		// Token: 0x06002C4F RID: 11343 RVA: 0x00090842 File Offset: 0x0008EA42
		object IWebObjectFactory.CreateInstance()
		{
			return new ContentBuilderInternal();
		}
	}
}
