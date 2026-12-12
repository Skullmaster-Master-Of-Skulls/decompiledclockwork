using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x02000282 RID: 642
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class AppManagerAppDomainFactory : IAppManagerAppDomainFactory
	{
		// Token: 0x06002113 RID: 8467 RVA: 0x000912C3 File Offset: 0x000902C3
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public AppManagerAppDomainFactory()
		{
			this._appManager = ApplicationManager.GetApplicationManager();
			this._appManager.Open();
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x000912E4 File Offset: 0x000902E4
		[return: MarshalAs(UnmanagedType.Interface)]
		public object Create(string appId, string appPath)
		{
			object obj;
			try
			{
				if (appPath[0] == '.')
				{
					FileInfo fileInfo = new FileInfo(appPath);
					appPath = fileInfo.FullName;
				}
				if (!StringUtil.StringEndsWith(appPath, '\\'))
				{
					appPath += "\\";
				}
				ISAPIApplicationHost isapiapplicationHost = new ISAPIApplicationHost(appId, appPath, false);
				ISAPIRuntime isapiruntime = (ISAPIRuntime)this._appManager.CreateObjectInternal(appId, typeof(ISAPIRuntime), isapiapplicationHost, false, null);
				isapiruntime.StartProcessing();
				obj = new ObjectHandle(isapiruntime);
			}
			catch (Exception)
			{
				throw;
			}
			return obj;
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x00091370 File Offset: 0x00090370
		public void Stop()
		{
			this._appManager.Close();
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x0009137D File Offset: 0x0009037D
		internal static string ConstructSimpleAppName(string virtPath)
		{
			if (virtPath.Length <= 1)
			{
				return "root";
			}
			return virtPath.Substring(1).ToLower(CultureInfo.InvariantCulture).Replace('/', '_');
		}

		// Token: 0x04001AEF RID: 6895
		private ApplicationManager _appManager;
	}
}
