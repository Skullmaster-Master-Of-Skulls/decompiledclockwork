using System;

namespace System.Web.Configuration
{
	// Token: 0x02000704 RID: 1796
	internal interface IConfigMapPath2
	{
		// Token: 0x060056CC RID: 22220
		void GetPathConfigFilename(string siteID, VirtualPath path, out string directory, out string baseName);

		// Token: 0x060056CD RID: 22221
		string MapPath(string siteID, VirtualPath path);

		// Token: 0x060056CE RID: 22222
		VirtualPath GetAppPathForPath(string siteID, VirtualPath path);
	}
}
