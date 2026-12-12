using System;
using System.Web.Configuration;

namespace System.Web.Hosting
{
	// Token: 0x020007BD RID: 1981
	[Serializable]
	internal class ISAPIConfigMapPathFactory : IConfigMapPathFactory
	{
		// Token: 0x06005F03 RID: 24323 RVA: 0x00148098 File Offset: 0x00146298
		IConfigMapPath IConfigMapPathFactory.Create(string virtualPath, string physicalPath)
		{
			return IISMapPath.GetInstance();
		}
	}
}
