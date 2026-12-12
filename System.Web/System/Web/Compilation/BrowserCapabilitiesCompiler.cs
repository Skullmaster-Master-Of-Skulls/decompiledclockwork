using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Security;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x020007FE RID: 2046
	internal static class BrowserCapabilitiesCompiler
	{
		// Token: 0x17001BBD RID: 7101
		// (get) Token: 0x060061B3 RID: 25011 RVA: 0x00154FD6 File Offset: 0x001531D6
		// (set) Token: 0x060061B4 RID: 25012 RVA: 0x00154FDD File Offset: 0x001531DD
		internal static Assembly AspBrowserCapsFactoryAssembly { get; set; }

		// Token: 0x060061B5 RID: 25013 RVA: 0x00154FE8 File Offset: 0x001531E8
		static BrowserCapabilitiesCompiler()
		{
			Assembly assembly = null;
			string browserCapAssemblyPublicKeyToken = BrowserCapabilitiesCodeGenerator.BrowserCapAssemblyPublicKeyToken;
			if (browserCapAssemblyPublicKeyToken != null)
			{
				try
				{
					string text;
					if (MultiTargetingUtil.IsTargetFramework40OrAbove)
					{
						text = "4.0.0.0";
					}
					else
					{
						text = "2.0.0.0";
					}
					assembly = Assembly.Load("ASP.BrowserCapsFactory, Version=" + text + ", Culture=neutral, PublicKeyToken=" + browserCapAssemblyPublicKeyToken);
					BrowserCapabilitiesCompiler.AspBrowserCapsFactoryAssembly = assembly;
				}
				catch (FileNotFoundException)
				{
				}
			}
			if (assembly == null || !assembly.GlobalAssemblyCache)
			{
				BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseType = typeof(BrowserCapabilitiesFactory);
				return;
			}
			BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseType = assembly.GetType("ASP.BrowserCapabilitiesFactory", true);
		}

		// Token: 0x17001BBE RID: 7102
		// (get) Token: 0x060061B6 RID: 25014 RVA: 0x00155098 File Offset: 0x00153298
		internal static BrowserCapabilitiesFactoryBase BrowserCapabilitiesFactory
		{
			get
			{
				if (BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseInstance != null)
				{
					return BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseInstance;
				}
				Type browserCapabilitiesType = BrowserCapabilitiesCompiler.GetBrowserCapabilitiesType();
				object lockObject = BrowserCapabilitiesCompiler._lockObject;
				lock (lockObject)
				{
					if (BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseInstance == null && browserCapabilitiesType != null)
					{
						BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseInstance = (BrowserCapabilitiesFactoryBase)Activator.CreateInstance(browserCapabilitiesType);
					}
				}
				return BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseInstance;
			}
		}

		// Token: 0x060061B7 RID: 25015 RVA: 0x0015510C File Offset: 0x0015330C
		internal static Type GetBrowserCapabilitiesFactoryBaseType()
		{
			return BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseType;
		}

		// Token: 0x060061B8 RID: 25016 RVA: 0x00155114 File Offset: 0x00153314
		internal static Type GetBrowserCapabilitiesType()
		{
			InternalSecurityPermissions.Unrestricted.Assert();
			BuildResult buildResult = null;
			try
			{
				buildResult = BuildManager.GetBuildResultFromCache("__browserCapabilitiesCompiler");
				if (buildResult == null)
				{
					DateTime utcNow = DateTime.UtcNow;
					VirtualDirectory directory = BrowserCapabilitiesCompiler.AppBrowsersVirtualDir.GetDirectory();
					string text = HostingEnvironment.MapPathInternal(BrowserCapabilitiesCompiler.AppBrowsersVirtualDir);
					if (directory != null && Directory.Exists(text))
					{
						ArrayList arrayList = new ArrayList();
						ArrayList arrayList2 = new ArrayList();
						bool flag = BrowserCapabilitiesCompiler.AddBrowserFilesToList(directory, arrayList, false);
						if (flag)
						{
							BrowserCapabilitiesCompiler.AddBrowserFilesToList(directory, arrayList2, true);
						}
						else
						{
							arrayList2 = arrayList;
						}
						if (arrayList2.Count > 0)
						{
							ApplicationBrowserCapabilitiesBuildProvider applicationBrowserCapabilitiesBuildProvider = new ApplicationBrowserCapabilitiesBuildProvider();
							foreach (object obj in arrayList)
							{
								string text2 = (string)obj;
								applicationBrowserCapabilitiesBuildProvider.AddFile(text2);
							}
							BuildProvidersCompiler buildProvidersCompiler = new BuildProvidersCompiler(null, BuildManager.GenerateRandomAssemblyName("App_Browsers"));
							buildProvidersCompiler.SetBuildProviders(new SingleObjectCollection(applicationBrowserCapabilitiesBuildProvider));
							CompilerResults compilerResults = buildProvidersCompiler.PerformBuild();
							Assembly compiledAssembly = compilerResults.CompiledAssembly;
							Type type = compiledAssembly.GetType("ASP.ApplicationBrowserCapabilitiesFactory");
							buildResult = new BuildResultCompiledType(type);
							buildResult.VirtualPath = BrowserCapabilitiesCompiler.AppBrowsersVirtualDir;
							buildResult.AddVirtualPathDependencies(arrayList2);
							BuildManager.CacheBuildResult("__browserCapabilitiesCompiler", buildResult, utcNow);
						}
					}
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (buildResult == null)
			{
				return BrowserCapabilitiesCompiler._browserCapabilitiesFactoryBaseType;
			}
			return ((BuildResultCompiledType)buildResult).ResultType;
		}

		// Token: 0x060061B9 RID: 25017 RVA: 0x001552A8 File Offset: 0x001534A8
		private static bool AddBrowserFilesToList(VirtualDirectory directory, IList list, bool doRecurse)
		{
			bool flag = false;
			foreach (object obj in directory.Children)
			{
				VirtualFileBase virtualFileBase = (VirtualFileBase)obj;
				if (virtualFileBase.IsDirectory)
				{
					if (doRecurse)
					{
						BrowserCapabilitiesCompiler.AddBrowserFilesToList((VirtualDirectory)virtualFileBase, list, true);
					}
					flag = true;
				}
				else
				{
					string extension = Path.GetExtension(virtualFileBase.Name);
					if (StringUtil.EqualsIgnoreCase(extension, ".browser"))
					{
						list.Add(virtualFileBase.VirtualPath);
					}
				}
			}
			return flag;
		}

		// Token: 0x040032C8 RID: 13000
		internal static readonly VirtualPath AppBrowsersVirtualDir = HttpRuntime.AppDomainAppVirtualPathObject.SimpleCombineWithDir("App_Browsers");

		// Token: 0x040032C9 RID: 13001
		private const string browerCapabilitiesTypeName = "BrowserCapabilities";

		// Token: 0x040032CA RID: 13002
		private const string browerCapabilitiesCacheKey = "__browserCapabilitiesCompiler";

		// Token: 0x040032CB RID: 13003
		private static Type _browserCapabilitiesFactoryBaseType;

		// Token: 0x040032CC RID: 13004
		private static BrowserCapabilitiesFactoryBase _browserCapabilitiesFactoryBaseInstance;

		// Token: 0x040032CD RID: 13005
		private static object _lockObject = new object();
	}
}
