using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Creates and stops application domains for a Web-application manager. This class cannot be inherited.</summary>
	// Token: 0x0200079F RID: 1951
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class AppManagerAppDomainFactory : IAppManagerAppDomainFactory
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.AppManagerAppDomainFactory" /> class.</summary>
		// Token: 0x06005CAB RID: 23723 RVA: 0x0014054C File Offset: 0x0013E74C
		public AppManagerAppDomainFactory()
		{
			this._appManager = ApplicationManager.GetApplicationManager();
			this._appManager.Open();
		}

		/// <summary>Creates a new application domain for the specified Web application.</summary>
		/// <param name="appId">The unique identifier for the new Web application.</param>
		/// <param name="appPath">The path to the new Web application's files.</param>
		/// <returns>A new application domain for the specified Web application.</returns>
		// Token: 0x06005CAC RID: 23724 RVA: 0x0014056C File Offset: 0x0013E76C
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
			catch (Exception ex)
			{
				throw;
			}
			return obj;
		}

		/// <summary>Stops all application domains associated with this application manager. </summary>
		// Token: 0x06005CAD RID: 23725 RVA: 0x001405F8 File Offset: 0x0013E7F8
		public void Stop()
		{
			this._appManager.Close();
		}

		// Token: 0x06005CAE RID: 23726 RVA: 0x00140605 File Offset: 0x0013E805
		internal static string ConstructSimpleAppName(string virtPath, bool isDevEnvironment)
		{
			if (virtPath.Length > 1)
			{
				return virtPath.Substring(1).ToLower(CultureInfo.InvariantCulture).Replace('/', '_');
			}
			if (!BuildManagerHost.InClientBuildManager && isDevEnvironment)
			{
				return "vs";
			}
			return "root";
		}

		// Token: 0x040030CE RID: 12494
		private ApplicationManager _appManager;
	}
}
