using System;
using System.Collections;
using System.Text;
using System.Web.Caching;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000717 RID: 1815
	internal class MetabaseServerConfig : IServerConfig, IConfigMapPath, IConfigMapPath2
	{
		// Token: 0x06005760 RID: 22368 RVA: 0x00132200 File Offset: 0x00130400
		internal static IServerConfig GetInstance()
		{
			if (MetabaseServerConfig.s_instance == null)
			{
				object obj = MetabaseServerConfig.s_initLock;
				lock (obj)
				{
					if (MetabaseServerConfig.s_instance == null)
					{
						MetabaseServerConfig.s_instance = new MetabaseServerConfig();
					}
				}
			}
			return MetabaseServerConfig.s_instance;
		}

		// Token: 0x06005761 RID: 22369 RVA: 0x00132258 File Offset: 0x00130458
		private MetabaseServerConfig()
		{
			HttpRuntime.ForceStaticInit();
			bool flag = this.MBGetSiteNameFromSiteID("1", out this._defaultSiteName);
			this._siteIdForCurrentApplication = HostingEnvironment.SiteID;
			if (this._siteIdForCurrentApplication == null)
			{
				this._siteIdForCurrentApplication = "1";
			}
		}

		// Token: 0x06005762 RID: 22370 RVA: 0x001322A0 File Offset: 0x001304A0
		string IServerConfig.GetSiteNameFromSiteID(string siteID)
		{
			if (StringUtil.EqualsIgnoreCase(siteID, "1"))
			{
				return this._defaultSiteName;
			}
			string text;
			bool flag = this.MBGetSiteNameFromSiteID(siteID, out text);
			return text;
		}

		// Token: 0x06005763 RID: 22371 RVA: 0x001322CC File Offset: 0x001304CC
		string IServerConfig.MapPath(IApplicationHost appHost, VirtualPath path)
		{
			string text = ((appHost == null) ? this._siteIdForCurrentApplication : appHost.GetSiteID());
			return this.MapPathCaching(text, path);
		}

		// Token: 0x06005764 RID: 22372 RVA: 0x001322F4 File Offset: 0x001304F4
		string[] IServerConfig.GetVirtualSubdirs(VirtualPath path, bool inApp)
		{
			string aboPath = this.GetAboPath(this._siteIdForCurrentApplication, path.VirtualPathString);
			return this.MBGetVirtualSubdirs(aboPath, inApp);
		}

		// Token: 0x06005765 RID: 22373 RVA: 0x0013231C File Offset: 0x0013051C
		bool IServerConfig.GetUncUser(IApplicationHost appHost, VirtualPath path, out string username, out string password)
		{
			string aboPath = this.GetAboPath(appHost.GetSiteID(), path.VirtualPathString);
			return this.MBGetUncUser(aboPath, out username, out password);
		}

		// Token: 0x06005766 RID: 22374 RVA: 0x00132346 File Offset: 0x00130546
		long IServerConfig.GetW3WPMemoryLimitInKB()
		{
			return (long)this.MBGetW3WPMemoryLimitInKB();
		}

		// Token: 0x06005767 RID: 22375 RVA: 0x001273B8 File Offset: 0x001255B8
		string IConfigMapPath.GetMachineConfigFilename()
		{
			return HttpConfigurationSystem.MachineConfigurationFilePath;
		}

		// Token: 0x06005768 RID: 22376 RVA: 0x001273BF File Offset: 0x001255BF
		string IConfigMapPath.GetRootWebConfigFilename()
		{
			return HttpConfigurationSystem.RootWebConfigurationFilePath;
		}

		// Token: 0x06005769 RID: 22377 RVA: 0x0013234F File Offset: 0x0013054F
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

		// Token: 0x0600576A RID: 22378 RVA: 0x0013236C File Offset: 0x0013056C
		void IConfigMapPath.GetPathConfigFilename(string siteID, string path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, VirtualPath.Create(path), out directory, out baseName);
		}

		// Token: 0x0600576B RID: 22379 RVA: 0x0013237E File Offset: 0x0013057E
		void IConfigMapPath2.GetPathConfigFilename(string siteID, VirtualPath path, out string directory, out string baseName)
		{
			this.GetPathConfigFilenameWorker(siteID, path, out directory, out baseName);
		}

		// Token: 0x0600576C RID: 22380 RVA: 0x0013238B File Offset: 0x0013058B
		void IConfigMapPath.GetDefaultSiteNameAndID(out string siteName, out string siteID)
		{
			siteName = this._defaultSiteName;
			siteID = "1";
		}

		// Token: 0x0600576D RID: 22381 RVA: 0x0013239C File Offset: 0x0013059C
		void IConfigMapPath.ResolveSiteArgument(string siteArgument, out string siteName, out string siteID)
		{
			if (string.IsNullOrEmpty(siteArgument) || StringUtil.EqualsIgnoreCase(siteArgument, "1") || StringUtil.EqualsIgnoreCase(siteArgument, this._defaultSiteName))
			{
				siteName = this._defaultSiteName;
				siteID = "1";
				return;
			}
			siteName = string.Empty;
			siteID = string.Empty;
			bool flag = false;
			if (IISMapPath.IsSiteId(siteArgument))
			{
				flag = this.MBGetSiteNameFromSiteID(siteArgument, out siteName);
			}
			if (flag)
			{
				siteID = siteArgument;
				return;
			}
			flag = this.MBGetSiteIDFromSiteName(siteArgument, out siteID);
			if (flag)
			{
				siteName = siteArgument;
				return;
			}
			siteName = siteArgument;
			siteID = string.Empty;
		}

		// Token: 0x0600576E RID: 22382 RVA: 0x0013241E File Offset: 0x0013061E
		string IConfigMapPath.MapPath(string siteID, string vpath)
		{
			return this.MapPathCaching(siteID, VirtualPath.Create(vpath));
		}

		// Token: 0x0600576F RID: 22383 RVA: 0x0013242D File Offset: 0x0013062D
		string IConfigMapPath2.MapPath(string siteID, VirtualPath vpath)
		{
			return this.MapPathCaching(siteID, vpath);
		}

		// Token: 0x06005770 RID: 22384 RVA: 0x00132438 File Offset: 0x00130638
		private VirtualPath GetAppPathForPathWorker(string siteID, VirtualPath vpath)
		{
			string aboPath = this.GetAboPath(siteID, vpath.VirtualPathString);
			string text = this.MBGetAppPath(aboPath);
			if (text == null)
			{
				return VirtualPath.RootVirtualPath;
			}
			string rootAppIDFromSiteID = this.GetRootAppIDFromSiteID(siteID);
			if (StringUtil.EqualsIgnoreCase(rootAppIDFromSiteID, text))
			{
				return VirtualPath.RootVirtualPath;
			}
			string text2 = text.Substring(rootAppIDFromSiteID.Length);
			return VirtualPath.CreateAbsolute(text2);
		}

		// Token: 0x06005771 RID: 22385 RVA: 0x00132490 File Offset: 0x00130690
		string IConfigMapPath.GetAppPathForPath(string siteID, string vpath)
		{
			VirtualPath appPathForPathWorker = this.GetAppPathForPathWorker(siteID, VirtualPath.Create(vpath));
			return appPathForPathWorker.VirtualPathString;
		}

		// Token: 0x06005772 RID: 22386 RVA: 0x001324B1 File Offset: 0x001306B1
		VirtualPath IConfigMapPath2.GetAppPathForPath(string siteID, VirtualPath vpath)
		{
			return this.GetAppPathForPathWorker(siteID, vpath);
		}

		// Token: 0x06005773 RID: 22387 RVA: 0x001324BC File Offset: 0x001306BC
		private string MatchResult(VirtualPath path, string result)
		{
			if (string.IsNullOrEmpty(result))
			{
				return result;
			}
			result = result.Replace('/', '\\');
			if (path.HasTrailingSlash)
			{
				if (!UrlPath.PathEndsWithExtraSlash(result) && !UrlPath.PathIsDriveRoot(result))
				{
					result += "\\";
				}
			}
			else if (UrlPath.PathEndsWithExtraSlash(result) && !UrlPath.PathIsDriveRoot(result))
			{
				result = result.Substring(0, result.Length - 1);
			}
			return result;
		}

		// Token: 0x06005774 RID: 22388 RVA: 0x00132528 File Offset: 0x00130728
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
						string text3 = null;
						try
						{
							text3 = this.MapPathActual(siteID, path);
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
						}
						catch (Exception ex)
						{
							if (!HttpRuntime.IsMapPathRelaxed)
							{
								mapPathCacheInfo.CachedException = ex;
								mapPathCacheInfo.Evaluated = true;
								throw;
							}
							text3 = HttpRuntime.GetRelaxedMapPathResult(null);
						}
						if (text3 != null)
						{
							mapPathCacheInfo.MapPathResult = text3;
							mapPathCacheInfo.Evaluated = true;
						}
					}
				}
			}
			if (mapPathCacheInfo.CachedException != null)
			{
				throw mapPathCacheInfo.CachedException;
			}
			return this.MatchResult(path, mapPathCacheInfo.MapPathResult);
		}

		// Token: 0x06005775 RID: 22389 RVA: 0x00132784 File Offset: 0x00130984
		private string MapPathActual(string siteID, VirtualPath path)
		{
			string rootAppIDFromSiteID = this.GetRootAppIDFromSiteID(siteID);
			return this.MBMapPath(rootAppIDFromSiteID, path.VirtualPathString);
		}

		// Token: 0x06005776 RID: 22390 RVA: 0x001327A8 File Offset: 0x001309A8
		private string GetRootAppIDFromSiteID(string siteId)
		{
			return "/LM/W3SVC/" + siteId + "/ROOT";
		}

		// Token: 0x06005777 RID: 22391 RVA: 0x001327BC File Offset: 0x001309BC
		private string GetAboPath(string siteID, string path)
		{
			string rootAppIDFromSiteID = this.GetRootAppIDFromSiteID(siteID);
			return rootAppIDFromSiteID + this.FixupPathSlash(path);
		}

		// Token: 0x06005778 RID: 22392 RVA: 0x001327E0 File Offset: 0x001309E0
		private string FixupPathSlash(string path)
		{
			if (path == null)
			{
				return null;
			}
			int length = path.Length;
			if (length == 0 || path[length - 1] != '/')
			{
				return path;
			}
			return path.Substring(0, length - 1);
		}

		// Token: 0x06005779 RID: 22393 RVA: 0x00132818 File Offset: 0x00130A18
		private bool MBGetSiteNameFromSiteID(string siteID, out string siteName)
		{
			string rootAppIDFromSiteID = this.GetRootAppIDFromSiteID(siteID);
			StringBuilder stringBuilder = new StringBuilder(261);
			int num = UnsafeNativeMethods.IsapiAppHostGetSiteName(rootAppIDFromSiteID, stringBuilder, stringBuilder.Capacity);
			if (num == 1)
			{
				siteName = stringBuilder.ToString();
				return true;
			}
			siteName = string.Empty;
			return false;
		}

		// Token: 0x0600577A RID: 22394 RVA: 0x0013285C File Offset: 0x00130A5C
		private bool MBGetSiteIDFromSiteName(string siteName, out string siteID)
		{
			StringBuilder stringBuilder = new StringBuilder(261);
			int num = UnsafeNativeMethods.IsapiAppHostGetSiteId(siteName, stringBuilder, stringBuilder.Capacity);
			if (num == 1)
			{
				siteID = stringBuilder.ToString();
				return true;
			}
			siteID = string.Empty;
			return false;
		}

		// Token: 0x0600577B RID: 22395 RVA: 0x00132898 File Offset: 0x00130A98
		private string MBMapPath(string appID, string path)
		{
			int num = 261;
			StringBuilder stringBuilder;
			int num2;
			for (;;)
			{
				stringBuilder = new StringBuilder(num);
				num2 = UnsafeNativeMethods.IsapiAppHostMapPath(appID, path, stringBuilder, stringBuilder.Capacity);
				if (num2 != -2)
				{
					break;
				}
				num *= 2;
			}
			if (num2 == -1)
			{
				throw new HostingEnvironmentException(SR.GetString("Cannot_access_mappath_title"), SR.GetString("Cannot_access_mappath_details"));
			}
			string text;
			if (num2 == 1)
			{
				text = stringBuilder.ToString();
			}
			else
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600577C RID: 22396 RVA: 0x001328FC File Offset: 0x00130AFC
		private string[] MBGetVirtualSubdirs(string aboPath, bool inApp)
		{
			StringBuilder stringBuilder = new StringBuilder(261);
			int num = 0;
			ArrayList arrayList = new ArrayList();
			for (;;)
			{
				stringBuilder.Length = 0;
				int num2 = UnsafeNativeMethods.IsapiAppHostGetNextVirtualSubdir(aboPath, inApp, ref num, stringBuilder, stringBuilder.Capacity);
				if (num2 == 0)
				{
					break;
				}
				string text = stringBuilder.ToString();
				arrayList.Add(text);
			}
			string[] array = new string[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x0600577D RID: 22397 RVA: 0x00132960 File Offset: 0x00130B60
		private bool MBGetUncUser(string aboPath, out string username, out string password)
		{
			StringBuilder stringBuilder = new StringBuilder(261);
			StringBuilder stringBuilder2 = new StringBuilder(261);
			int num = UnsafeNativeMethods.IsapiAppHostGetUncUser(aboPath, stringBuilder, stringBuilder.Capacity, stringBuilder2, stringBuilder2.Capacity);
			if (num == 1)
			{
				username = stringBuilder.ToString();
				password = stringBuilder2.ToString();
				return true;
			}
			username = null;
			password = null;
			return false;
		}

		// Token: 0x0600577E RID: 22398 RVA: 0x001329B5 File Offset: 0x00130BB5
		private int MBGetW3WPMemoryLimitInKB()
		{
			return UnsafeNativeMethods.GetW3WPMemoryLimitInKB();
		}

		// Token: 0x0600577F RID: 22399 RVA: 0x001329BC File Offset: 0x00130BBC
		private string MBGetAppPath(string aboPath)
		{
			StringBuilder stringBuilder = new StringBuilder(aboPath.Length + 1);
			int num = UnsafeNativeMethods.IsapiAppHostGetAppPath(aboPath, stringBuilder, stringBuilder.Capacity);
			string text;
			if (num == 1)
			{
				text = stringBuilder.ToString();
			}
			else
			{
				text = null;
			}
			return text;
		}

		// Token: 0x04002E7D RID: 11901
		private const string DEFAULT_SITEID = "1";

		// Token: 0x04002E7E RID: 11902
		private const string DEFAULT_ROOTAPPID = "/LM/W3SVC/1/ROOT";

		// Token: 0x04002E7F RID: 11903
		private const int MAX_PATH = 260;

		// Token: 0x04002E80 RID: 11904
		private const int BUFSIZE = 261;

		// Token: 0x04002E81 RID: 11905
		private const string LMW3SVC_PREFIX = "/LM/W3SVC/";

		// Token: 0x04002E82 RID: 11906
		private const string ROOT_SUFFIX = "/ROOT";

		// Token: 0x04002E83 RID: 11907
		private static MetabaseServerConfig s_instance;

		// Token: 0x04002E84 RID: 11908
		private static object s_initLock = new object();

		// Token: 0x04002E85 RID: 11909
		private string _defaultSiteName;

		// Token: 0x04002E86 RID: 11910
		private string _siteIdForCurrentApplication;
	}
}
