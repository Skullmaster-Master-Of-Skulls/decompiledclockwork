using System;
using System.IO;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x0200085B RID: 2139
	internal class ResourcesBuildProvider : BaseResourcesBuildProvider
	{
		// Token: 0x06006540 RID: 25920 RVA: 0x001644DB File Offset: 0x001626DB
		protected override IResourceReader GetResourceReader(Stream inputStream)
		{
			return new ResourceReader(inputStream);
		}
	}
}
