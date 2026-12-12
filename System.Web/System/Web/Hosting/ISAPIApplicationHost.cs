using System;
using System.IO;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007BC RID: 1980
	internal class ISAPIApplicationHost : MarshalByRefObject, IApplicationHost
	{
		// Token: 0x06005EF3 RID: 24307 RVA: 0x00147DE8 File Offset: 0x00145FE8
		internal ISAPIApplicationHost(string appIdOrVirtualPath, string physicalPath, bool validatePhysicalPath, IProcessHostSupportFunctions functions, string iisVersion = null)
		{
			this._iisVersion = iisVersion;
			this._functions = functions;
			if (this._functions == null)
			{
				ProcessHost defaultHost = ProcessHost.DefaultHost;
				if (defaultHost != null)
				{
					this._functions = defaultHost.SupportFunctions;
					if (this._functions != null)
					{
						HostingEnvironment.SupportFunctions = this._functions;
					}
				}
			}
			IServerConfig defaultDomainInstance = ServerConfig.GetDefaultDomainInstance(this._iisVersion);
			if (StringUtil.StringStartsWithIgnoreCase(appIdOrVirtualPath, "/LM/W3SVC/"))
			{
				this._appId = appIdOrVirtualPath;
				this._virtualPath = VirtualPath.Create(ISAPIApplicationHost.ExtractVPathFromAppId(this._appId));
				this._siteID = ISAPIApplicationHost.ExtractSiteIdFromAppId(this._appId);
				this._siteName = defaultDomainInstance.GetSiteNameFromSiteID(this._siteID);
			}
			else
			{
				this._virtualPath = VirtualPath.Create(appIdOrVirtualPath);
				this._appId = ISAPIApplicationHost.GetDefaultAppIdFromVPath(this._virtualPath.VirtualPathString);
				this._siteID = "1";
				this._siteName = defaultDomainInstance.GetSiteNameFromSiteID(this._siteID);
			}
			if (physicalPath == null)
			{
				this._physicalPath = defaultDomainInstance.MapPath(this, this._virtualPath);
			}
			else
			{
				this._physicalPath = physicalPath;
			}
			if (validatePhysicalPath && !Directory.Exists(this._physicalPath))
			{
				throw new HttpException(SR.GetString("Invalid_IIS_app", new object[] { appIdOrVirtualPath }));
			}
		}

		// Token: 0x06005EF4 RID: 24308 RVA: 0x00147F1E File Offset: 0x0014611E
		internal ISAPIApplicationHost(string appIdOrVirtualPath, string physicalPath, bool validatePhysicalPath)
			: this(appIdOrVirtualPath, physicalPath, validatePhysicalPath, null, null)
		{
		}

		// Token: 0x06005EF5 RID: 24309 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06005EF6 RID: 24310 RVA: 0x00147F2B File Offset: 0x0014612B
		string IApplicationHost.GetVirtualPath()
		{
			return this._virtualPath.VirtualPathString;
		}

		// Token: 0x06005EF7 RID: 24311 RVA: 0x00147F38 File Offset: 0x00146138
		string IApplicationHost.GetPhysicalPath()
		{
			return this._physicalPath;
		}

		// Token: 0x06005EF8 RID: 24312 RVA: 0x00147F40 File Offset: 0x00146140
		IConfigMapPathFactory IApplicationHost.GetConfigMapPathFactory()
		{
			return new ISAPIConfigMapPathFactory();
		}

		// Token: 0x06005EF9 RID: 24313 RVA: 0x00147F48 File Offset: 0x00146148
		IntPtr IApplicationHost.GetConfigToken()
		{
			if (this._functions != null)
			{
				return this._functions.GetConfigToken(this._appId);
			}
			IntPtr intPtr = IntPtr.Zero;
			IServerConfig defaultDomainInstance = ServerConfig.GetDefaultDomainInstance(this._iisVersion);
			string text;
			string text2;
			bool uncUser = defaultDomainInstance.GetUncUser(this, this._virtualPath, out text, out text2);
			if (uncUser)
			{
				try
				{
					string text3;
					intPtr = IdentitySection.CreateUserToken(text, text2, out text3);
				}
				catch
				{
				}
			}
			return intPtr;
		}

		// Token: 0x06005EFA RID: 24314 RVA: 0x00147FB8 File Offset: 0x001461B8
		string IApplicationHost.GetSiteName()
		{
			return this._siteName;
		}

		// Token: 0x06005EFB RID: 24315 RVA: 0x00147FC0 File Offset: 0x001461C0
		string IApplicationHost.GetSiteID()
		{
			return this._siteID;
		}

		// Token: 0x06005EFC RID: 24316 RVA: 0x00006164 File Offset: 0x00004364
		void IApplicationHost.MessageReceived()
		{
		}

		// Token: 0x17001B62 RID: 7010
		// (get) Token: 0x06005EFD RID: 24317 RVA: 0x00147FC8 File Offset: 0x001461C8
		internal string AppId
		{
			get
			{
				return this._appId;
			}
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x00147FD0 File Offset: 0x001461D0
		private static string ExtractVPathFromAppId(string id)
		{
			int num = 0;
			for (int i = 1; i < 5; i++)
			{
				num = id.IndexOf('/', num + 1);
				if (num < 0)
				{
					break;
				}
			}
			if (num < 0)
			{
				return "/";
			}
			return id.Substring(num);
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x0014800C File Offset: 0x0014620C
		private static string GetDefaultAppIdFromVPath(string virtualPath)
		{
			if (virtualPath.Length == 1 && virtualPath[0] == '/')
			{
				return "/LM/W3SVC/1/ROOT";
			}
			return "/LM/W3SVC/1/ROOT" + virtualPath;
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x00148034 File Offset: 0x00146234
		private static string ExtractSiteIdFromAppId(string id)
		{
			int length = "/LM/W3SVC/".Length;
			int num = id.IndexOf('/', length);
			if (num <= 0)
			{
				return "1";
			}
			return id.Substring(length, num - length);
		}

		// Token: 0x17001B63 RID: 7011
		// (get) Token: 0x06005F01 RID: 24321 RVA: 0x0014806A File Offset: 0x0014626A
		internal IProcessHostSupportFunctions SupportFunctions
		{
			get
			{
				return this._functions;
			}
		}

		// Token: 0x06005F02 RID: 24322 RVA: 0x00148074 File Offset: 0x00146274
		internal string ResolveRootWebConfigPath()
		{
			string text = null;
			if (this._functions != null)
			{
				text = this._functions.GetRootWebConfigFilename();
			}
			return text;
		}

		// Token: 0x04003183 RID: 12675
		private string _appId;

		// Token: 0x04003184 RID: 12676
		private string _siteID;

		// Token: 0x04003185 RID: 12677
		private string _siteName;

		// Token: 0x04003186 RID: 12678
		private VirtualPath _virtualPath;

		// Token: 0x04003187 RID: 12679
		private string _physicalPath;

		// Token: 0x04003188 RID: 12680
		private IProcessHostSupportFunctions _functions;

		// Token: 0x04003189 RID: 12681
		private string _iisVersion;

		// Token: 0x0400318A RID: 12682
		private const int MAX_PATH = 260;

		// Token: 0x0400318B RID: 12683
		private const string LMW3SVC_PREFIX = "/LM/W3SVC/";

		// Token: 0x0400318C RID: 12684
		private const string DEFAULT_SITEID = "1";

		// Token: 0x0400318D RID: 12685
		private const string DEFAULT_APPID_PREFIX = "/LM/W3SVC/1/ROOT";
	}
}
