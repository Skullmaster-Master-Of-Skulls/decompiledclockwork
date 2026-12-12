using System;
using System.CodeDom.Compiler;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200082F RID: 2095
	internal class CodeDirectoryCompiler
	{
		// Token: 0x060063EF RID: 25583 RVA: 0x0015DCB5 File Offset: 0x0015BEB5
		internal static bool IsResourceCodeDirectoryType(CodeDirectoryType dirType)
		{
			return dirType == CodeDirectoryType.AppResources || dirType == CodeDirectoryType.LocalResources;
		}

		// Token: 0x060063F0 RID: 25584 RVA: 0x0015DCC4 File Offset: 0x0015BEC4
		internal static Assembly GetCodeDirectoryAssembly(VirtualPath virtualDir, CodeDirectoryType dirType, string assemblyName, StringSet excludedSubdirectories, bool isDirectoryAllowed)
		{
			string text = virtualDir.MapPath();
			if (!isDirectoryAllowed && Directory.Exists(text))
			{
				throw new HttpException(SR.GetString("Bar_dir_in_precompiled_app", new object[] { virtualDir }));
			}
			bool flag = CodeDirectoryCompiler.IsResourceCodeDirectoryType(dirType);
			BuildResult buildResult = BuildManager.GetBuildResultFromCache(assemblyName);
			Assembly assembly = null;
			if (buildResult != null && buildResult is BuildResultCompiledAssembly)
			{
				if (buildResult is BuildResultMainCodeAssembly)
				{
					CodeDirectoryCompiler._mainCodeBuildResult = (BuildResultMainCodeAssembly)buildResult;
				}
				assembly = ((BuildResultCompiledAssembly)buildResult).ResultAssembly;
				if (!flag)
				{
					return assembly;
				}
				if (!isDirectoryAllowed)
				{
					return assembly;
				}
				BuildResultResourceAssembly buildResultResourceAssembly = (BuildResultResourceAssembly)buildResult;
				string directoryHash = HashCodeCombiner.GetDirectoryHash(virtualDir);
				if (directoryHash == buildResultResourceAssembly.ResourcesDependenciesHash)
				{
					return assembly;
				}
			}
			if (!isDirectoryAllowed)
			{
				return null;
			}
			if (dirType != CodeDirectoryType.LocalResources && !StringUtil.StringStartsWithIgnoreCase(text, HttpRuntime.AppDomainAppPathInternal))
			{
				throw new HttpException(SR.GetString("Virtual_codedir", new object[] { virtualDir.VirtualPathString }));
			}
			if (!Directory.Exists(text))
			{
				if (dirType != CodeDirectoryType.MainCode)
				{
					return null;
				}
				if (!ProfileBuildProvider.HasCompilableProfile)
				{
					return null;
				}
			}
			BuildManager.ReportDirectoryCompilationProgress(virtualDir);
			DateTime utcNow = DateTime.UtcNow;
			CodeDirectoryCompiler codeDirectoryCompiler = new CodeDirectoryCompiler(virtualDir, dirType, excludedSubdirectories);
			string text2;
			if (assembly != null)
			{
				text2 = assembly.GetName().Name;
				codeDirectoryCompiler._onlyBuildLocalizedResources = true;
			}
			else
			{
				text2 = BuildManager.GenerateRandomAssemblyName(assemblyName);
			}
			BuildProvidersCompiler buildProvidersCompiler = new BuildProvidersCompiler(virtualDir, flag, text2);
			codeDirectoryCompiler._bpc = buildProvidersCompiler;
			codeDirectoryCompiler.FindBuildProviders();
			buildProvidersCompiler.SetBuildProviders(codeDirectoryCompiler._buildProviders);
			CompilerResults compilerResults = buildProvidersCompiler.PerformBuild();
			if (compilerResults != null)
			{
				DateTime dateTime = DateTime.UtcNow.AddMilliseconds(3000.0);
				do
				{
					IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle(compilerResults.PathToAssembly);
					if (moduleHandle == IntPtr.Zero)
					{
						goto IL_01CE;
					}
					Thread.Sleep(250);
				}
				while (!(DateTime.UtcNow > dateTime));
				throw new HttpException(SR.GetString("Assembly_already_loaded", new object[] { compilerResults.PathToAssembly }));
				IL_01CE:
				assembly = compilerResults.CompiledAssembly;
			}
			if (assembly == null)
			{
				return null;
			}
			if (dirType == CodeDirectoryType.MainCode)
			{
				CodeDirectoryCompiler._mainCodeBuildResult = new BuildResultMainCodeAssembly(assembly);
				buildResult = CodeDirectoryCompiler._mainCodeBuildResult;
			}
			else if (flag)
			{
				buildResult = new BuildResultResourceAssembly(assembly);
			}
			else
			{
				buildResult = new BuildResultCompiledAssembly(assembly);
			}
			buildResult.VirtualPath = virtualDir;
			if (BuildManager.OptimizeCompilations && dirType != CodeDirectoryType.LocalResources)
			{
				buildResult.AddVirtualPathDependencies(new SingleObjectCollection(virtualDir.AppRelativeVirtualPathString));
			}
			if (dirType != CodeDirectoryType.LocalResources)
			{
				buildResult.CacheToMemory = false;
			}
			BuildManager.CacheBuildResult(assemblyName, buildResult, utcNow);
			return assembly;
		}

		// Token: 0x060063F1 RID: 25585 RVA: 0x0015DF1A File Offset: 0x0015C11A
		internal static void CallAppInitializeMethod()
		{
			if (CodeDirectoryCompiler._mainCodeBuildResult != null)
			{
				CodeDirectoryCompiler._mainCodeBuildResult.CallAppInitializeMethod();
			}
		}

		// Token: 0x060063F2 RID: 25586 RVA: 0x0015DF30 File Offset: 0x0015C130
		internal static void GetCodeDirectoryInformation(VirtualPath virtualDir, CodeDirectoryType dirType, StringSet excludedSubdirectories, int index, out Type codeDomProviderType, out CompilerParameters compilerParameters, out string generatedFilesDir)
		{
			generatedFilesDir = HttpRuntime.CodegenDirInternal + "\\Sources_" + virtualDir.FileName;
			bool flag = CodeDirectoryCompiler.IsResourceCodeDirectoryType(dirType);
			BuildProvidersCompiler buildProvidersCompiler = new BuildProvidersCompiler(virtualDir, flag, generatedFilesDir, index);
			CodeDirectoryCompiler codeDirectoryCompiler = new CodeDirectoryCompiler(virtualDir, dirType, excludedSubdirectories);
			codeDirectoryCompiler._bpc = buildProvidersCompiler;
			codeDirectoryCompiler.FindBuildProviders();
			buildProvidersCompiler.SetBuildProviders(codeDirectoryCompiler._buildProviders);
			buildProvidersCompiler.GenerateSources(out codeDomProviderType, out compilerParameters);
		}

		// Token: 0x060063F3 RID: 25587 RVA: 0x0015DF94 File Offset: 0x0015C194
		private CodeDirectoryCompiler(VirtualPath virtualDir, CodeDirectoryType dirType, StringSet excludedSubdirectories)
		{
			this._virtualDir = virtualDir;
			this._dirType = dirType;
			this._excludedSubdirectories = excludedSubdirectories;
		}

		// Token: 0x060063F4 RID: 25588 RVA: 0x0015DFBC File Offset: 0x0015C1BC
		private void FindBuildProviders()
		{
			if (this._dirType == CodeDirectoryType.MainCode && ProfileBuildProvider.HasCompilableProfile)
			{
				this._buildProviders.Add(ProfileBuildProvider.Create());
			}
			VirtualDirectory directory = HostingEnvironment.VirtualPathProvider.GetDirectory(this._virtualDir);
			this.ProcessDirectoryRecursive(directory, true);
		}

		// Token: 0x060063F5 RID: 25589 RVA: 0x0015E001 File Offset: 0x0015C201
		private void AddFolderLevelBuildProviders(VirtualDirectory vdir, FolderLevelBuildProviderAppliesTo appliesTo)
		{
			BuildManager.AddFolderLevelBuildProviders(this._buildProviders, vdir.VirtualPathObject, appliesTo, this._bpc.CompConfig, this._bpc.ReferencedAssemblies);
		}

		// Token: 0x060063F6 RID: 25590 RVA: 0x0015E02C File Offset: 0x0015C22C
		private void ProcessDirectoryRecursive(VirtualDirectory vdir, bool topLevel)
		{
			if (this._dirType == CodeDirectoryType.WebReferences)
			{
				BuildProvider buildProvider = new WebReferencesBuildProvider(vdir);
				buildProvider.SetVirtualPath(vdir.VirtualPathObject);
				this._buildProviders.Add(buildProvider);
				this.AddFolderLevelBuildProviders(vdir, FolderLevelBuildProviderAppliesTo.WebReferences);
			}
			else if (this._dirType == CodeDirectoryType.AppResources)
			{
				this.AddFolderLevelBuildProviders(vdir, FolderLevelBuildProviderAppliesTo.GlobalResources);
			}
			else if (this._dirType == CodeDirectoryType.LocalResources)
			{
				this.AddFolderLevelBuildProviders(vdir, FolderLevelBuildProviderAppliesTo.LocalResources);
			}
			else if (this._dirType == CodeDirectoryType.MainCode || this._dirType == CodeDirectoryType.SubCode)
			{
				this.AddFolderLevelBuildProviders(vdir, FolderLevelBuildProviderAppliesTo.Code);
			}
			foreach (object obj in vdir.Children)
			{
				VirtualFileBase virtualFileBase = (VirtualFileBase)obj;
				if (virtualFileBase.IsDirectory)
				{
					if ((!topLevel || this._excludedSubdirectories == null || !this._excludedSubdirectories.Contains(virtualFileBase.Name)) && !(virtualFileBase.Name == "_vti_cnf"))
					{
						this.ProcessDirectoryRecursive(virtualFileBase as VirtualDirectory, false);
					}
				}
				else if (this._dirType != CodeDirectoryType.WebReferences && (!CodeDirectoryCompiler.IsResourceCodeDirectoryType(this._dirType) || !this._onlyBuildLocalizedResources || Util.GetCultureName(virtualFileBase.VirtualPath) != null))
				{
					BuildProvider buildProvider2 = BuildManager.CreateBuildProvider(virtualFileBase.VirtualPathObject, CodeDirectoryCompiler.IsResourceCodeDirectoryType(this._dirType) ? BuildProviderAppliesTo.Resources : BuildProviderAppliesTo.Code, this._bpc.CompConfig, this._bpc.ReferencedAssemblies, false);
					if (buildProvider2 != null)
					{
						if (this._dirType == CodeDirectoryType.LocalResources && buildProvider2 is BaseResourcesBuildProvider)
						{
							((BaseResourcesBuildProvider)buildProvider2).DontGenerateStronglyTypedClass();
						}
						this._buildProviders.Add(buildProvider2);
					}
				}
			}
		}

		// Token: 0x040033C3 RID: 13251
		private VirtualPath _virtualDir;

		// Token: 0x040033C4 RID: 13252
		private CodeDirectoryType _dirType;

		// Token: 0x040033C5 RID: 13253
		private StringSet _excludedSubdirectories;

		// Token: 0x040033C6 RID: 13254
		private BuildProvidersCompiler _bpc;

		// Token: 0x040033C7 RID: 13255
		private BuildProviderSet _buildProviders = new BuildProviderSet();

		// Token: 0x040033C8 RID: 13256
		private bool _onlyBuildLocalizedResources;

		// Token: 0x040033C9 RID: 13257
		internal static BuildResultMainCodeAssembly _mainCodeBuildResult;

		// Token: 0x040033CA RID: 13258
		internal const string sourcesDirectoryPrefix = "Sources_";
	}
}
