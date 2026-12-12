using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000806 RID: 2054
	internal class BuildManagerHost : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x17001BE7 RID: 7143
		// (get) Token: 0x06006276 RID: 25206 RVA: 0x001592B2 File Offset: 0x001574B2
		// (set) Token: 0x06006277 RID: 25207 RVA: 0x001592B9 File Offset: 0x001574B9
		internal static bool InClientBuildManager
		{
			get
			{
				return BuildManagerHost._inClientBuildManager;
			}
			set
			{
				BuildManagerHost._inClientBuildManager = true;
			}
		}

		// Token: 0x17001BE8 RID: 7144
		// (get) Token: 0x06006278 RID: 25208 RVA: 0x001592C1 File Offset: 0x001574C1
		// (set) Token: 0x06006279 RID: 25209 RVA: 0x001592C8 File Offset: 0x001574C8
		internal static bool SupportsMultiTargeting { get; set; }

		// Token: 0x0600627A RID: 25210 RVA: 0x001592D0 File Offset: 0x001574D0
		public BuildManagerHost()
		{
			HostingEnvironment.RegisterObject(this);
			AppDomain.CurrentDomain.AssemblyResolve += this.ResolveAssembly;
		}

		// Token: 0x0600627B RID: 25211 RVA: 0x001592FF File Offset: 0x001574FF
		void IRegisteredObject.Stop(bool immediate)
		{
			this.WaitForPendingCallsToFinish();
			HostingEnvironment.UnregisterObject(this);
			if (this._client != null)
			{
				this._client.ResetHost();
			}
		}

		// Token: 0x17001BE9 RID: 7145
		// (get) Token: 0x0600627C RID: 25212 RVA: 0x00159320 File Offset: 0x00157520
		internal IApplicationHost ApplicationHost
		{
			get
			{
				return HostingEnvironment.ApplicationHostInternal;
			}
		}

		// Token: 0x17001BEA RID: 7146
		// (get) Token: 0x0600627D RID: 25213 RVA: 0x00159328 File Offset: 0x00157528
		internal string CodeGenDir
		{
			get
			{
				this.AddPendingCall();
				string codegenDirInternal;
				try
				{
					codegenDirInternal = HttpRuntime.CodegenDirInternal;
				}
				finally
				{
					this.RemovePendingCall();
				}
				return codegenDirInternal;
			}
		}

		// Token: 0x0600627E RID: 25214 RVA: 0x0015935C File Offset: 0x0015755C
		internal void RegisterAssembly(string assemblyName, string assemblyLocation)
		{
			if (this._assemblyCollection == null)
			{
				object @lock = this._lock;
				lock (@lock)
				{
					if (this._assemblyCollection == null)
					{
						this._assemblyCollection = Hashtable.Synchronized(new Hashtable());
					}
				}
			}
			AssemblyName assemblyName2 = new AssemblyName(assemblyName);
			this._assemblyCollection[assemblyName2.FullName] = assemblyLocation;
		}

		// Token: 0x0600627F RID: 25215 RVA: 0x001593D0 File Offset: 0x001575D0
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private Assembly ResolveAssembly(object sender, ResolveEventArgs e)
		{
			if (this._assemblyCollection == null)
			{
				return null;
			}
			string text = (string)this._assemblyCollection[e.Name];
			if (text == null)
			{
				return null;
			}
			return Assembly.LoadFrom(text);
		}

		// Token: 0x06006280 RID: 25216 RVA: 0x00159409 File Offset: 0x00157609
		private void WaitForPendingCallsToFinish()
		{
			while (this._pendingCallsCount > 0 && !this._ignorePendingCalls)
			{
				Thread.Sleep(250);
			}
		}

		// Token: 0x06006281 RID: 25217 RVA: 0x00159428 File Offset: 0x00157628
		internal void AddPendingCall()
		{
			Interlocked.Increment(ref this._pendingCallsCount);
		}

		// Token: 0x06006282 RID: 25218 RVA: 0x00159436 File Offset: 0x00157636
		internal void RemovePendingCall()
		{
			Interlocked.Decrement(ref this._pendingCallsCount);
		}

		// Token: 0x06006283 RID: 25219 RVA: 0x00159444 File Offset: 0x00157644
		private void OnAppDomainShutdown(object o, BuildManagerHostUnloadEventArgs args)
		{
			this._client.OnAppDomainShutdown(args.Reason);
		}

		// Token: 0x06006284 RID: 25220 RVA: 0x00159458 File Offset: 0x00157658
		internal void CompileApplicationDependencies()
		{
			this.AddPendingCall();
			try
			{
				this._buildManager.EnsureTopLevelFilesCompiled();
			}
			finally
			{
				this.RemovePendingCall();
			}
		}

		// Token: 0x06006285 RID: 25221 RVA: 0x00159490 File Offset: 0x00157690
		internal void PrecompileApp(ClientBuildManagerCallback callback, List<string> excludedVirtualPaths)
		{
			this.AddPendingCall();
			try
			{
				this._buildManager.PrecompileApp(callback, excludedVirtualPaths);
			}
			finally
			{
				this.RemovePendingCall();
			}
		}

		// Token: 0x06006286 RID: 25222 RVA: 0x001594CC File Offset: 0x001576CC
		internal IDictionary GetBrowserDefinitions()
		{
			this.AddPendingCall();
			IDictionary dictionary;
			try
			{
				dictionary = BrowserCapabilitiesCompiler.BrowserCapabilitiesFactory.InternalGetBrowserElements();
			}
			finally
			{
				this.RemovePendingCall();
			}
			return dictionary;
		}

		// Token: 0x06006287 RID: 25223 RVA: 0x00159504 File Offset: 0x00157704
		internal string[] GetVirtualCodeDirectories()
		{
			this.AddPendingCall();
			string[] codeDirectories;
			try
			{
				codeDirectories = this._buildManager.GetCodeDirectories();
			}
			finally
			{
				this.RemovePendingCall();
			}
			return codeDirectories;
		}

		// Token: 0x06006288 RID: 25224 RVA: 0x00159540 File Offset: 0x00157740
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal void GetCodeDirectoryInformation(VirtualPath virtualCodeDir, out Type codeDomProviderType, out CompilerParameters compParams, out string generatedFilesDir)
		{
			this.AddPendingCall();
			try
			{
				BuildManager.SkipTopLevelCompilationExceptions = true;
				this._buildManager.EnsureTopLevelFilesCompiled();
				virtualCodeDir = virtualCodeDir.CombineWithAppRoot();
				this._buildManager.GetCodeDirectoryInformation(virtualCodeDir, out codeDomProviderType, out compParams, out generatedFilesDir);
			}
			finally
			{
				BuildManager.SkipTopLevelCompilationExceptions = false;
				this.RemovePendingCall();
			}
		}

		// Token: 0x06006289 RID: 25225 RVA: 0x0015959C File Offset: 0x0015779C
		internal void GetCompilerParams(VirtualPath virtualPath, out Type codeDomProviderType, out CompilerParameters compParams)
		{
			this.AddPendingCall();
			try
			{
				BuildManager.SkipTopLevelCompilationExceptions = true;
				this._buildManager.EnsureTopLevelFilesCompiled();
				this.GetCompilerParamsAndBuildProvider(virtualPath, out codeDomProviderType, out compParams);
				if (compParams != null)
				{
					this.FixupReferencedAssemblies(virtualPath, compParams);
				}
			}
			finally
			{
				BuildManager.SkipTopLevelCompilationExceptions = false;
				this.RemovePendingCall();
			}
		}

		// Token: 0x0600628A RID: 25226 RVA: 0x001595F8 File Offset: 0x001577F8
		internal string[] GetCompiledTypeAndAssemblyName(VirtualPath virtualPath, ClientBuildManagerCallback callback)
		{
			this.AddPendingCall();
			string[] array;
			try
			{
				virtualPath.CombineWithAppRoot();
				Type compiledType = BuildManager.GetCompiledType(virtualPath, callback);
				if (compiledType == null)
				{
					array = null;
				}
				else
				{
					string assemblyPathFromType = Util.GetAssemblyPathFromType(compiledType);
					array = new string[] { compiledType.FullName, assemblyPathFromType };
				}
			}
			finally
			{
				this.RemovePendingCall();
			}
			return array;
		}

		// Token: 0x0600628B RID: 25227 RVA: 0x0015965C File Offset: 0x0015785C
		internal string GetGeneratedSourceFile(VirtualPath virtualPath)
		{
			this.AddPendingCall();
			string text2;
			try
			{
				if (!virtualPath.DirectoryExists())
				{
					throw new ArgumentException(SR.GetString("GetGeneratedSourceFile_Directory_Only", new object[] { virtualPath.VirtualPathString }), "virtualPath");
				}
				Type type;
				CompilerParameters compilerParameters;
				string text;
				this.GetCodeDirectoryInformation(virtualPath, out type, out compilerParameters, out text);
				text2 = BuildManager.GenerateFileTable[virtualPath.VirtualPathStringNoTrailingSlash];
			}
			finally
			{
				this.RemovePendingCall();
			}
			return text2;
		}

		// Token: 0x0600628C RID: 25228 RVA: 0x001596D4 File Offset: 0x001578D4
		internal string GetGeneratedFileVirtualPath(string filePath)
		{
			this.AddPendingCall();
			string text;
			try
			{
				foreach (KeyValuePair<string, string> keyValuePair in BuildManager.GenerateFileTable)
				{
					if (filePath.Equals(keyValuePair.Value, StringComparison.Ordinal))
					{
						return keyValuePair.Key;
					}
				}
				text = null;
			}
			finally
			{
				this.RemovePendingCall();
			}
			return text;
		}

		// Token: 0x0600628D RID: 25229 RVA: 0x0015973C File Offset: 0x0015793C
		internal string[] GetTopLevelAssemblyReferences(VirtualPath virtualPath)
		{
			this.AddPendingCall();
			List<Assembly> list = new List<Assembly>();
			try
			{
				virtualPath.CombineWithAppRoot();
				CompilationSection compilationConfig = MTConfigUtil.GetCompilationConfig(virtualPath);
				foreach (object obj in compilationConfig.Assemblies)
				{
					AssemblyInfo assemblyInfo = (AssemblyInfo)obj;
					Assembly[] assemblyInternal = assemblyInfo.AssemblyInternal;
					for (int i = 0; i < assemblyInternal.Length; i++)
					{
						if (assemblyInternal[i] != null)
						{
							list.Add(assemblyInternal[i]);
						}
					}
				}
			}
			finally
			{
				this.RemovePendingCall();
			}
			StringCollection stringCollection = new StringCollection();
			Util.AddAssembliesToStringCollection(list, stringCollection);
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600628E RID: 25230 RVA: 0x0015981C File Offset: 0x00157A1C
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal string GenerateCode(VirtualPath virtualPath, string virtualFileString, out IDictionary linePragmasTable)
		{
			this.AddPendingCall();
			string text2;
			try
			{
				string text = null;
				Type type;
				CompilerParameters compilerParameters;
				CodeCompileUnit codeCompileUnit = this.GenerateCodeCompileUnit(virtualPath, virtualFileString, out type, out compilerParameters, out linePragmasTable);
				if (codeCompileUnit != null && type != null)
				{
					CodeDomProvider codeDomProvider = CompilationUtil.CreateCodeDomProvider(type);
					CodeGeneratorOptions codeGeneratorOptions = new CodeGeneratorOptions();
					codeGeneratorOptions.BlankLinesBetweenMembers = false;
					codeGeneratorOptions.IndentString = string.Empty;
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					codeDomProvider.GenerateCodeFromCompileUnit(codeCompileUnit, stringWriter, codeGeneratorOptions);
					text = stringWriter.ToString();
				}
				text2 = text;
			}
			finally
			{
				this.RemovePendingCall();
			}
			return text2;
		}

		// Token: 0x0600628F RID: 25231 RVA: 0x001598AC File Offset: 0x00157AAC
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal CodeCompileUnit GenerateCodeCompileUnit(VirtualPath virtualPath, string virtualFileString, out Type codeDomProviderType, out CompilerParameters compilerParameters, out IDictionary linePragmasTable)
		{
			this.AddPendingCall();
			CodeCompileUnit codeCompileUnit2;
			try
			{
				BuildManager.SkipTopLevelCompilationExceptions = true;
				this._buildManager.EnsureTopLevelFilesCompiled();
				if (virtualFileString == null)
				{
					using (Stream stream = virtualPath.OpenFile())
					{
						TextReader textReader = Util.ReaderFromStream(stream, virtualPath);
						virtualFileString = textReader.ReadToEnd();
					}
				}
				this._virtualPathProvider.RegisterVirtualFile(virtualPath, virtualFileString);
				string text = BuildManager.GetCacheKeyFromVirtualPath(virtualPath) + "_CBMResult";
				BuildResultCodeCompileUnit buildResultCodeCompileUnit = (BuildResultCodeCompileUnit)BuildManager.GetBuildResultFromCache(text, virtualPath);
				if (buildResultCodeCompileUnit == null)
				{
					object @lock = this._lock;
					lock (@lock)
					{
						DateTime utcNow = DateTime.UtcNow;
						BuildProvider compilerParamsAndBuildProvider = this.GetCompilerParamsAndBuildProvider(virtualPath, out codeDomProviderType, out compilerParameters);
						if (compilerParamsAndBuildProvider == null)
						{
							linePragmasTable = null;
							return null;
						}
						CodeCompileUnit codeCompileUnit = compilerParamsAndBuildProvider.GetCodeCompileUnit(out linePragmasTable);
						buildResultCodeCompileUnit = new BuildResultCodeCompileUnit(codeDomProviderType, codeCompileUnit, compilerParameters, linePragmasTable);
						buildResultCodeCompileUnit.VirtualPath = virtualPath;
						buildResultCodeCompileUnit.SetCacheKey(text);
						this.FixupReferencedAssemblies(virtualPath, compilerParameters);
						if (codeCompileUnit != null)
						{
							foreach (string text2 in compilerParameters.ReferencedAssemblies)
							{
								codeCompileUnit.ReferencedAssemblies.Add(text2);
							}
						}
						ICollection virtualPathDependencies = compilerParamsAndBuildProvider.VirtualPathDependencies;
						if (virtualPathDependencies != null)
						{
							buildResultCodeCompileUnit.AddVirtualPathDependencies(virtualPathDependencies);
						}
						BuildManager.CacheBuildResult(text, buildResultCodeCompileUnit, utcNow);
						return codeCompileUnit;
					}
				}
				codeDomProviderType = buildResultCodeCompileUnit.CodeDomProviderType;
				compilerParameters = buildResultCodeCompileUnit.CompilerParameters;
				linePragmasTable = buildResultCodeCompileUnit.LinePragmasTable;
				this.FixupReferencedAssemblies(virtualPath, compilerParameters);
				codeCompileUnit2 = buildResultCodeCompileUnit.CodeCompileUnit;
			}
			finally
			{
				if (virtualFileString != null)
				{
					this._virtualPathProvider.RevertVirtualFile(virtualPath);
				}
				BuildManager.SkipTopLevelCompilationExceptions = false;
				this.RemovePendingCall();
			}
			return codeCompileUnit2;
		}

		// Token: 0x06006290 RID: 25232 RVA: 0x00159AC0 File Offset: 0x00157CC0
		internal bool IsCodeAssembly(string assemblyName)
		{
			return BuildManager.GetNormalizedCodeAssemblyName(assemblyName) != null;
		}

		// Token: 0x06006291 RID: 25233 RVA: 0x00159ACC File Offset: 0x00157CCC
		private void FixupReferencedAssemblies(VirtualPath virtualPath, CompilerParameters compilerParameters)
		{
			CompilationSection compilationConfig = MTConfigUtil.GetCompilationConfig(virtualPath);
			ICollection referencedAssemblies = BuildManager.GetReferencedAssemblies(compilationConfig);
			Util.AddAssembliesToStringCollection(referencedAssemblies, compilerParameters.ReferencedAssemblies);
		}

		// Token: 0x06006292 RID: 25234 RVA: 0x00159AF4 File Offset: 0x00157CF4
		private BuildProvider GetCompilerParamsAndBuildProvider(VirtualPath virtualPath, out Type codeDomProviderType, out CompilerParameters compilerParameters)
		{
			virtualPath.CombineWithAppRoot();
			CompilationSection compilationConfig = MTConfigUtil.GetCompilationConfig(virtualPath);
			ICollection referencedAssemblies = BuildManager.GetReferencedAssemblies(compilationConfig);
			BuildProvider buildProvider;
			if (StringUtil.EqualsIgnoreCase(virtualPath.VirtualPathString, BuildManager.GlobalAsaxVirtualPath.VirtualPathString))
			{
				ApplicationBuildProvider applicationBuildProvider = new ApplicationBuildProvider();
				applicationBuildProvider.SetVirtualPath(virtualPath);
				applicationBuildProvider.SetReferencedAssemblies(referencedAssemblies);
				buildProvider = applicationBuildProvider;
			}
			else
			{
				buildProvider = BuildManager.CreateBuildProvider(virtualPath, compilationConfig, referencedAssemblies, true);
			}
			buildProvider.IgnoreParseErrors = true;
			buildProvider.IgnoreControlProperties = true;
			buildProvider.ThrowOnFirstParseError = false;
			CompilerType codeCompilerType = buildProvider.CodeCompilerType;
			if (codeCompilerType == null)
			{
				codeDomProviderType = null;
				compilerParameters = null;
				return null;
			}
			codeDomProviderType = codeCompilerType.CodeDomProviderType;
			compilerParameters = codeCompilerType.CompilerParameters;
			IAssemblyDependencyParser assemblyDependencyParser = buildProvider.AssemblyDependencyParser;
			if (assemblyDependencyParser != null && assemblyDependencyParser.AssemblyDependencies != null)
			{
				Util.AddAssembliesToStringCollection(assemblyDependencyParser.AssemblyDependencies, compilerParameters.ReferencedAssemblies);
			}
			AssemblyBuilder.FixUpCompilerParameters(compilationConfig, codeDomProviderType, compilerParameters);
			return buildProvider;
		}

		// Token: 0x06006293 RID: 25235 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006294 RID: 25236 RVA: 0x00159BC0 File Offset: 0x00157DC0
		internal void Configure(ClientBuildManager client)
		{
			this.AddPendingCall();
			try
			{
				this._virtualPathProvider = new BuildManagerHost.ClientVirtualPathProvider();
				HostingEnvironment.RegisterVirtualPathProviderInternal(this._virtualPathProvider);
				this._client = client;
				if (this._client.CBMTypeDescriptionProviderBridge != null)
				{
					TargetFrameworkUtil.CBMTypeDescriptionProviderBridge = this._client.CBMTypeDescriptionProviderBridge;
				}
				this._onAppDomainUnload = new EventHandler(this.OnAppDomainUnload);
				Thread.GetDomain().DomainUnload += this._onAppDomainUnload;
				this._buildManager = BuildManager.TheBuildManager;
				HttpRuntime.AppDomainShutdown += this.OnAppDomainShutdown;
			}
			finally
			{
				this.RemovePendingCall();
			}
		}

		// Token: 0x17001BEB RID: 7147
		// (get) Token: 0x06006295 RID: 25237 RVA: 0x00159C64 File Offset: 0x00157E64
		internal Exception InitializationException
		{
			get
			{
				return HostingEnvironment.InitializationException;
			}
		}

		// Token: 0x06006296 RID: 25238 RVA: 0x00159C6B File Offset: 0x00157E6B
		private void OnAppDomainUnload(object unusedObject, EventArgs unusedEventArgs)
		{
			Thread.GetDomain().DomainUnload -= this._onAppDomainUnload;
			if (this._client != null)
			{
				this._client.OnAppDomainUnloaded(HttpRuntime.ShutdownReason);
				this._client = null;
			}
		}

		// Token: 0x06006297 RID: 25239 RVA: 0x00159C9C File Offset: 0x00157E9C
		internal bool UnloadAppDomain()
		{
			this._ignorePendingCalls = true;
			HttpRuntime.SetUserForcedShutdown();
			return HttpRuntime.ShutdownAppDomain(ApplicationShutdownReason.UnloadAppDomainCalled, "CBM called UnloadAppDomain");
		}

		// Token: 0x04003324 RID: 13092
		private ClientBuildManager _client;

		// Token: 0x04003325 RID: 13093
		private BuildManager _buildManager;

		// Token: 0x04003326 RID: 13094
		private int _pendingCallsCount;

		// Token: 0x04003327 RID: 13095
		private EventHandler _onAppDomainUnload;

		// Token: 0x04003328 RID: 13096
		private bool _ignorePendingCalls;

		// Token: 0x04003329 RID: 13097
		private IDictionary _assemblyCollection;

		// Token: 0x0400332A RID: 13098
		private object _lock = new object();

		// Token: 0x0400332B RID: 13099
		private static bool _inClientBuildManager;

		// Token: 0x0400332D RID: 13101
		private BuildManagerHost.ClientVirtualPathProvider _virtualPathProvider;

		// Token: 0x02000A6C RID: 2668
		internal class ClientVirtualPathProvider : VirtualPathProvider
		{
			// Token: 0x06006F14 RID: 28436 RVA: 0x0018B215 File Offset: 0x00189415
			internal ClientVirtualPathProvider()
			{
				this._stringDictionary = new HybridDictionary(true);
			}

			// Token: 0x06006F15 RID: 28437 RVA: 0x0018B229 File Offset: 0x00189429
			public override bool FileExists(string virtualPath)
			{
				return this._stringDictionary.Contains(virtualPath) || base.FileExists(virtualPath);
			}

			// Token: 0x06006F16 RID: 28438 RVA: 0x0018B242 File Offset: 0x00189442
			public override CacheDependency GetCacheDependency(string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
			{
				if (virtualPath != null)
				{
					virtualPath = UrlPath.MakeVirtualPathAppAbsolute(virtualPath);
					if (this._stringDictionary.Contains(virtualPath))
					{
						return null;
					}
				}
				return base.GetCacheDependency(virtualPath, virtualPathDependencies, utcStart);
			}

			// Token: 0x06006F17 RID: 28439 RVA: 0x0018B268 File Offset: 0x00189468
			public override VirtualFile GetFile(string virtualPath)
			{
				string text = (string)this._stringDictionary[virtualPath];
				if (text == null)
				{
					return base.GetFile(virtualPath);
				}
				return new BuildManagerHost.ClientVirtualPathProvider.ClientVirtualFile(virtualPath, text);
			}

			// Token: 0x06006F18 RID: 28440 RVA: 0x0018B29C File Offset: 0x0018949C
			public override string GetFileHash(string virtualPath, IEnumerable virtualPathDependencies)
			{
				HashCodeCombiner hashCodeCombiner = null;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in virtualPathDependencies)
				{
					string text = (string)obj;
					if (this._stringDictionary.Contains(text))
					{
						if (hashCodeCombiner == null)
						{
							hashCodeCombiner = new HashCodeCombiner();
						}
						hashCodeCombiner.AddInt(StringUtil.GetNonRandomizedHashCode((string)this._stringDictionary[text], false));
					}
					else
					{
						arrayList.Add(text);
					}
				}
				if (hashCodeCombiner == null)
				{
					return base.GetFileHash(virtualPath, virtualPathDependencies);
				}
				hashCodeCombiner.AddObject(base.GetFileHash(virtualPath, arrayList));
				return hashCodeCombiner.CombinedHashString;
			}

			// Token: 0x06006F19 RID: 28441 RVA: 0x0018B354 File Offset: 0x00189554
			internal void RegisterVirtualFile(VirtualPath virtualPath, string virtualFileString)
			{
				this._stringDictionary[virtualPath.VirtualPathString] = virtualFileString;
			}

			// Token: 0x06006F1A RID: 28442 RVA: 0x0018B368 File Offset: 0x00189568
			internal void RevertVirtualFile(VirtualPath virtualPath)
			{
				this._stringDictionary.Remove(virtualPath.VirtualPathString);
			}

			// Token: 0x04003B9D RID: 15261
			private IDictionary _stringDictionary;

			// Token: 0x02000A9A RID: 2714
			internal class ClientVirtualFile : VirtualFile
			{
				// Token: 0x06006F77 RID: 28535 RVA: 0x0018CB23 File Offset: 0x0018AD23
				internal ClientVirtualFile(string virtualPath, string virtualFileString)
					: base(virtualPath)
				{
					this._virtualFileString = virtualFileString;
				}

				// Token: 0x06006F78 RID: 28536 RVA: 0x0018CB34 File Offset: 0x0018AD34
				public override Stream Open()
				{
					Stream stream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(stream, Encoding.Unicode);
					streamWriter.Write(this._virtualFileString);
					streamWriter.Flush();
					stream.Seek(0L, SeekOrigin.Begin);
					return stream;
				}

				// Token: 0x04003C0F RID: 15375
				private string _virtualFileString;
			}
		}
	}
}
