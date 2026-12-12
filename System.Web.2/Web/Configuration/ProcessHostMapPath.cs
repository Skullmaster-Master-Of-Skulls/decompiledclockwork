using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.Caching;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000221 RID: 545
	internal sealed class ProcessHostMapPath : IConfigMapPath, IConfigMapPath2
	{
		// Token: 0x06001D37 RID: 7479 RVA: 0x00084DD4 File Offset: 0x00083DD4
		static ProcessHostMapPath()
		{
			HttpRuntime.ForceStaticInit();
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00084DDC File Offset: 0x00083DDC
		internal ProcessHostMapPath(IProcessHostSupportFunctions functions)
		{
			if (functions == null)
			{
				ProcessHostConfigUtils.InitStandaloneConfig();
			}
			if (functions != null)
			{
				this._functions = Misc.CreateLocalSupportFunctions(functions);
			}
			if (this._functions != null)
			{
				IntPtr nativeConfigurationSystem = this._functions.GetNativeConfigurationSystem();
				if (IntPtr.Zero != nativeConfigurationSystem)
				{
					UnsafeIISMethods.MgdSetNativeConfiguration(nativeConfigurationSystem);
				}
			}
			this._mapPathCacheLock = new object();
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00084E39 File Offset: 0x00083E39
		string IConfigMapPath.GetMachineConfigFilename()
		{
			return HttpConfigurationSystem.MachineConfigurationFilePath;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00084E40 File Offset: 0x00083E40
		string IConfigMapPath.GetRootWebConfigFilename()
		{
			string text = null;
			if (this._functions != null)
			{
				text = this._functions.GetRootWebConfigFilename();
			}
			if (string.IsNullOrEmpty(text))
			{
				text = HttpConfigurationSystem.RootWebConfigurationFilePath;
			}
			return text;
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x00084E72 File Offset: 0x00083E72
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

		// Token: 0x06001D3C RID: 7484 RVA: 0x00084E8F File Offset: 0x00083E8F
		void IConfigMapPath.GetPathConfigFilename(string siteID, string path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, VirtualPath.Create(path), out directory, out baseName);
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00084EA1 File Offset: 0x00083EA1
		void IConfigMapPath2.GetPathConfigFilename(string siteID, VirtualPath path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, path, out directory, out baseName);
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00084EAE File Offset: 0x00083EAE
		void IConfigMapPath.GetDefaultSiteNameAndID(out string siteName, out string siteID)
		{
			siteID = "1";
			siteName = ProcessHostConfigUtils.GetSiteNameFromId(1U);
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x00084EC0 File Offset: 0x00083EC0
		void IConfigMapPath.ResolveSiteArgument(string siteArgument, out string siteName, out string siteID)
		{
			if (string.IsNullOrEmpty(siteArgument) || StringUtil.EqualsIgnoreCase(siteArgument, "1") || StringUtil.EqualsIgnoreCase(siteArgument, ProcessHostConfigUtils.GetSiteNameFromId(1U)))
			{
				siteName = ProcessHostConfigUtils.GetSiteNameFromId(1U);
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
					text = ProcessHostConfigUtils.GetSiteNameFromId(num);
				}
			}
			else
			{
				uint num2 = UnsafeIISMethods.MgdResolveSiteName(siteArgument);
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

		// Token: 0x06001D40 RID: 7488 RVA: 0x00084F60 File Offset: 0x00083F60
		private string MapPathWorker(string siteID, VirtualPath path)
		{
			return this.MapPathCaching(siteID, path);
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00084F6A File Offset: 0x00083F6A
		string IConfigMapPath2.MapPath(string siteID, VirtualPath path)
		{
			return this.MapPathWorker(siteID, path);
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00084F74 File Offset: 0x00083F74
		string IConfigMapPath.MapPath(string siteID, string path)
		{
			return this.MapPathWorker(siteID, VirtualPath.Create(path));
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x00084F84 File Offset: 0x00083F84
		string IConfigMapPath.GetAppPathForPath(string siteID, string path)
		{
			VirtualPath appPathForPathWorker = this.GetAppPathForPathWorker(siteID, VirtualPath.Create(path));
			return appPathForPathWorker.VirtualPathString;
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00084FA5 File Offset: 0x00083FA5
		VirtualPath IConfigMapPath2.GetAppPathForPath(string siteID, VirtualPath path)
		{
			return this.GetAppPathForPathWorker(siteID, path);
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00084FB0 File Offset: 0x00083FB0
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
				text = ((UnsafeIISMethods.MgdGetAppPathForPath(num, path.VirtualPathString, out zero, out num2) == 0 && num2 > 0) ? StringUtil.StringFromWCharPtr(zero, num2) : null);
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

		// Token: 0x06001D46 RID: 7494 RVA: 0x00085034 File Offset: 0x00084034
		private string MapPathCaching(string siteID, VirtualPath path)
		{
			string text = "f" + siteID + path.VirtualPathString;
			MapPathCacheInfo mapPathCacheInfo = (MapPathCacheInfo)HttpRuntime.CacheInternal.Get(text);
			if (mapPathCacheInfo == null)
			{
				lock (this._mapPathCacheLock)
				{
					mapPathCacheInfo = (MapPathCacheInfo)HttpRuntime.CacheInternal.Get(text);
					if (mapPathCacheInfo == null)
					{
						mapPathCacheInfo = new MapPathCacheInfo();
						HttpRuntime.CacheInternal.UtcInsert(text, mapPathCacheInfo, null, DateTime.UtcNow.AddMinutes(10.0), Cache.NoSlidingExpiration);
					}
				}
			}
			if (!mapPathCacheInfo.Evaluated)
			{
				lock (mapPathCacheInfo)
				{
					if (!mapPathCacheInfo.Evaluated)
					{
						try
						{
							string text2 = null;
							uint num;
							if (uint.TryParse(siteID, out num))
							{
								string siteNameFromId = ProcessHostConfigUtils.GetSiteNameFromId(num);
								text2 = ProcessHostConfigUtils.MapPathActual(siteNameFromId, path);
							}
							if (text2 != null && text2.Length == 2 && text2[1] == ':')
							{
								text2 += "\\";
							}
							if (FileUtil.IsSuspiciousPhysicalPath(text2))
							{
								throw new HttpException(SR.GetString("Cannot_map_path", new object[] { path }));
							}
							mapPathCacheInfo.MapPathResult = text2;
						}
						catch (Exception ex)
						{
							mapPathCacheInfo.CachedException = ex;
							mapPathCacheInfo.Evaluated = true;
							throw;
						}
						mapPathCacheInfo.Evaluated = true;
					}
				}
			}
			if (mapPathCacheInfo.CachedException != null)
			{
				throw mapPathCacheInfo.CachedException;
			}
			return this.MatchResult(path, mapPathCacheInfo.MapPathResult);
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000851BC File Offset: 0x000841BC
		private string MatchResult(VirtualPath path, string result)
		{
			if (string.IsNullOrEmpty(result))
			{
				return result;
			}
			result = result.Replace('/', '\\');
			if (path.HasTrailingSlash)
			{
				if (!UrlPath.PathEndsWithExtraSlash(result))
				{
					result += "\\";
				}
			}
			else if (UrlPath.PathEndsWithExtraSlash(result))
			{
				result = result.Substring(0, result.Length - 1);
			}
			return result;
		}

		// Token: 0x0400194A RID: 6474
		private IProcessHostSupportFunctions _functions;

		// Token: 0x0400194B RID: 6475
		private object _mapPathCacheLock;
	}
}
