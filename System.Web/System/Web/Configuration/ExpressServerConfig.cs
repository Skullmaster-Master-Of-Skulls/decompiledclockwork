using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006D6 RID: 1750
	internal sealed class ExpressServerConfig : IServerConfig, IServerConfig2, IConfigMapPath, IConfigMapPath2, IDisposable
	{
		// Token: 0x0600542D RID: 21549 RVA: 0x00126EA8 File Offset: 0x001250A8
		internal static IServerConfig GetInstance(string version)
		{
			if (ExpressServerConfig.s_instance == null)
			{
				object obj = ExpressServerConfig.s_initLock;
				lock (obj)
				{
					if (ExpressServerConfig.s_instance == null)
					{
						if (Thread.GetDomain().IsDefaultAppDomain())
						{
							throw new InvalidOperationException();
						}
						ExpressServerConfig.s_instance = new ExpressServerConfig(version);
					}
				}
			}
			return ExpressServerConfig.s_instance;
		}

		// Token: 0x0600542E RID: 21550 RVA: 0x00126F14 File Offset: 0x00125114
		static ExpressServerConfig()
		{
			HttpRuntime.ForceStaticInit();
		}

		// Token: 0x0600542F RID: 21551 RVA: 0x000030B5 File Offset: 0x000012B5
		private ExpressServerConfig()
		{
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x00126F25 File Offset: 0x00125125
		internal ExpressServerConfig(string version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this._nativeConfig = new NativeConfig(version);
		}

		// Token: 0x17001801 RID: 6145
		// (get) Token: 0x06005431 RID: 21553 RVA: 0x00126F48 File Offset: 0x00125148
		private string CurrentAppSiteName
		{
			get
			{
				string text = this._currentAppSiteName;
				if (text == null)
				{
					text = HostingEnvironment.SiteNameNoDemand;
					if (text == null)
					{
						text = this._nativeConfig.GetSiteNameFromId(1U);
					}
					this._currentAppSiteName = text;
				}
				return text;
			}
		}

		// Token: 0x06005432 RID: 21554 RVA: 0x00126F80 File Offset: 0x00125180
		void IDisposable.Dispose()
		{
			NativeConfig nativeConfig = this._nativeConfig;
			this._nativeConfig = null;
			if (nativeConfig != null)
			{
				nativeConfig.Dispose();
			}
		}

		// Token: 0x06005433 RID: 21555 RVA: 0x00126FA4 File Offset: 0x001251A4
		string IServerConfig.GetSiteNameFromSiteID(string siteID)
		{
			uint num;
			if (!uint.TryParse(siteID, out num))
			{
				return string.Empty;
			}
			return this._nativeConfig.GetSiteNameFromId(num);
		}

		// Token: 0x06005434 RID: 21556 RVA: 0x00126FD0 File Offset: 0x001251D0
		string IServerConfig.MapPath(IApplicationHost appHost, VirtualPath path)
		{
			string text = ((appHost == null) ? this.CurrentAppSiteName : appHost.GetSiteName());
			string text2 = this._nativeConfig.MapPathDirect(text, path);
			if (FileUtil.IsSuspiciousPhysicalPath(text2))
			{
				throw new InvalidOperationException(SR.GetString("Cannot_map_path", new object[] { path.VirtualPathString }));
			}
			return text2;
		}

		// Token: 0x06005435 RID: 21557 RVA: 0x00127028 File Offset: 0x00125228
		string[] IServerConfig.GetVirtualSubdirs(VirtualPath path, bool inApp)
		{
			if (!inApp)
			{
				throw new NotSupportedException();
			}
			string virtualPathString = path.VirtualPathString;
			string[] array = null;
			int num = 0;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			int num2 = 0;
			try
			{
				int num3 = 0;
				int num4 = this._nativeConfig.MgdGetAppCollection(this.CurrentAppSiteName, virtualPathString, out intPtr2, out num2, out intPtr, out num3);
				if (num4 < 0 || intPtr2 == IntPtr.Zero)
				{
					throw new InvalidOperationException(SR.GetString("Cant_Enumerate_NativeDirs", new object[] { num4 }));
				}
				string text = StringUtil.StringFromWCharPtr(intPtr2, num2);
				Marshal.FreeBSTR(intPtr2);
				intPtr2 = IntPtr.Zero;
				num2 = 0;
				array = new string[num3];
				int num5 = virtualPathString.Length;
				if (virtualPathString[num5 - 1] == '/')
				{
					num5--;
				}
				int length = text.Length;
				string text2 = ((num5 > length) ? virtualPathString.Substring(length, num5 - length) : string.Empty);
				uint num6 = 0U;
				while ((ulong)num6 < (ulong)((long)num3))
				{
					num4 = UnsafeIISMethods.MgdGetNextVPath(intPtr, num6, out intPtr2, out num2);
					if (num4 < 0 || intPtr2 == IntPtr.Zero)
					{
						throw new InvalidOperationException(SR.GetString("Cant_Enumerate_NativeDirs", new object[] { num4 }));
					}
					string text3 = ((num2 > 1) ? StringUtil.StringFromWCharPtr(intPtr2, num2) : null);
					Marshal.FreeBSTR(intPtr2);
					intPtr2 = IntPtr.Zero;
					num2 = 0;
					if (text3 != null && text3.Length > text2.Length)
					{
						if (text2.Length == 0)
						{
							if (text3.IndexOf('/', 1) == -1)
							{
								array[num++] = text3.Substring(1);
							}
						}
						else if (StringUtil.EqualsIgnoreCase(text2, 0, text3, 0, text2.Length))
						{
							int num7 = text3.IndexOf('/', 1 + text2.Length);
							if (num7 > -1)
							{
								array[num++] = text3.Substring(text2.Length + 1, num7 - text2.Length);
							}
							else
							{
								array[num++] = text3.Substring(text2.Length + 1);
							}
						}
					}
					num6 += 1U;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.Release(intPtr);
					intPtr = IntPtr.Zero;
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeBSTR(intPtr2);
					intPtr2 = IntPtr.Zero;
				}
			}
			string[] array2 = null;
			if (num > 0)
			{
				array2 = new string[num];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = array[i];
				}
			}
			return array2;
		}

		// Token: 0x06005436 RID: 21558 RVA: 0x001272B8 File Offset: 0x001254B8
		bool IServerConfig2.IsWithinApp(string virtualPath)
		{
			return this._nativeConfig.MgdIsWithinApp(this.CurrentAppSiteName, HttpRuntime.AppDomainAppVirtualPathString, virtualPath);
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x001272D4 File Offset: 0x001254D4
		bool IServerConfig.GetUncUser(IApplicationHost appHost, VirtualPath path, out string username, out string password)
		{
			bool flag = false;
			username = null;
			password = null;
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			IntPtr zero2 = IntPtr.Zero;
			int num2 = 0;
			try
			{
				if (this._nativeConfig.MgdGetVrPathCreds(appHost.GetSiteName(), path.VirtualPathString, out zero, out num, out zero2, out num2) == 0)
				{
					username = ((num > 0) ? StringUtil.StringFromWCharPtr(zero, num) : null);
					password = ((num2 > 0) ? StringUtil.StringFromWCharPtr(zero2, num2) : null);
					flag = !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero);
				}
				if (zero2 != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero2);
				}
			}
			return flag;
		}

		// Token: 0x06005438 RID: 21560 RVA: 0x00127398 File Offset: 0x00125598
		long IServerConfig.GetW3WPMemoryLimitInKB()
		{
			long num = 0L;
			int num2 = UnsafeIISMethods.MgdGetMemoryLimitKB(out num);
			if (num2 < 0)
			{
				return 0L;
			}
			return num;
		}

		// Token: 0x06005439 RID: 21561 RVA: 0x001273B8 File Offset: 0x001255B8
		string IConfigMapPath.GetMachineConfigFilename()
		{
			return HttpConfigurationSystem.MachineConfigurationFilePath;
		}

		// Token: 0x0600543A RID: 21562 RVA: 0x001273BF File Offset: 0x001255BF
		string IConfigMapPath.GetRootWebConfigFilename()
		{
			return HttpConfigurationSystem.RootWebConfigurationFilePath;
		}

		// Token: 0x0600543B RID: 21563 RVA: 0x001273C6 File Offset: 0x001255C6
		private void GetPathConfigFilenameWorker(string siteID, VirtualPath path, out string directory, out string baseName)
		{
			directory = this.MapPathCaching(siteID, path);
			if (directory != null)
			{
				baseName = "web.config";
				return;
			}
			baseName = null;
		}

		// Token: 0x0600543C RID: 21564 RVA: 0x001273E3 File Offset: 0x001255E3
		void IConfigMapPath.GetPathConfigFilename(string siteID, string path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, VirtualPath.Create(path), out directory, out baseName);
		}

		// Token: 0x0600543D RID: 21565 RVA: 0x001273F5 File Offset: 0x001255F5
		void IConfigMapPath2.GetPathConfigFilename(string siteID, VirtualPath path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, path, out directory, out baseName);
		}

		// Token: 0x0600543E RID: 21566 RVA: 0x00127402 File Offset: 0x00125602
		void IConfigMapPath.GetDefaultSiteNameAndID(out string siteName, out string siteID)
		{
			siteID = "1";
			siteName = this._nativeConfig.GetSiteNameFromId(1U);
		}

		// Token: 0x0600543F RID: 21567 RVA: 0x0012741C File Offset: 0x0012561C
		void IConfigMapPath.ResolveSiteArgument(string siteArgument, out string siteName, out string siteID)
		{
			if (string.IsNullOrEmpty(siteArgument) || StringUtil.EqualsIgnoreCase(siteArgument, "1") || StringUtil.EqualsIgnoreCase(siteArgument, this._nativeConfig.GetSiteNameFromId(1U)))
			{
				siteName = this._nativeConfig.GetSiteNameFromId(1U);
				siteID = "1";
				return;
			}
			siteName = string.Empty;
			siteID = string.Empty;
			string text = null;
			if (IISMapPath.IsSiteId(siteArgument))
			{
				uint num;
				if (uint.TryParse(siteArgument, out num))
				{
					text = this._nativeConfig.GetSiteNameFromId(num);
				}
			}
			else
			{
				uint num2 = this._nativeConfig.MgdResolveSiteName(siteArgument);
				if (num2 != 0U)
				{
					siteID = num2.ToString(CultureInfo.InvariantCulture);
					siteName = siteArgument;
					return;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				siteName = text;
				siteID = siteArgument;
				return;
			}
			siteName = siteArgument;
			siteID = string.Empty;
		}

		// Token: 0x06005440 RID: 21568 RVA: 0x001274D4 File Offset: 0x001256D4
		private string MapPathWorker(string siteID, VirtualPath path)
		{
			return this.MapPathCaching(siteID, path);
		}

		// Token: 0x06005441 RID: 21569 RVA: 0x001274DE File Offset: 0x001256DE
		string IConfigMapPath2.MapPath(string siteID, VirtualPath path)
		{
			return this.MapPathWorker(siteID, path);
		}

		// Token: 0x06005442 RID: 21570 RVA: 0x001274E8 File Offset: 0x001256E8
		string IConfigMapPath.MapPath(string siteID, string path)
		{
			return this.MapPathWorker(siteID, VirtualPath.Create(path));
		}

		// Token: 0x06005443 RID: 21571 RVA: 0x001274F8 File Offset: 0x001256F8
		string IConfigMapPath.GetAppPathForPath(string siteID, string path)
		{
			VirtualPath appPathForPathWorker = this.GetAppPathForPathWorker(siteID, VirtualPath.Create(path));
			return appPathForPathWorker.VirtualPathString;
		}

		// Token: 0x06005444 RID: 21572 RVA: 0x00127519 File Offset: 0x00125719
		VirtualPath IConfigMapPath2.GetAppPathForPath(string siteID, VirtualPath path)
		{
			return this.GetAppPathForPathWorker(siteID, path);
		}

		// Token: 0x06005445 RID: 21573 RVA: 0x00127524 File Offset: 0x00125724
		private VirtualPath GetAppPathForPathWorker(string siteID, VirtualPath path)
		{
			uint num = 0U;
			if (!uint.TryParse(siteID, out num))
			{
				return VirtualPath.RootVirtualPath;
			}
			IntPtr zero = IntPtr.Zero;
			int num2 = 0;
			string text;
			try
			{
				text = ((this._nativeConfig.MgdGetAppPathForPath(num, path.VirtualPathString, out zero, out num2) == 0 && num2 > 0) ? StringUtil.StringFromWCharPtr(zero, num2) : null);
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero);
				}
			}
			if (text == null)
			{
				return VirtualPath.RootVirtualPath;
			}
			return VirtualPath.Create(text);
		}

		// Token: 0x06005446 RID: 21574 RVA: 0x001275AC File Offset: 0x001257AC
		private string MapPathCaching(string siteID, VirtualPath path)
		{
			string text = this._nativeConfig.MapPathDirect(((IServerConfig)this).GetSiteNameFromSiteID(siteID), path);
			if (text != null && text.Length == 2 && text[1] == ':')
			{
				text += "\\";
			}
			if (HttpRuntime.IsMapPathRelaxed)
			{
				text = HttpRuntime.GetRelaxedMapPathResult(text);
			}
			if (FileUtil.IsSuspiciousPhysicalPath(text))
			{
				if (!HttpRuntime.IsMapPathRelaxed)
				{
					throw new HttpException(SR.GetString("Cannot_map_path", new object[] { path }));
				}
				text = HttpRuntime.GetRelaxedMapPathResult(null);
			}
			return text;
		}

		// Token: 0x04002C40 RID: 11328
		private static object s_initLock = new object();

		// Token: 0x04002C41 RID: 11329
		private static ExpressServerConfig s_instance;

		// Token: 0x04002C42 RID: 11330
		private NativeConfig _nativeConfig;

		// Token: 0x04002C43 RID: 11331
		private string _currentAppSiteName;
	}
}
