using System;
using System.Web.Configuration;

namespace System.Web.Hosting
{
	// Token: 0x020007E8 RID: 2024
	[Serializable]
	internal class SimpleConfigMapPathFactory : IConfigMapPathFactory
	{
		// Token: 0x0600608C RID: 24716 RVA: 0x0014D76C File Offset: 0x0014B96C
		IConfigMapPath IConfigMapPathFactory.Create(string virtualPath, string physicalPath)
		{
			WebConfigurationFileMap webConfigurationFileMap = new WebConfigurationFileMap();
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			webConfigurationFileMap.VirtualDirectories.Add(virtualPath2.VirtualPathStringNoTrailingSlash, new VirtualDirectoryMapping(physicalPath, true));
			webConfigurationFileMap.VirtualDirectories.Add(HttpRuntime.AspClientScriptVirtualPath, new VirtualDirectoryMapping(HttpRuntime.AspClientScriptPhysicalPathInternal, false));
			return new UserMapPath(webConfigurationFileMap);
		}
	}
}
