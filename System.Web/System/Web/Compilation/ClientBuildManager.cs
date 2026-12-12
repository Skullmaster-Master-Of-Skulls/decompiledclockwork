using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Threading;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Compilation
{
	/// <summary>Provides compilation services for ASP.NET applications.</summary>
	// Token: 0x02000829 RID: 2089
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public sealed class ClientBuildManager : MarshalByRefObject, IDisposable
	{
		/// <summary>Occurs when an application domain is unloaded. </summary>
		// Token: 0x14000130 RID: 304
		// (add) Token: 0x060063AF RID: 25519 RVA: 0x0015D34C File Offset: 0x0015B54C
		// (remove) Token: 0x060063B0 RID: 25520 RVA: 0x0015D384 File Offset: 0x0015B584
		public event BuildManagerHostUnloadEventHandler AppDomainUnloaded;

		/// <summary>Occurs when an application domain is started. </summary>
		// Token: 0x14000131 RID: 305
		// (add) Token: 0x060063B1 RID: 25521 RVA: 0x0015D3BC File Offset: 0x0015B5BC
		// (remove) Token: 0x060063B2 RID: 25522 RVA: 0x0015D3F4 File Offset: 0x0015B5F4
		public event EventHandler AppDomainStarted;

		/// <summary>Occurs when an application domain is shut down. </summary>
		// Token: 0x14000132 RID: 306
		// (add) Token: 0x060063B3 RID: 25523 RVA: 0x0015D42C File Offset: 0x0015B62C
		// (remove) Token: 0x060063B4 RID: 25524 RVA: 0x0015D464 File Offset: 0x0015B664
		public event BuildManagerHostUnloadEventHandler AppDomainShutdown;

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ClientBuildManager" /> class without a specified target directory or precompilation flags. </summary>
		/// <param name="appVirtualDir">The virtual path to the application root.</param>
		/// <param name="appPhysicalSourceDir">The physical path to the application root.</param>
		// Token: 0x060063B5 RID: 25525 RVA: 0x0015D499 File Offset: 0x0015B699
		public ClientBuildManager(string appVirtualDir, string appPhysicalSourceDir)
			: this(appVirtualDir, appPhysicalSourceDir, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ClientBuildManager" /> class with the specified target directory. </summary>
		/// <param name="appVirtualDir">The virtual path to the application root.</param>
		/// <param name="appPhysicalSourceDir">The physical path to the application root.</param>
		/// <param name="appPhysicalTargetDir">The target directory for precompilation.</param>
		// Token: 0x060063B6 RID: 25526 RVA: 0x0015D4A5 File Offset: 0x0015B6A5
		public ClientBuildManager(string appVirtualDir, string appPhysicalSourceDir, string appPhysicalTargetDir)
			: this(appVirtualDir, appPhysicalSourceDir, appPhysicalTargetDir, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ClientBuildManager" /> class with the specified target directory and compilation parameter.</summary>
		/// <param name="appVirtualDir">The virtual path to the application root.</param>
		/// <param name="appPhysicalSourceDir">The physical path to the application root.</param>
		/// <param name="appPhysicalTargetDir">The target directory for precompilation.</param>
		/// <param name="parameter">Values that determine the precompilation behavior.</param>
		// Token: 0x060063B7 RID: 25527 RVA: 0x0015D4B1 File Offset: 0x0015B6B1
		public ClientBuildManager(string appVirtualDir, string appPhysicalSourceDir, string appPhysicalTargetDir, ClientBuildManagerParameter parameter)
			: this(appVirtualDir, appPhysicalSourceDir, appPhysicalTargetDir, parameter, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ClientBuildManager" /> class by using the specified virtual directory, source directory, target directory, compilation parameter, and type-description provider.</summary>
		/// <param name="appVirtualDir">The virtual path of the application root.</param>
		/// <param name="appPhysicalSourceDir">The physical path of the application root.</param>
		/// <param name="appPhysicalTargetDir">The target directory for precompilation.</param>
		/// <param name="parameter">Values that determine the precompilation behavior.</param>
		/// <param name="typeDescriptionProvider">The type-description provider to use. This parameter is primarily used to support the multi-targeting infrastructure in Visual Studio. It is used to retrieve metadata about types that is filtered for specific versions of the .NET Framework.</param>
		// Token: 0x060063B8 RID: 25528 RVA: 0x0015D4C0 File Offset: 0x0015B6C0
		public ClientBuildManager(string appVirtualDir, string appPhysicalSourceDir, string appPhysicalTargetDir, ClientBuildManagerParameter parameter, TypeDescriptionProvider typeDescriptionProvider)
		{
			if (parameter == null)
			{
				parameter = new ClientBuildManagerParameter();
			}
			this.InitializeCBMTDPBridge(typeDescriptionProvider);
			if (!string.IsNullOrEmpty(appPhysicalTargetDir))
			{
				parameter.PrecompilationFlags |= PrecompilationFlags.Clean;
			}
			this._hostingParameters = new HostingEnvironmentParameters();
			this._hostingParameters.HostingFlags = HostingEnvironmentFlags.DontCallAppInitialize | HostingEnvironmentFlags.ClientBuildManager;
			this._hostingParameters.ClientBuildManagerParameter = parameter;
			this._hostingParameters.PrecompilationTargetPhysicalDirectory = appPhysicalTargetDir;
			if (typeDescriptionProvider != null)
			{
				this._hostingParameters.HostingFlags |= HostingEnvironmentFlags.SupportsMultiTargeting;
			}
			if (appVirtualDir[0] != '/')
			{
				appVirtualDir = "/" + appVirtualDir;
			}
			if (appPhysicalSourceDir == null && appVirtualDir.StartsWith("/IISExpress/", StringComparison.OrdinalIgnoreCase) && appVirtualDir.Length > "/IISExpress/".Length)
			{
				int num = appVirtualDir.IndexOf('/', "/IISExpress/".Length);
				if (num > 0)
				{
					this._hostingParameters.IISExpressVersion = appVirtualDir.Substring("/IISExpress/".Length, num - "/IISExpress/".Length);
					appVirtualDir = appVirtualDir.Substring(num);
				}
			}
			this.Initialize(VirtualPath.CreateNonRelative(appVirtualDir), appPhysicalSourceDir);
		}

		/// <summary>Gets the physical path to the directory used for code generation.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the directory path used for code generation.</returns>
		// Token: 0x17001C30 RID: 7216
		// (get) Token: 0x060063B9 RID: 25529 RVA: 0x0015D5E0 File Offset: 0x0015B7E0
		public string CodeGenDir
		{
			get
			{
				if (this._codeGenDir == null)
				{
					this.EnsureHostCreated();
					this._codeGenDir = this._host.CodeGenDir;
				}
				return this._codeGenDir;
			}
		}

		/// <summary>Gets a value that indicates whether an application domain for compiling ASP.NET Web applications has been created.</summary>
		/// <returns>
		///     <see langword="true" /> if the application domain for compiling ASP.NET Web applications has been created; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001C31 RID: 7217
		// (get) Token: 0x060063BA RID: 25530 RVA: 0x0015D607 File Offset: 0x0015B807
		public bool IsHostCreated
		{
			get
			{
				return this._host != null;
			}
		}

		/// <summary>Creates an object in the application domain of the ASP.NET runtime.</summary>
		/// <param name="type">The type of object to be created.</param>
		/// <param name="failIfExists">
		///       <see langword="true" /> to throw an exception if the object has already been created in the application domain of the ASP.NET runtime; otherwise, <see langword="false" />.</param>
		/// <returns>An object in the application domain of the ASP.NET runtime.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The object already exists in the application domain and <paramref name="failIfExists" /> is <see langword="true" />.</exception>
		// Token: 0x060063BB RID: 25531 RVA: 0x0015D614 File Offset: 0x0015B814
		public IRegisteredObject CreateObject(Type type, bool failIfExists)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.EnsureHostCreated();
			this._host.RegisterAssembly(type.Assembly.FullName, type.Assembly.Location);
			ApplicationManager applicationManager = ApplicationManager.GetApplicationManager();
			return applicationManager.CreateObjectInternal(this._appId, type, this._appHost, failIfExists, this._hostingParameters);
		}

		/// <summary>Gets the directories with files that, when changed, cause the application domain to shut down.</summary>
		/// <returns>A <see cref="T:System.String" /> array containing the top-level directory names.</returns>
		// Token: 0x060063BC RID: 25532 RVA: 0x0015D67C File Offset: 0x0015B87C
		public string[] GetAppDomainShutdownDirectories()
		{
			return FileChangesMonitor.s_dirsToMonitor;
		}

		/// <summary>Compiles application-dependent files, such as files in the App_Code directory, the Global.asax file, resource files, and Web references.</summary>
		// Token: 0x060063BD RID: 25533 RVA: 0x0015D683 File Offset: 0x0015B883
		public void CompileApplicationDependencies()
		{
			this.EnsureHostCreated();
			this._host.CompileApplicationDependencies();
		}

		/// <summary>Gets a collection of browser elements.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> containing browser elements.</returns>
		// Token: 0x060063BE RID: 25534 RVA: 0x0015D696 File Offset: 0x0015B896
		public IDictionary GetBrowserDefinitions()
		{
			this.EnsureHostCreated();
			return this._host.GetBrowserDefinitions();
		}

		/// <summary>Gets the physical path to the generated file for a virtual path. </summary>
		/// <param name="virtualPath">The virtual path of the file to retrieve.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the physical path to the generated file.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is null.</exception>
		// Token: 0x060063BF RID: 25535 RVA: 0x0015D6A9 File Offset: 0x0015B8A9
		public string GetGeneratedSourceFile(string virtualPath)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			this.EnsureHostCreated();
			return this._host.GetGeneratedSourceFile(VirtualPath.CreateTrailingSlash(virtualPath));
		}

		/// <summary>Returns the virtual path of a generated file.</summary>
		/// <param name="filePath">The full physical path to a generated file.</param>
		/// <returns>A <see cref="T:System.String" /> containing the virtual path for <paramref name="filePath" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="filePath" /> is null.</exception>
		// Token: 0x060063C0 RID: 25536 RVA: 0x0015D6D0 File Offset: 0x0015B8D0
		public string GetGeneratedFileVirtualPath(string filePath)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			this.EnsureHostCreated();
			return this._host.GetGeneratedFileVirtualPath(filePath);
		}

		/// <summary>Returns the virtual paths to the App_Code directory and its subdirectories in an ASP.NET application.</summary>
		/// <returns>A <see cref="T:System.String" /> array containing all the virtual paths to code directories in an application.</returns>
		// Token: 0x060063C1 RID: 25537 RVA: 0x0015D6F2 File Offset: 0x0015B8F2
		public string[] GetVirtualCodeDirectories()
		{
			this.EnsureHostCreated();
			return this._host.GetVirtualCodeDirectories();
		}

		/// <summary>Returns an array of the assemblies defined in the Bin directory and the <see langword="&lt;assembly&gt;" /> section of the Web configuration file.</summary>
		/// <param name="virtualPath">The configuration name and path.</param>
		/// <returns>A <see cref="T:System.String" /> array containing paths to code bases in the Bin directory and the <see langword="&lt;assembly&gt;" /> section of the Web configuration file. </returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is null.</exception>
		// Token: 0x060063C2 RID: 25538 RVA: 0x0015D705 File Offset: 0x0015B905
		public string[] GetTopLevelAssemblyReferences(string virtualPath)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			this.EnsureHostCreated();
			return this._host.GetTopLevelAssemblyReferences(VirtualPath.Create(virtualPath));
		}

		/// <summary>Gets information about the compiler type, compiler parameters, and the directory in which to store code files generated from non-code files such as .wsdl files.</summary>
		/// <param name="virtualCodeDir">The directory about which to retrieve information.</param>
		/// <param name="codeDomProviderType">When this method returns, contains the provider type used for code generation and compilation.</param>
		/// <param name="compilerParameters">When this method returns, contains the properties that define how the file will be compiled.</param>
		/// <param name="generatedFilesDir">When this method returns, contains the directory for files generated from non-code files.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualCodeDir" /> is null.</exception>
		// Token: 0x060063C3 RID: 25539 RVA: 0x0015D72C File Offset: 0x0015B92C
		public void GetCodeDirectoryInformation(string virtualCodeDir, out Type codeDomProviderType, out CompilerParameters compilerParameters, out string generatedFilesDir)
		{
			if (virtualCodeDir == null)
			{
				throw new ArgumentNullException("virtualCodeDir");
			}
			this.EnsureHostCreated();
			this._host.GetCodeDirectoryInformation(VirtualPath.CreateTrailingSlash(virtualCodeDir), out codeDomProviderType, out compilerParameters, out generatedFilesDir);
		}

		/// <summary>Returns the compiler type and parameters that are used to build a file represented by a virtual path.</summary>
		/// <param name="virtualPath">The virtual path to the file.</param>
		/// <param name="codeDomProviderType">When this method returns, contains the provider type used for code generation and compilation.</param>
		/// <param name="compilerParameters">When this method returns, contains the properties that define how the file will be compiled.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is null.</exception>
		// Token: 0x060063C4 RID: 25540 RVA: 0x0015D757 File Offset: 0x0015B957
		public void GetCompilerParameters(string virtualPath, out Type codeDomProviderType, out CompilerParameters compilerParameters)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			this.EnsureHostCreated();
			this._host.GetCompilerParams(VirtualPath.Create(virtualPath), out codeDomProviderType, out compilerParameters);
		}

		/// <summary>Returns the codeDOM tree, compiler type, and compiler parameters for a file represented by a virtual path.</summary>
		/// <param name="virtualPath">The virtual path to the file.</param>
		/// <param name="codeDomProviderType">When this method returns, contains the codeDOM provider type used for code generation and compilation.</param>
		/// <param name="compilerParameters">When this method returns, contains the properties that define how the file will be compiled.</param>
		/// <param name="linePragmasTable">When this method returns, contains a dictionary of line pragmas.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeCompileUnit" /> for the given file.</returns>
		// Token: 0x060063C5 RID: 25541 RVA: 0x0015D780 File Offset: 0x0015B980
		public CodeCompileUnit GenerateCodeCompileUnit(string virtualPath, out Type codeDomProviderType, out CompilerParameters compilerParameters, out IDictionary linePragmasTable)
		{
			return this.GenerateCodeCompileUnit(virtualPath, null, out codeDomProviderType, out compilerParameters, out linePragmasTable);
		}

		/// <summary>Returns the contents, codeDOM tree, compiler type, and compiler parameters for a file represented by a virtual path.</summary>
		/// <param name="virtualPath">The virtual path to the file.</param>
		/// <param name="virtualFileString">The contents of the file represented by the <paramref name="virtualPath" /> parameter.</param>
		/// <param name="codeDomProviderType">When this method returns, contains the codeDOM provider type used for code generation and compilation.</param>
		/// <param name="compilerParameters">When this method returns, contains the properties that define how the file represented by the <paramref name="virtualPath" /> parameter will be compiled.</param>
		/// <param name="linePragmasTable">When this method returns, contains a dictionary of line pragmas.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeCompileUnit" /> for the given file.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is null.</exception>
		// Token: 0x060063C6 RID: 25542 RVA: 0x0015D78E File Offset: 0x0015B98E
		public CodeCompileUnit GenerateCodeCompileUnit(string virtualPath, string virtualFileString, out Type codeDomProviderType, out CompilerParameters compilerParameters, out IDictionary linePragmasTable)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			this.EnsureHostCreated();
			return this._host.GenerateCodeCompileUnit(VirtualPath.Create(virtualPath), virtualFileString, out codeDomProviderType, out compilerParameters, out linePragmasTable);
		}

		/// <summary>Generates code from the contents of a file.</summary>
		/// <param name="virtualPath">The virtual path to the file.</param>
		/// <param name="virtualFileString">The contents of the file.</param>
		/// <param name="linePragmasTable">When this method returns, contains a dictionary of line pragmas.</param>
		/// <returns>A <see cref="T:System.String" /> containing the generated code.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is null.</exception>
		// Token: 0x060063C7 RID: 25543 RVA: 0x0015D7BB File Offset: 0x0015B9BB
		public string GenerateCode(string virtualPath, string virtualFileString, out IDictionary linePragmasTable)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			this.EnsureHostCreated();
			return this._host.GenerateCode(VirtualPath.Create(virtualPath), virtualFileString, out linePragmasTable);
		}

		/// <summary>Compiles the file represented by the virtual path and returns its compiled type.</summary>
		/// <param name="virtualPath">The virtual path of the file to compile. </param>
		/// <returns>The <see cref="T:System.Type" /> of the compiled file.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is null.</exception>
		// Token: 0x060063C8 RID: 25544 RVA: 0x0015D7E4 File Offset: 0x0015B9E4
		public Type GetCompiledType(string virtualPath)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			this.EnsureHostCreated();
			string[] compiledTypeAndAssemblyName = this._host.GetCompiledTypeAndAssemblyName(VirtualPath.Create(virtualPath), null);
			if (compiledTypeAndAssemblyName == null)
			{
				return null;
			}
			Assembly assembly = Assembly.LoadFrom(compiledTypeAndAssemblyName[1]);
			return assembly.GetType(compiledTypeAndAssemblyName[0]);
		}

		/// <summary>Compiles the file represented by the virtual path.</summary>
		/// <param name="virtualPath">The path to the file to be compiled.</param>
		// Token: 0x060063C9 RID: 25545 RVA: 0x0015D831 File Offset: 0x0015BA31
		public void CompileFile(string virtualPath)
		{
			this.CompileFile(virtualPath, null);
		}

		/// <summary>Compiles the file represented by the virtual path and provides a callback class to receive status information about the build.</summary>
		/// <param name="virtualPath">The path to the file to be compiled.</param>
		/// <param name="callback">The object to receive status information from compilation.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is null.</exception>
		// Token: 0x060063CA RID: 25546 RVA: 0x0015D83C File Offset: 0x0015BA3C
		public void CompileFile(string virtualPath, ClientBuildManagerCallback callback)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			try
			{
				this.EnsureHostCreated();
				this._host.GetCompiledTypeAndAssemblyName(VirtualPath.Create(virtualPath), callback);
			}
			finally
			{
				if (callback != null)
				{
					RemotingServices.Disconnect(callback);
				}
			}
		}

		/// <summary>Indicates whether an assembly is a code assembly.</summary>
		/// <param name="assemblyName">The name of the assembly to be identified as a code assembly.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="assemblyName" /> parameter matches one of the generated code assemblies; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="assemblyName" /> is null.</exception>
		// Token: 0x060063CB RID: 25547 RVA: 0x0015D890 File Offset: 0x0015BA90
		public bool IsCodeAssembly(string assemblyName)
		{
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			this.EnsureHostCreated();
			return this._host.IsCodeAssembly(assemblyName);
		}

		/// <summary>Unloads the application domain for compiling ASP.NET Web applications.</summary>
		/// <returns>
		///     <see langword="true" /> if the application domain is unloaded; otherwise, <see langword="false" />.</returns>
		// Token: 0x060063CC RID: 25548 RVA: 0x0015D8C0 File Offset: 0x0015BAC0
		public bool Unload()
		{
			BuildManagerHost host = this._host;
			if (host != null)
			{
				this._host = null;
				return host.UnloadAppDomain();
			}
			return false;
		}

		/// <summary>Precompiles an ASP.NET application.</summary>
		// Token: 0x060063CD RID: 25549 RVA: 0x0015D8E6 File Offset: 0x0015BAE6
		public void PrecompileApplication()
		{
			this.PrecompileApplication(null);
		}

		/// <summary>Precompiles an ASP.NET application and provides a callback method to receive status information about the build.</summary>
		/// <param name="callback">A <see cref="T:System.Web.Compilation.ClientBuildManagerCallback" /> containing the method to call when reporting the result of compilation.</param>
		// Token: 0x060063CE RID: 25550 RVA: 0x0015D8EF File Offset: 0x0015BAEF
		public void PrecompileApplication(ClientBuildManagerCallback callback)
		{
			this.PrecompileApplication(callback, false);
		}

		/// <summary>Precompiles an ASP.NET application, provides a callback method to receive status information about the build, and indicates whether to create a clean build.</summary>
		/// <param name="callback">A <see cref="T:System.Web.Compilation.ClientBuildManagerCallback" /> containing the method to call when reporting the result of compilation.</param>
		/// <param name="forceCleanBuild">
		///       <see langword="true" /> to perform a clean build, which will first delete all object and intermediate files; <see langword="false" /> to rebuild only those files that have changed. Set to true if there is a chance that a dependency might not be picked up by the build environment.</param>
		// Token: 0x060063CF RID: 25551 RVA: 0x0015D8FC File Offset: 0x0015BAFC
		public void PrecompileApplication(ClientBuildManagerCallback callback, bool forceCleanBuild)
		{
			PrecompilationFlags precompilationFlags = this._hostingParameters.ClientBuildManagerParameter.PrecompilationFlags;
			if (forceCleanBuild)
			{
				this._waitForCallBack = this._host != null;
				this.Unload();
				this._hostingParameters.ClientBuildManagerParameter.PrecompilationFlags = precompilationFlags | PrecompilationFlags.Clean;
				this.WaitForCallBack();
			}
			try
			{
				this.EnsureHostCreated();
				this._host.PrecompileApp(callback, this._hostingParameters.ClientBuildManagerParameter.ExcludedVirtualPaths);
			}
			finally
			{
				if (forceCleanBuild)
				{
					this._hostingParameters.ClientBuildManagerParameter.PrecompilationFlags = precompilationFlags;
				}
				if (callback != null)
				{
					RemotingServices.Disconnect(callback);
				}
			}
		}

		// Token: 0x060063D0 RID: 25552 RVA: 0x0015D9A0 File Offset: 0x0015BBA0
		private void WaitForCallBack()
		{
			int num = 0;
			while (this._waitForCallBack && num <= 50)
			{
				Thread.Sleep(200);
				num++;
			}
			bool waitForCallBack = this._waitForCallBack;
		}

		/// <summary>Gives the application domain an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		// Token: 0x060063D1 RID: 25553 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x060063D2 RID: 25554 RVA: 0x0015D9D4 File Offset: 0x0015BBD4
		internal void Initialize(VirtualPath virtualPath, string physicalPath)
		{
			this._virtualPath = virtualPath;
			this._physicalPath = FileUtil.FixUpPhysicalDirectory(physicalPath);
			this._onAppDomainUnloadedCallback = new WaitCallback(this.OnAppDomainUnloadedCallback);
			this._onAppDomainShutdown = new WaitCallback(this.OnAppDomainShutdownCallback);
			this._installPath = RuntimeEnvironment.GetRuntimeDirectory();
		}

		// Token: 0x060063D3 RID: 25555 RVA: 0x0015DA24 File Offset: 0x0015BC24
		private void EnsureHostCreated()
		{
			if (this._host == null)
			{
				object @lock = this._lock;
				lock (@lock)
				{
					if (this._host == null)
					{
						this.CreateHost();
					}
				}
			}
			if (this._hostCreationException != null)
			{
				throw new HttpException(this._hostCreationException.Message, this._hostCreationException);
			}
		}

		// Token: 0x060063D4 RID: 25556 RVA: 0x0015DA94 File Offset: 0x0015BC94
		private void CreateHost()
		{
			this._hostCreationPending = true;
			BuildManagerHost buildManagerHost = null;
			try
			{
				ApplicationManager applicationManager = ApplicationManager.GetApplicationManager();
				string text;
				IApplicationHost applicationHost;
				buildManagerHost = (BuildManagerHost)applicationManager.CreateObjectWithDefaultAppHostAndAppId(this._physicalPath, this._virtualPath, typeof(BuildManagerHost), false, this._hostingParameters, out text, out applicationHost);
				buildManagerHost.AddPendingCall();
				buildManagerHost.Configure(this);
				this._host = buildManagerHost;
				this._appId = text;
				this._appHost = applicationHost;
				this._hostCreationException = this._host.InitializationException;
			}
			catch (Exception ex)
			{
				this._hostCreationException = ex;
				this._host = buildManagerHost;
			}
			finally
			{
				this._hostCreationPending = false;
				if (buildManagerHost != null)
				{
					if (this.AppDomainStarted != null)
					{
						this.AppDomainStarted(this, EventArgs.Empty);
					}
					buildManagerHost.RemovePendingCall();
				}
			}
		}

		// Token: 0x060063D5 RID: 25557 RVA: 0x0015DB6C File Offset: 0x0015BD6C
		internal void OnAppDomainUnloaded(ApplicationShutdownReason reason)
		{
			this._reason = reason;
			this._waitForCallBack = false;
			ThreadPool.QueueUserWorkItem(this._onAppDomainUnloadedCallback);
		}

		// Token: 0x060063D6 RID: 25558 RVA: 0x0015DB88 File Offset: 0x0015BD88
		internal void ResetHost()
		{
			object @lock = this._lock;
			lock (@lock)
			{
				this._host = null;
				this._hostCreationException = null;
			}
		}

		// Token: 0x060063D7 RID: 25559 RVA: 0x0015DBD0 File Offset: 0x0015BDD0
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private void OnAppDomainUnloadedCallback(object unused)
		{
			if (this.AppDomainUnloaded != null)
			{
				this.AppDomainUnloaded(this, new BuildManagerHostUnloadEventArgs(this._reason));
			}
		}

		// Token: 0x060063D8 RID: 25560 RVA: 0x0015DBF1 File Offset: 0x0015BDF1
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private void OnAppDomainShutdownCallback(object o)
		{
			if (this.AppDomainShutdown != null)
			{
				this.AppDomainShutdown(this, new BuildManagerHostUnloadEventArgs((ApplicationShutdownReason)o));
			}
		}

		// Token: 0x060063D9 RID: 25561 RVA: 0x0015DC12 File Offset: 0x0015BE12
		internal void OnAppDomainShutdown(ApplicationShutdownReason reason)
		{
			ThreadPool.QueueUserWorkItem(this._onAppDomainShutdown, reason);
		}

		// Token: 0x060063DA RID: 25562 RVA: 0x0015DC26 File Offset: 0x0015BE26
		private void InitializeCBMTDPBridge(TypeDescriptionProvider typeDescriptionProvider)
		{
			if (typeDescriptionProvider == null)
			{
				return;
			}
			this._cbmTdpBridge = new ClientBuildManagerTypeDescriptionProviderBridge(typeDescriptionProvider);
		}

		// Token: 0x17001C32 RID: 7218
		// (get) Token: 0x060063DB RID: 25563 RVA: 0x0015DC38 File Offset: 0x0015BE38
		internal ClientBuildManagerTypeDescriptionProviderBridge CBMTypeDescriptionProviderBridge
		{
			get
			{
				return this._cbmTdpBridge;
			}
		}

		/// <summary>Terminates the current ASP.NET application.</summary>
		// Token: 0x060063DC RID: 25564 RVA: 0x0015DC40 File Offset: 0x0015BE40
		void IDisposable.Dispose()
		{
			this.Unload();
		}

		// Token: 0x040033A3 RID: 13219
		private VirtualPath _virtualPath;

		// Token: 0x040033A4 RID: 13220
		private string _physicalPath;

		// Token: 0x040033A5 RID: 13221
		private string _installPath;

		// Token: 0x040033A6 RID: 13222
		private string _appId;

		// Token: 0x040033A7 RID: 13223
		private IApplicationHost _appHost;

		// Token: 0x040033A8 RID: 13224
		private string _codeGenDir;

		// Token: 0x040033A9 RID: 13225
		private HostingEnvironmentParameters _hostingParameters;

		// Token: 0x040033AA RID: 13226
		private ClientBuildManagerTypeDescriptionProviderBridge _cbmTdpBridge;

		// Token: 0x040033AB RID: 13227
		private WaitCallback _onAppDomainUnloadedCallback;

		// Token: 0x040033AC RID: 13228
		private WaitCallback _onAppDomainShutdown;

		// Token: 0x040033AD RID: 13229
		private ApplicationShutdownReason _reason;

		// Token: 0x040033AE RID: 13230
		private BuildManagerHost _host;

		// Token: 0x040033AF RID: 13231
		private Exception _hostCreationException;

		// Token: 0x040033B0 RID: 13232
		private bool _hostCreationPending;

		// Token: 0x040033B4 RID: 13236
		private object _lock = new object();

		// Token: 0x040033B5 RID: 13237
		private bool _waitForCallBack;

		// Token: 0x040033B6 RID: 13238
		private const string IISExpressPrefix = "/IISExpress/";
	}
}
