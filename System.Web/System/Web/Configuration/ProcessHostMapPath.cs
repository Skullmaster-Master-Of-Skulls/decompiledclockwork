using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.Caching;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000729 RID: 1833
	internal sealed class ProcessHostMapPath : IConfigMapPath, IConfigMapPath2
	{
		// Token: 0x0600584E RID: 22606 RVA: 0x00134D40 File Offset: 0x00132F40
		static ProcessHostMapPath()
		{
			HttpRuntime.ForceStaticInit();
		}

		// Token: 0x0600584F RID: 22607 RVA: 0x00134D48 File Offset: 0x00132F48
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
		}

		// Token: 0x06005850 RID: 22608 RVA: 0x001273B8 File Offset: 0x001255B8
		string IConfigMapPath.GetMachineConfigFilename()
		{
			return HttpConfigurationSystem.MachineConfigurationFilePath;
		}

		// Token: 0x06005851 RID: 22609 RVA: 0x00134D9C File Offset: 0x00132F9C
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

		// Token: 0x06005852 RID: 22610 RVA: 0x00134DCE File Offset: 0x00132FCE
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

		// Token: 0x06005853 RID: 22611 RVA: 0x00134DEB File Offset: 0x00132FEB
		void IConfigMapPath.GetPathConfigFilename(string siteID, string path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, VirtualPath.Create(path), out directory, out baseName);
		}

		// Token: 0x06005854 RID: 22612 RVA: 0x00134DFD File Offset: 0x00132FFD
		void IConfigMapPath2.GetPathConfigFilename(string siteID, VirtualPath path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, path, out directory, out baseName);
		}

		// Token: 0x06005855 RID: 22613 RVA: 0x00134E0A File Offset: 0x0013300A
		void IConfigMapPath.GetDefaultSiteNameAndID(out string siteName, out string siteID)
		{
			siteID = "1";
			siteName = ProcessHostConfigUtils.GetSiteNameFromId(1U);
		}

		// Token: 0x06005856 RID: 22614 RVA: 0x00134E1C File Offset: 0x0013301C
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
				uint num2 = UnsafeIISMethods.MgdResolveSiteName(IntPtr.Zero, siteArgument);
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

		// Token: 0x06005857 RID: 22615 RVA: 0x00134EC1 File Offset: 0x001330C1
		private string MapPathWorker(string siteID, VirtualPath path)
		{
			return this.MapPathCaching(siteID, path);
		}

		// Token: 0x06005858 RID: 22616 RVA: 0x00134ECB File Offset: 0x001330CB
		string IConfigMapPath2.MapPath(string siteID, VirtualPath path)
		{
			return this.MapPathWorker(siteID, path);
		}

		// Token: 0x06005859 RID: 22617 RVA: 0x00134ED5 File Offset: 0x001330D5
		string IConfigMapPath.MapPath(string siteID, string path)
		{
			return this.MapPathWorker(siteID, VirtualPath.Create(path));
		}

		// Token: 0x0600585A RID: 22618 RVA: 0x00134EE4 File Offset: 0x001330E4
		string IConfigMapPath.GetAppPathForPath(string siteID, string path)
		{
			VirtualPath appPathForPathWorker = this.GetAppPathForPathWorker(siteID, VirtualPath.Create(path));
			return appPathForPathWorker.VirtualPathString;
		}

		// Token: 0x0600585B RID: 22619 RVA: 0x00134F05 File Offset: 0x00133105
		VirtualPath IConfigMapPath2.GetAppPathForPath(string siteID, VirtualPath path)
		{
			return this.GetAppPathForPathWorker(siteID, path);
		}

		// Token: 0x0600585C RID: 22620 RVA: 0x00134F10 File Offset: 0x00133110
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
				text = ((UnsafeIISMethods.MgdGetAppPathForPath(IntPtr.Zero, num, path.VirtualPathString, out zero, out num2) == 0 && num2 > 0) ? StringUtil.StringFromWCharPtr(zero, num2) : null);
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

		// Token: 0x0600585D RID: 22621 RVA: 0x00134F98 File Offset: 0x00133198
		private string MapPathCaching(string siteID, VirtualPath path)
		{
			bool doNotCacheUrlMetadata = CachedPathData.DoNotCacheUrlMetadata;
			TimeSpan urlMetadataSlidingExpiration = CachedPathData.UrlMetadataSlidingExpiration;
			MapPathCacheInfo mapPathCacheInfo;
			if (doNotCacheUrlMetadata)
			{
				mapPathCacheInfo = new MapPathCacheInfo();
			}
			else
			{
				string text = "f" + siteID + path.VirtualPathString;
				mapPathCacheInfo = (MapPathCacheInfo)HttpRuntime.Cache.InternalCache.Get(text);
				if (mapPathCacheInfo == null)
				{
					mapPathCacheInfo = new MapPathCacheInfo();
					object obj = HttpRuntime.Cache.InternalCache.Add(text, mapPathCacheInfo, new CacheInsertOptions
					{
						SlidingExpiration = urlMetadataSlidingExpiration
					});
					if (obj != null)
					{
						mapPathCacheInfo = obj as MapPathCacheInfo;
					}
				}
			}
			if (!mapPathCacheInfo.Evaluated)
			{
				MapPathCacheInfo mapPathCacheInfo2 = mapPathCacheInfo;
				lock (mapPathCacheInfo2)
				{
					if (!mapPathCacheInfo.Evaluated && HttpRuntime.IsMapPathRelaxed && path.VirtualPathString.Length > 1)
					{
						VirtualPath virtualPath = path.Parent;
						if (virtualPath != null)
						{
							string virtualPathString = virtualPath.VirtualPathString;
							if (virtualPathString.Length > 1 && StringUtil.StringEndsWith(virtualPathString, '/'))
							{
								virtualPath = VirtualPath.Create(virtualPathString.Substring(0, virtualPathString.Length - 1));
							}
							try
							{
								string text2 = this.MapPathCaching(siteID, virtualPath);
								if (text2 == HttpRuntime.GetRelaxedMapPathResult(null))
								{
									mapPathCacheInfo.MapPathResult = text2;
									mapPathCacheInfo.Evaluated = true;
								}
							}
							catch
							{
								mapPathCacheInfo.MapPathResult = HttpRuntime.GetRelaxedMapPathResult(null);
								mapPathCacheInfo.Evaluated = true;
							}
						}
					}
					if (!mapPathCacheInfo.Evaluated)
					{
						try
						{
							string text3 = null;
							uint num;
							if (uint.TryParse(siteID, out num))
							{
								string siteNameFromId = ProcessHostConfigUtils.GetSiteNameFromId(num);
								text3 = ProcessHostConfigUtils.MapPathActual(siteNameFromId, path);
							}
							if (text3 != null && text3.Length == 2 && text3[1] == ':')
							{
								text3 += "\\";
							}
							if (HttpRuntime.IsMapPathRelaxed)
							{
								text3 = HttpRuntime.GetRelaxedMapPathResult(text3);
							}
							if (FileUtil.IsSuspiciousPhysicalPath(text3))
							{
								if (!HttpRuntime.IsMapPathRelaxed)
								{
									throw new HttpException(SR.GetString("Cannot_map_path", new object[] { path }));
								}
								text3 = HttpRuntime.GetRelaxedMapPathResult(null);
							}
							mapPathCacheInfo.MapPathResult = text3;
						}
						catch (Exception ex)
						{
							if (!HttpRuntime.IsMapPathRelaxed)
							{
								mapPathCacheInfo.CachedException = ex;
								mapPathCacheInfo.Evaluated = true;
								throw;
							}
							mapPathCacheInfo.MapPathResult = HttpRuntime.GetRelaxedMapPathResult(null);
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

		// Token: 0x0600585E RID: 22622 RVA: 0x00135230 File Offset: 0x00133430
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

		// Token: 0x04002EEF RID: 12015
		private IProcessHostSupportFunctions _functions;

		// Token: 0x04002EF0 RID: 12016
		internal static string _DefaultPhysicalPathOnMapPathFailure;
	}
}
