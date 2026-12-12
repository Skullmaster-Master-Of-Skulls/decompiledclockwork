using System;
using System.CodeDom.Compiler;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x020007F1 RID: 2033
	internal class ApplicationBuildProvider : BaseTemplateBuildProvider
	{
		// Token: 0x060060E9 RID: 24809 RVA: 0x0014E22C File Offset: 0x0014C42C
		internal static BuildResultCompiledGlobalAsaxType GetGlobalAsaxBuildResult(bool isPrecompiledApp)
		{
			string text = "App_global.asax";
			BuildResultCompiledGlobalAsaxType buildResultCompiledGlobalAsaxType = BuildManager.GetBuildResultFromCache(text) as BuildResultCompiledGlobalAsaxType;
			if (buildResultCompiledGlobalAsaxType != null)
			{
				return buildResultCompiledGlobalAsaxType;
			}
			if (isPrecompiledApp)
			{
				return null;
			}
			VirtualPath globalAsaxVirtualPath = BuildManager.GlobalAsaxVirtualPath;
			if (!globalAsaxVirtualPath.FileExists())
			{
				return null;
			}
			ApplicationBuildProvider applicationBuildProvider = new ApplicationBuildProvider();
			applicationBuildProvider.SetVirtualPath(globalAsaxVirtualPath);
			DateTime utcNow = DateTime.UtcNow;
			BuildProvidersCompiler buildProvidersCompiler = new BuildProvidersCompiler(globalAsaxVirtualPath, BuildManager.GenerateRandomAssemblyName("App_global.asax"));
			buildProvidersCompiler.SetBuildProviders(new SingleObjectCollection(applicationBuildProvider));
			CompilerResults compilerResults = buildProvidersCompiler.PerformBuild();
			buildResultCompiledGlobalAsaxType = (BuildResultCompiledGlobalAsaxType)applicationBuildProvider.GetBuildResult(compilerResults);
			buildResultCompiledGlobalAsaxType.CacheToMemory = false;
			BuildManager.CacheBuildResult(text, buildResultCompiledGlobalAsaxType, utcNow);
			return buildResultCompiledGlobalAsaxType;
		}

		// Token: 0x060060EA RID: 24810 RVA: 0x0014E2C1 File Offset: 0x0014C4C1
		protected override TemplateParser CreateParser()
		{
			return new ApplicationFileParser();
		}

		// Token: 0x060060EB RID: 24811 RVA: 0x0014E2C8 File Offset: 0x0014C4C8
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new ApplicationFileCodeDomTreeGenerator((ApplicationFileParser)parser);
		}

		// Token: 0x060060EC RID: 24812 RVA: 0x0014E2D8 File Offset: 0x0014C4D8
		internal override BuildResultCompiledType CreateBuildResult(Type t)
		{
			BuildResultCompiledGlobalAsaxType buildResultCompiledGlobalAsaxType = new BuildResultCompiledGlobalAsaxType(t);
			if (base.Parser.ApplicationObjects != null || base.Parser.SessionObjects != null)
			{
				buildResultCompiledGlobalAsaxType.HasAppOrSessionObjects = true;
			}
			return buildResultCompiledGlobalAsaxType;
		}
	}
}
