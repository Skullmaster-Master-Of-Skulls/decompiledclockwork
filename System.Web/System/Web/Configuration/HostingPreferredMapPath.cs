using System;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x020006F0 RID: 1776
	internal class HostingPreferredMapPath : IConfigMapPath
	{
		// Token: 0x06005542 RID: 21826 RVA: 0x0012A47C File Offset: 0x0012867C
		internal static IConfigMapPath GetInstance()
		{
			IConfigMapPath instance = IISMapPath.GetInstance();
			IConfigMapPath configMapPath = HostingEnvironment.ConfigMapPath;
			if (configMapPath == null || instance.GetType() == configMapPath.GetType())
			{
				return instance;
			}
			return new HostingPreferredMapPath(instance, configMapPath);
		}

		// Token: 0x06005543 RID: 21827 RVA: 0x0012A4B4 File Offset: 0x001286B4
		private HostingPreferredMapPath(IConfigMapPath iisConfigMapPath, IConfigMapPath hostingConfigMapPath)
		{
			this._iisConfigMapPath = iisConfigMapPath;
			this._hostingConfigMapPath = hostingConfigMapPath;
		}

		// Token: 0x06005544 RID: 21828 RVA: 0x0012A4CC File Offset: 0x001286CC
		public string GetMachineConfigFilename()
		{
			string text = this._hostingConfigMapPath.GetMachineConfigFilename();
			if (string.IsNullOrEmpty(text))
			{
				text = this._iisConfigMapPath.GetMachineConfigFilename();
			}
			return text;
		}

		// Token: 0x06005545 RID: 21829 RVA: 0x0012A4FC File Offset: 0x001286FC
		public string GetRootWebConfigFilename()
		{
			string text = this._hostingConfigMapPath.GetRootWebConfigFilename();
			if (string.IsNullOrEmpty(text))
			{
				text = this._iisConfigMapPath.GetRootWebConfigFilename();
			}
			return text;
		}

		// Token: 0x06005546 RID: 21830 RVA: 0x0012A52A File Offset: 0x0012872A
		public void GetPathConfigFilename(string siteID, string path, out string directory, out string baseName)
		{
			this._hostingConfigMapPath.GetPathConfigFilename(siteID, path, out directory, out baseName);
			if (string.IsNullOrEmpty(directory))
			{
				this._iisConfigMapPath.GetPathConfigFilename(siteID, path, out directory, out baseName);
			}
		}

		// Token: 0x06005547 RID: 21831 RVA: 0x0012A555 File Offset: 0x00128755
		public void GetDefaultSiteNameAndID(out string siteName, out string siteID)
		{
			this._hostingConfigMapPath.GetDefaultSiteNameAndID(out siteName, out siteID);
			if (string.IsNullOrEmpty(siteID))
			{
				this._iisConfigMapPath.GetDefaultSiteNameAndID(out siteName, out siteID);
			}
		}

		// Token: 0x06005548 RID: 21832 RVA: 0x0012A57A File Offset: 0x0012877A
		public void ResolveSiteArgument(string siteArgument, out string siteName, out string siteID)
		{
			this._hostingConfigMapPath.ResolveSiteArgument(siteArgument, out siteName, out siteID);
			if (string.IsNullOrEmpty(siteID))
			{
				this._iisConfigMapPath.ResolveSiteArgument(siteArgument, out siteName, out siteID);
			}
		}

		// Token: 0x06005549 RID: 21833 RVA: 0x0012A5A4 File Offset: 0x001287A4
		public string MapPath(string siteID, string path)
		{
			string text = this._hostingConfigMapPath.MapPath(siteID, path);
			if (string.IsNullOrEmpty(text))
			{
				text = this._iisConfigMapPath.MapPath(siteID, path);
			}
			return text;
		}

		// Token: 0x0600554A RID: 21834 RVA: 0x0012A5D8 File Offset: 0x001287D8
		public string GetAppPathForPath(string siteID, string path)
		{
			string text = this._hostingConfigMapPath.GetAppPathForPath(siteID, path);
			if (text == null)
			{
				text = this._iisConfigMapPath.GetAppPathForPath(siteID, path);
			}
			return text;
		}

		// Token: 0x04002CB5 RID: 11445
		private IConfigMapPath _iisConfigMapPath;

		// Token: 0x04002CB6 RID: 11446
		private IConfigMapPath _hostingConfigMapPath;
	}
}
