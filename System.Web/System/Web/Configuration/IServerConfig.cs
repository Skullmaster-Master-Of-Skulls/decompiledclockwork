using System;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x0200070E RID: 1806
	internal interface IServerConfig
	{
		// Token: 0x06005707 RID: 22279
		string MapPath(IApplicationHost appHost, VirtualPath path);

		// Token: 0x06005708 RID: 22280
		string GetSiteNameFromSiteID(string siteID);

		// Token: 0x06005709 RID: 22281
		bool GetUncUser(IApplicationHost appHost, VirtualPath path, out string username, out string password);

		// Token: 0x0600570A RID: 22282
		string[] GetVirtualSubdirs(VirtualPath path, bool inApp);

		// Token: 0x0600570B RID: 22283
		long GetW3WPMemoryLimitInKB();
	}
}
