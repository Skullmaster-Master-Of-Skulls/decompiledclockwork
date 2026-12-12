using System;
using System.IO;
using System.Resources;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x0200085C RID: 2140
	internal sealed class ResXBuildProvider : BaseResourcesBuildProvider
	{
		// Token: 0x06006542 RID: 25922 RVA: 0x001644EC File Offset: 0x001626EC
		protected override IResourceReader GetResourceReader(Stream inputStream)
		{
			ResXResourceReader resXResourceReader = new ResXResourceReader(inputStream);
			string text = HostingEnvironment.MapPath(base.VirtualPath);
			resXResourceReader.BasePath = Path.GetDirectoryName(text);
			return resXResourceReader;
		}
	}
}
