using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.DirectoryServices;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web.Services.Diagnostics;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000BB RID: 187
	internal class DynamicVirtualDiscoSearcher : DynamicDiscoSearcher
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x000356FC File Offset: 0x000338FC
		internal DynamicVirtualDiscoSearcher(string startDir, string[] excludedUrls, string rootUrl)
			: base(excludedUrls)
		{
			this.origUrl = rootUrl;
			this.entryPathPrefix = this.GetWebServerForUrl(rootUrl) + "/ROOT";
			this.startDir = startDir;
			string text = new Uri(rootUrl).LocalPath;
			if (text.Equals("/"))
			{
				text = "";
			}
			this.rootPathAsdi = this.entryPathPrefix + text;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0003577C File Offset: 0x0003397C
		internal override void Search(string fileToSkipAtBegin)
		{
			this.SearchInit(fileToSkipAtBegin);
			base.ScanDirectory(this.rootPathAsdi);
			this.CleanupCache();
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00035798 File Offset: 0x00033998
		protected override void SearchSubDirectories(string nameAdsiDir)
		{
			bool traceVerbose = CompModSwitches.DynamicDiscoverySearcher.TraceVerbose;
			DirectoryEntry directoryEntry = (DirectoryEntry)this.Adsi[nameAdsiDir];
			if (directoryEntry == null)
			{
				if (!DirectoryEntry.Exists(nameAdsiDir))
				{
					return;
				}
				directoryEntry = new DirectoryEntry(nameAdsiDir);
				this.Adsi[nameAdsiDir] = directoryEntry;
			}
			foreach (object obj in directoryEntry.Children)
			{
				DirectoryEntry directoryEntry2 = (DirectoryEntry)obj;
				DirectoryEntry directoryEntry3 = (DirectoryEntry)this.Adsi[directoryEntry2.Path];
				if (directoryEntry3 == null)
				{
					directoryEntry3 = directoryEntry2;
					this.Adsi[directoryEntry2.Path] = directoryEntry2;
				}
				else
				{
					directoryEntry2.Dispose();
				}
				DynamicVirtualDiscoSearcher.AppSettings appSettings = this.GetAppSettings(directoryEntry3);
				if (appSettings != null)
				{
					base.ScanDirectory(directoryEntry3.Path);
				}
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0003587C File Offset: 0x00033A7C
		protected override DirectoryInfo GetPhysicalDir(string dir)
		{
			DirectoryEntry directoryEntry = (DirectoryEntry)this.Adsi[dir];
			if (directoryEntry == null)
			{
				if (!DirectoryEntry.Exists(dir))
				{
					return null;
				}
				directoryEntry = new DirectoryEntry(dir);
				this.Adsi[dir] = directoryEntry;
			}
			try
			{
				DynamicVirtualDiscoSearcher.AppSettings appSettings = this.GetAppSettings(directoryEntry);
				if (appSettings == null)
				{
					return null;
				}
				DirectoryInfo directoryInfo;
				if (appSettings.VPath == null)
				{
					if (!dir.StartsWith(this.rootPathAsdi, StringComparison.Ordinal))
					{
						throw new ArgumentException(Res.GetString("WebVirtualDisoRoot", new object[] { dir, this.rootPathAsdi }), "dir");
					}
					string text = dir.Substring(this.rootPathAsdi.Length);
					text = text.Replace('/', '\\');
					directoryInfo = new DirectoryInfo(this.startDir + text);
				}
				else
				{
					directoryInfo = new DirectoryInfo(appSettings.VPath);
				}
				if (directoryInfo.Exists)
				{
					return directoryInfo;
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				bool traceVerbose = CompModSwitches.DynamicDiscoverySearcher.TraceVerbose;
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "GetPhysicalDir", ex);
				}
				return null;
			}
			return null;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x000359B8 File Offset: 0x00033BB8
		private string GetWebServerForUrl(string url)
		{
			Uri uri = new Uri(url);
			DirectoryEntry directoryEntry = new DirectoryEntry("IIS://" + uri.Host + "/W3SVC");
			foreach (object obj in directoryEntry.Children)
			{
				DirectoryEntry directoryEntry2 = (DirectoryEntry)obj;
				DirectoryEntry directoryEntry3 = (DirectoryEntry)this.Adsi[directoryEntry2.Path];
				if (directoryEntry3 == null)
				{
					directoryEntry3 = directoryEntry2;
					this.Adsi[directoryEntry2.Path] = directoryEntry2;
				}
				else
				{
					directoryEntry2.Dispose();
				}
				DynamicVirtualDiscoSearcher.AppSettings appSettings = this.GetAppSettings(directoryEntry3);
				if (appSettings != null && appSettings.Bindings != null)
				{
					foreach (string text in appSettings.Bindings)
					{
						bool traceVerbose = CompModSwitches.DynamicDiscoverySearcher.TraceVerbose;
						string[] array = text.Split(new char[] { ':' });
						string text2 = array[0];
						string text3 = array[1];
						string text4 = array[2];
						if (Convert.ToInt32(text3, CultureInfo.InvariantCulture) == uri.Port)
						{
							if (uri.HostNameType == UriHostNameType.Dns)
							{
								if (text4.Length == 0 || string.Compare(text4, uri.Host, StringComparison.OrdinalIgnoreCase) == 0)
								{
									return directoryEntry3.Path;
								}
							}
							else if (text2.Length == 0 || string.Compare(text2, uri.Host, StringComparison.OrdinalIgnoreCase) == 0)
							{
								return directoryEntry3.Path;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00035B5C File Offset: 0x00033D5C
		protected override string MakeResultPath(string dirName, string fileName)
		{
			return this.origUrl + dirName.Substring(this.rootPathAsdi.Length, dirName.Length - this.rootPathAsdi.Length) + "/" + fileName;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00035B9F File Offset: 0x00033D9F
		protected override string MakeAbsExcludedPath(string pathRelativ)
		{
			return this.rootPathAsdi + "/" + pathRelativ.Replace('\\', '/');
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0002DE54 File Offset: 0x0002C054
		protected override bool IsVirtualSearch
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00035BBC File Offset: 0x00033DBC
		private DynamicVirtualDiscoSearcher.AppSettings GetAppSettings(DirectoryEntry entry)
		{
			string path = entry.Path;
			DynamicVirtualDiscoSearcher.AppSettings appSettings = null;
			object obj = this.webApps[path];
			if (obj == null)
			{
				Hashtable hashtable = this.webApps;
				lock (hashtable)
				{
					if (this.webApps[path] == null)
					{
						appSettings = new DynamicVirtualDiscoSearcher.AppSettings(entry);
						this.webApps[path] = appSettings;
					}
					goto IL_0063;
				}
			}
			appSettings = (DynamicVirtualDiscoSearcher.AppSettings)obj;
			IL_0063:
			if (!appSettings.AccessRead)
			{
				return null;
			}
			return appSettings;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00035C48 File Offset: 0x00033E48
		private void CleanupCache()
		{
			foreach (object obj in this.Adsi)
			{
				((DirectoryEntry)((DictionaryEntry)obj).Value).Dispose();
			}
			this.rootPathAsdi = null;
			this.entryPathPrefix = null;
			this.startDir = null;
			this.Adsi = null;
			this.webApps = null;
		}

		// Token: 0x04000498 RID: 1176
		private string rootPathAsdi;

		// Token: 0x04000499 RID: 1177
		private string entryPathPrefix;

		// Token: 0x0400049A RID: 1178
		private string startDir;

		// Token: 0x0400049B RID: 1179
		private Hashtable webApps = new Hashtable();

		// Token: 0x0400049C RID: 1180
		private Hashtable Adsi = new Hashtable();

		// Token: 0x02000147 RID: 327
		private class AppSettings
		{
			// Token: 0x06000A63 RID: 2659 RVA: 0x00045D24 File Offset: 0x00043F24
			internal AppSettings(DirectoryEntry entry)
			{
				string schemaClassName = entry.SchemaClassName;
				this.AccessRead = true;
				if (schemaClassName == "IIsWebVirtualDir" || schemaClassName == "IIsWebDirectory")
				{
					if (!(bool)entry.Properties["AccessRead"][0])
					{
						this.AccessRead = false;
						return;
					}
					if (schemaClassName == "IIsWebVirtualDir")
					{
						this.VPath = (string)entry.Properties["Path"][0];
						return;
					}
				}
				else
				{
					if (schemaClassName == "IIsWebServer")
					{
						this.Bindings = new string[entry.Properties["ServerBindings"].Count];
						for (int i = 0; i < this.Bindings.Length; i++)
						{
							this.Bindings[i] = (string)entry.Properties["ServerBindings"][i];
						}
						return;
					}
					this.AccessRead = false;
				}
			}

			// Token: 0x04000655 RID: 1621
			internal readonly bool AccessRead;

			// Token: 0x04000656 RID: 1622
			internal readonly string[] Bindings;

			// Token: 0x04000657 RID: 1623
			internal readonly string VPath;
		}
	}
}
