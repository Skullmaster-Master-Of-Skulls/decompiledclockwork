using System;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020002BF RID: 703
	internal class SimpleApplicationHost : MarshalByRefObject, IApplicationHost
	{
		// Token: 0x06002438 RID: 9272 RVA: 0x0009B248 File Offset: 0x0009A248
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

		// Token: 0x06002439 RID: 9273 RVA: 0x0009B2A5 File Offset: 0x0009A2A5
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x0009B2A8 File Offset: 0x0009A2A8
		public string GetVirtualPath()
		{
			return this._appVirtualPath.VirtualPathString;
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x0009B2B5 File Offset: 0x0009A2B5
		string IApplicationHost.GetPhysicalPath()
		{
			return this._appPhysicalPath;
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x0009B2BD File Offset: 0x0009A2BD
		IConfigMapPathFactory IApplicationHost.GetConfigMapPathFactory()
		{
			return new SimpleConfigMapPathFactory();
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x0009B2C4 File Offset: 0x0009A2C4
		IntPtr IApplicationHost.GetConfigToken()
		{
			return IntPtr.Zero;
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x0009B2CB File Offset: 0x0009A2CB
		string IApplicationHost.GetSiteName()
		{
			return WebConfigurationHost.DefaultSiteName;
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x0009B2D2 File Offset: 0x0009A2D2
		string IApplicationHost.GetSiteID()
		{
			return "1";
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x0009B2D9 File Offset: 0x0009A2D9
		public void MessageReceived()
		{
		}

		// Token: 0x04001C3A RID: 7226
		private VirtualPath _appVirtualPath;

		// Token: 0x04001C3B RID: 7227
		private string _appPhysicalPath;
	}
}
