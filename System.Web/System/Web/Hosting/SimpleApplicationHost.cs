using System;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007E7 RID: 2023
	internal class SimpleApplicationHost : MarshalByRefObject, IApplicationHost
	{
		// Token: 0x06006083 RID: 24707 RVA: 0x0014D6E4 File Offset: 0x0014B8E4
		internal SimpleApplicationHost(VirtualPath virtualPath, string physicalPath)
		{
			if (string.IsNullOrEmpty(physicalPath))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("physicalPath");
			}
			if (FileUtil.IsSuspiciousPhysicalPath(physicalPath))
			{
				throw ExceptionUtil.ParameterInvalid(physicalPath);
			}
			this._appVirtualPath = virtualPath;
			this._appPhysicalPath = (StringUtil.StringEndsWith(physicalPath, "\\") ? physicalPath : (physicalPath + "\\"));
		}

		// Token: 0x06006084 RID: 24708 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006085 RID: 24709 RVA: 0x0014D741 File Offset: 0x0014B941
		public string GetVirtualPath()
		{
			return this._appVirtualPath.VirtualPathString;
		}

		// Token: 0x06006086 RID: 24710 RVA: 0x0014D74E File Offset: 0x0014B94E
		string IApplicationHost.GetPhysicalPath()
		{
			return this._appPhysicalPath;
		}

		// Token: 0x06006087 RID: 24711 RVA: 0x0014D756 File Offset: 0x0014B956
		IConfigMapPathFactory IApplicationHost.GetConfigMapPathFactory()
		{
			return new SimpleConfigMapPathFactory();
		}

		// Token: 0x06006088 RID: 24712 RVA: 0x0002E582 File Offset: 0x0002C782
		IntPtr IApplicationHost.GetConfigToken()
		{
			return IntPtr.Zero;
		}

		// Token: 0x06006089 RID: 24713 RVA: 0x0014D75D File Offset: 0x0014B95D
		string IApplicationHost.GetSiteName()
		{
			return WebConfigurationHost.DefaultSiteName;
		}

		// Token: 0x0600608A RID: 24714 RVA: 0x0014D764 File Offset: 0x0014B964
		string IApplicationHost.GetSiteID()
		{
			return "1";
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x00006164 File Offset: 0x00004364
		public void MessageReceived()
		{
		}

		// Token: 0x0400325A RID: 12890
		private VirtualPath _appVirtualPath;

		// Token: 0x0400325B RID: 12891
		private string _appPhysicalPath;
	}
}
