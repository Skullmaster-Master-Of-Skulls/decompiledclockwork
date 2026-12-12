using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Defines configuration settings that are used to support the compilation infrastructure of Web applications. This class cannot be inherited.</summary>
	// Token: 0x020006C2 RID: 1730
	public sealed class CompilationSection : ConfigurationSection
	{
		// Token: 0x0600535E RID: 21342 RVA: 0x00124BF0 File Offset: 0x00122DF0
		static CompilationSection()
		{
			CompilationSection._properties.Add(CompilationSection._propTempDirectory);
			CompilationSection._properties.Add(CompilationSection._propDebug);
			CompilationSection._properties.Add(CompilationSection._propStrict);
			CompilationSection._properties.Add(CompilationSection._propExplicit);
			CompilationSection._properties.Add(CompilationSection._propBatch);
			CompilationSection._properties.Add(CompilationSection._propOptimizeCompilations);
			CompilationSection._properties.Add(CompilationSection._propBatchTimeout);
			CompilationSection._properties.Add(CompilationSection._propMaxBatchSize);
			CompilationSection._properties.Add(CompilationSection._propMaxBatchGeneratedFileSize);
			CompilationSection._properties.Add(CompilationSection._propNumRecompilesBeforeAppRestart);
			CompilationSection._properties.Add(CompilationSection._propDefaultLanguage);
			CompilationSection._properties.Add(CompilationSection._propTargetFramework);
			CompilationSection._properties.Add(CompilationSection._propCompilers);
			CompilationSection._properties.Add(CompilationSection._propAssemblies);
			CompilationSection._properties.Add(CompilationSection._propBuildProviders);
			CompilationSection._properties.Add(CompilationSection._propFolderLevelBuildProviders);
			CompilationSection._properties.Add(CompilationSection._propExpressionBuilders);
			CompilationSection._properties.Add(CompilationSection._propUrlLinePragmas);
			CompilationSection._properties.Add(CompilationSection._propCodeSubDirs);
			CompilationSection._properties.Add(CompilationSection._propAssemblyPreprocessorType);
			CompilationSection._properties.Add(CompilationSection._propEnablePrefetchOptimization);
			CompilationSection._properties.Add(CompilationSection._propProfileGuidedOptimizations);
			CompilationSection._properties.Add(CompilationSection._propControlBuilderInterceptorType);
			CompilationSection._properties.Add(CompilationSection._propDisableObsoleteWarnings);
			CompilationSection._properties.Add(CompilationSection._propMaxConcurrentCompilations);
		}

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x06005360 RID: 21344 RVA: 0x001250B1 File Offset: 0x001232B1
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CompilationSection._properties;
			}
		}

		// Token: 0x06005361 RID: 21345 RVA: 0x001250B8 File Offset: 0x001232B8
		protected override object GetRuntimeObject()
		{
			this._isRuntimeObject = true;
			return base.GetRuntimeObject();
		}

		/// <summary>Gets or sets a value that specifies the directory to use for temporary file storage during compilation.</summary>
		/// <returns>A value specifying the directory to use for temporary file storage during compilation.</returns>
		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x06005362 RID: 21346 RVA: 0x001250C7 File Offset: 0x001232C7
		// (set) Token: 0x06005363 RID: 21347 RVA: 0x001250D9 File Offset: 0x001232D9
		[ConfigurationProperty("tempDirectory", DefaultValue = "")]
		public string TempDirectory
		{
			get
			{
				return (string)base[CompilationSection._propTempDirectory];
			}
			set
			{
				base[CompilationSection._propTempDirectory] = value;
			}
		}

		// Token: 0x06005364 RID: 21348 RVA: 0x001250E8 File Offset: 0x001232E8
		internal void GetTempDirectoryErrorInfo(out string tempDirAttribName, out string configFileName, out int configLineNumber)
		{
			tempDirAttribName = "tempDirectory";
			configFileName = base.ElementInformation.Properties["tempDirectory"].Source;
			configLineNumber = base.ElementInformation.Properties["tempDirectory"].LineNumber;
		}

		/// <summary>Gets or sets a value specifying whether to compile release binaries or debug binaries. </summary>
		/// <returns>
		///     <see langword="true" /> if debug binaries will be used for compilation; otherwise, <see langword="false" />. <see langword="false" /> specifies that release binaries will be used for compilation. The default is <see langword="false" />.</returns>
		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x06005365 RID: 21349 RVA: 0x00125134 File Offset: 0x00123334
		// (set) Token: 0x06005366 RID: 21350 RVA: 0x00125146 File Offset: 0x00123346
		[ConfigurationProperty("debug", DefaultValue = false)]
		public bool Debug
		{
			get
			{
				return (bool)base[CompilationSection._propDebug];
			}
			set
			{
				base[CompilationSection._propDebug] = value;
			}
		}

		/// <summary>Gets or sets the Visual Basic <see langword="strict" /> compile option.</summary>
		/// <returns>
		///     <see langword="true" /> if the Visual Basic <see langword="strict" /> compile option is used; otherwise, <see langword="false" />. The default is <see langword="true" />. </returns>
		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x06005367 RID: 21351 RVA: 0x00125159 File Offset: 0x00123359
		// (set) Token: 0x06005368 RID: 21352 RVA: 0x0012516B File Offset: 0x0012336B
		[ConfigurationProperty("strict", DefaultValue = false)]
		public bool Strict
		{
			get
			{
				return (bool)base[CompilationSection._propStrict];
			}
			set
			{
				base[CompilationSection._propStrict] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the Microsoft Visual Basic <see langword="explicit" /> compile option.</summary>
		/// <returns>
		///     <see langword="true" /> if the Visual Basic <see langword="explicit" /> compile option is enabled; otherwise, <see langword="false" />. <see langword="false" /> specifies that the Visual Basic <see langword="explicit" /> compile option is disabled. The default is <see langword="true" />.</returns>
		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x06005369 RID: 21353 RVA: 0x0012517E File Offset: 0x0012337E
		// (set) Token: 0x0600536A RID: 21354 RVA: 0x00125190 File Offset: 0x00123390
		[ConfigurationProperty("explicit", DefaultValue = true)]
		public bool Explicit
		{
			get
			{
				return (bool)base[CompilationSection._propExplicit];
			}
			set
			{
				base[CompilationSection._propExplicit] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether batch compilation is attempted.</summary>
		/// <returns>
		///     <see langword="true" /> if batch compilation is attempted; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x0600536B RID: 21355 RVA: 0x001251A3 File Offset: 0x001233A3
		// (set) Token: 0x0600536C RID: 21356 RVA: 0x001251B5 File Offset: 0x001233B5
		[ConfigurationProperty("batch", DefaultValue = true)]
		public bool Batch
		{
			get
			{
				return (bool)base[CompilationSection._propBatch];
			}
			set
			{
				base[CompilationSection._propBatch] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the compilation must be optimized.</summary>
		/// <returns>
		///     <see langword="true" /> if the compilation must be optimized; otherwise, <see langword="false" />. The default is <see langword="false" />. </returns>
		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x0600536D RID: 21357 RVA: 0x001251C8 File Offset: 0x001233C8
		// (set) Token: 0x0600536E RID: 21358 RVA: 0x001251DA File Offset: 0x001233DA
		[ConfigurationProperty("optimizeCompilations", DefaultValue = false)]
		public bool OptimizeCompilations
		{
			get
			{
				return (bool)base[CompilationSection._propOptimizeCompilations];
			}
			set
			{
				base[CompilationSection._propOptimizeCompilations] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether instructions to the compiler use physical paths or URLs.</summary>
		/// <returns>
		///     <see langword="true" /> if instructions to the compiler use URLs rather than physical paths; otherwise, <see langword="false" />. The default is <see langword="false" />. </returns>
		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x001251ED File Offset: 0x001233ED
		// (set) Token: 0x06005370 RID: 21360 RVA: 0x001251FF File Offset: 0x001233FF
		[ConfigurationProperty("urlLinePragmas", DefaultValue = false)]
		public bool UrlLinePragmas
		{
			get
			{
				return (bool)base[CompilationSection._propUrlLinePragmas];
			}
			set
			{
				base[CompilationSection._propUrlLinePragmas] = value;
			}
		}

		/// <summary>Gets or sets the time-out period, in seconds, for batch compilation.</summary>
		/// <returns>A value indicating the amount of time in seconds granted for batch compilation to occur.  </returns>
		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x06005371 RID: 21361 RVA: 0x00125212 File Offset: 0x00123412
		// (set) Token: 0x06005372 RID: 21362 RVA: 0x00125224 File Offset: 0x00123424
		[ConfigurationProperty("batchTimeout", DefaultValue = "00:15:00")]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(TimeSpanSecondsOrInfiniteConverter))]
		public TimeSpan BatchTimeout
		{
			get
			{
				return (TimeSpan)base[CompilationSection._propBatchTimeout];
			}
			set
			{
				base[CompilationSection._propBatchTimeout] = value;
			}
		}

		/// <summary>Gets or sets the maximum number of pages per batched compilation.</summary>
		/// <returns>An integer value indicating the maximum number of pages that will be compiled into a single batch. The default number of pages is 1000.</returns>
		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x06005373 RID: 21363 RVA: 0x00125237 File Offset: 0x00123437
		// (set) Token: 0x06005374 RID: 21364 RVA: 0x00125249 File Offset: 0x00123449
		[ConfigurationProperty("maxBatchSize", DefaultValue = 1000)]
		public int MaxBatchSize
		{
			get
			{
				return (int)base[CompilationSection._propMaxBatchSize];
			}
			set
			{
				base[CompilationSection._propMaxBatchSize] = value;
			}
		}

		/// <summary>Gets or sets the maximum combined size of the generated source files per batched compilation.</summary>
		/// <returns>An integer value indicating the maximum combined size of the generated source files per batched compilation.</returns>
		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x06005375 RID: 21365 RVA: 0x0012525C File Offset: 0x0012345C
		// (set) Token: 0x06005376 RID: 21366 RVA: 0x0012526E File Offset: 0x0012346E
		[ConfigurationProperty("maxBatchGeneratedFileSize", DefaultValue = 1000)]
		public int MaxBatchGeneratedFileSize
		{
			get
			{
				return (int)base[CompilationSection._propMaxBatchGeneratedFileSize];
			}
			set
			{
				base[CompilationSection._propMaxBatchGeneratedFileSize] = value;
			}
		}

		/// <summary>Gets or sets the number of dynamic recompiles of resources that can occur before the application restarts.</summary>
		/// <returns>A value indicating the number of dynamic recompiles of resources that can occur before the application restarts. The default is 15 recompilations.</returns>
		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x06005377 RID: 21367 RVA: 0x00125281 File Offset: 0x00123481
		// (set) Token: 0x06005378 RID: 21368 RVA: 0x00125293 File Offset: 0x00123493
		[ConfigurationProperty("numRecompilesBeforeAppRestart", DefaultValue = 15)]
		public int NumRecompilesBeforeAppRestart
		{
			get
			{
				return (int)base[CompilationSection._propNumRecompilesBeforeAppRestart];
			}
			set
			{
				base[CompilationSection._propNumRecompilesBeforeAppRestart] = value;
			}
		}

		/// <summary>Gets or sets the default programming language to use in dynamic-compilation files.</summary>
		/// <returns>A value specifying the default programming language to use in dynamic-compilation files.</returns>
		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x06005379 RID: 21369 RVA: 0x001252A6 File Offset: 0x001234A6
		// (set) Token: 0x0600537A RID: 21370 RVA: 0x001252B8 File Offset: 0x001234B8
		[ConfigurationProperty("defaultLanguage", DefaultValue = "vb")]
		public string DefaultLanguage
		{
			get
			{
				return (string)base[CompilationSection._propDefaultLanguage];
			}
			set
			{
				base[CompilationSection._propDefaultLanguage] = value;
			}
		}

		/// <summary>Gets or sets the version of the .NET Framework that the Web site targets. </summary>
		/// <returns>The version of the .NET Framework that the Web site targets. The default value is <see langword="null" />.</returns>
		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x0600537B RID: 21371 RVA: 0x001252C6 File Offset: 0x001234C6
		// (set) Token: 0x0600537C RID: 21372 RVA: 0x001252D8 File Offset: 0x001234D8
		[ConfigurationProperty("targetFramework", DefaultValue = null)]
		public string TargetFramework
		{
			get
			{
				return (string)base[CompilationSection._propTargetFramework];
			}
			set
			{
				base[CompilationSection._propTargetFramework] = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CompilerCollection" /> collection of the <see cref="T:System.Web.Configuration.CompilationSection" /> class.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.CompilerCollection" /> collection that contains a collection of <see cref="T:System.Web.Configuration.Compiler" /> objects.</returns>
		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x0600537D RID: 21373 RVA: 0x001252E6 File Offset: 0x001234E6
		[ConfigurationProperty("compilers")]
		public CompilerCollection Compilers
		{
			get
			{
				return (CompilerCollection)base[CompilationSection._propCompilers];
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.AssemblyCollection" /> of the <see cref="T:System.Web.Configuration.CompilationSection" />.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.AssemblyCollection" /> that contains the assembly objects used during compilation of an ASP.NET resource.</returns>
		// Token: 0x170017C9 RID: 6089
		// (get) Token: 0x0600537E RID: 21374 RVA: 0x001252F8 File Offset: 0x001234F8
		[ConfigurationProperty("assemblies")]
		public AssemblyCollection Assemblies
		{
			get
			{
				if (this._isRuntimeObject || BuildManagerHost.InClientBuildManager)
				{
					this.EnsureReferenceSet();
				}
				return this.GetAssembliesCollection();
			}
		}

		// Token: 0x0600537F RID: 21375 RVA: 0x00125315 File Offset: 0x00123515
		private AssemblyCollection GetAssembliesCollection()
		{
			return (AssemblyCollection)base[CompilationSection._propAssemblies];
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.BuildProviderCollection" />  collection of the <see cref="T:System.Web.Configuration.CompilationSection" /> class.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.BuildProviderCollection" /> that contains the build providers used during a compilation.</returns>
		// Token: 0x170017CA RID: 6090
		// (get) Token: 0x06005380 RID: 21376 RVA: 0x00125327 File Offset: 0x00123527
		[ConfigurationProperty("buildProviders")]
		public BuildProviderCollection BuildProviders
		{
			get
			{
				return (BuildProviderCollection)base[CompilationSection._propBuildProviders];
			}
		}

		// Token: 0x06005381 RID: 21377 RVA: 0x00125339 File Offset: 0x00123539
		private FolderLevelBuildProviderCollection GetFolderLevelBuildProviders()
		{
			return (FolderLevelBuildProviderCollection)base[CompilationSection._propFolderLevelBuildProviders];
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FolderLevelBuildProviderCollection" /> collection of the <see cref="T:System.Web.Configuration.CompilationSection" /> class, which represents the build providers that are used during compilation.</summary>
		/// <returns>The build providers that are used during compilation.</returns>
		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x06005382 RID: 21378 RVA: 0x0012534B File Offset: 0x0012354B
		[ConfigurationProperty("folderLevelBuildProviders")]
		public FolderLevelBuildProviderCollection FolderLevelBuildProviders
		{
			get
			{
				return this.GetFolderLevelBuildProviders();
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> of the <see cref="T:System.Web.Configuration.CompilationSection" />.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.ExpressionBuilderCollection" /> that contains <see cref="T:System.Web.Configuration.ExpressionBuilder" /> objects.</returns>
		// Token: 0x170017CC RID: 6092
		// (get) Token: 0x06005383 RID: 21379 RVA: 0x00125353 File Offset: 0x00123553
		[ConfigurationProperty("expressionBuilders")]
		public ExpressionBuilderCollection ExpressionBuilders
		{
			get
			{
				return (ExpressionBuilderCollection)base[CompilationSection._propExpressionBuilders];
			}
		}

		/// <summary>Gets or sets a value specifying a post-process compilation step for an assembly.</summary>
		/// <returns>A string value specifying the post-process compilation step for an assembly.</returns>
		// Token: 0x170017CD RID: 6093
		// (get) Token: 0x06005384 RID: 21380 RVA: 0x00125365 File Offset: 0x00123565
		// (set) Token: 0x06005385 RID: 21381 RVA: 0x00125377 File Offset: 0x00123577
		[ConfigurationProperty("assemblyPostProcessorType", DefaultValue = "")]
		public string AssemblyPostProcessorType
		{
			get
			{
				return (string)base[CompilationSection._propAssemblyPreprocessorType];
			}
			set
			{
				base[CompilationSection._propAssemblyPreprocessorType] = value;
			}
		}

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x06005386 RID: 21382 RVA: 0x00125388 File Offset: 0x00123588
		internal Type AssemblyPostProcessorTypeInternal
		{
			get
			{
				if (this._assemblyPostProcessorType == null && !string.IsNullOrEmpty(this.AssemblyPostProcessorType))
				{
					lock (this)
					{
						if (this._assemblyPostProcessorType == null)
						{
							if (!HttpRuntime.HasUnmanagedPermission())
							{
								throw new ConfigurationErrorsException(SR.GetString("Insufficient_trust_for_attribute", new object[] { "assemblyPostProcessorType" }), base.ElementInformation.Properties["assemblyPostProcessorType"].Source, base.ElementInformation.Properties["assemblyPostProcessorType"].LineNumber);
							}
							Type type = ConfigUtil.GetType(this.AssemblyPostProcessorType, "assemblyPostProcessorType", this);
							ConfigUtil.CheckBaseType(typeof(IAssemblyPostProcessor), type, "assemblyPostProcessorType", this);
							this._assemblyPostProcessorType = type;
						}
					}
				}
				return this._assemblyPostProcessorType;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CodeSubDirectoriesCollection" /> of the <see cref="T:System.Web.Configuration.CompilationSection" />.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.CodeSubDirectoriesCollection" /> collection that contains an ordered collection of subdirectories containing files compiled at run time.</returns>
		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x06005387 RID: 21383 RVA: 0x00125480 File Offset: 0x00123680
		[ConfigurationProperty("codeSubDirectories")]
		public CodeSubDirectoriesCollection CodeSubDirectories
		{
			get
			{
				return (CodeSubDirectoriesCollection)base[CompilationSection._propCodeSubDirs];
			}
		}

		/// <summary>Gets or sets a value that indicates whether an ASP.NET application can take advantage of Windows 8 prefetch functionality.</summary>
		/// <returns>
		///     <see langword="true" /> if an ASP.NET application can take advantage of Windows 8 prefetch functionality; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x00125492 File Offset: 0x00123692
		// (set) Token: 0x06005389 RID: 21385 RVA: 0x001254A4 File Offset: 0x001236A4
		[ConfigurationProperty("enablePrefetchOptimization", DefaultValue = false)]
		public bool EnablePrefetchOptimization
		{
			get
			{
				return (bool)base[CompilationSection._propEnablePrefetchOptimization];
			}
			set
			{
				base[CompilationSection._propEnablePrefetchOptimization] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the application is optimized for the deployed environment.</summary>
		/// <returns>A value that indicates whether the application is optimized for the deployed environment.</returns>
		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x0600538A RID: 21386 RVA: 0x001254B7 File Offset: 0x001236B7
		// (set) Token: 0x0600538B RID: 21387 RVA: 0x001254C9 File Offset: 0x001236C9
		[ConfigurationProperty("profileGuidedOptimizations", DefaultValue = ProfileGuidedOptimizationsFlags.All)]
		public ProfileGuidedOptimizationsFlags ProfileGuidedOptimizations
		{
			get
			{
				return (ProfileGuidedOptimizationsFlags)base[CompilationSection._propProfileGuidedOptimizations];
			}
			set
			{
				base[CompilationSection._propProfileGuidedOptimizations] = value;
			}
		}

		/// <summary>Gets or sets a string representing the object type used to intercept a <see cref="T:System.Web.UI.ControlBuilder" /> object and configure a container.</summary>
		/// <returns>A string representing the object type used to intercept a <see cref="T:System.Web.UI.ControlBuilder" /> object.</returns>
		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x0600538C RID: 21388 RVA: 0x001254DC File Offset: 0x001236DC
		// (set) Token: 0x0600538D RID: 21389 RVA: 0x001254EE File Offset: 0x001236EE
		[ConfigurationProperty("controlBuilderInterceptorType", DefaultValue = "")]
		public string ControlBuilderInterceptorType
		{
			get
			{
				return (string)base[CompilationSection._propControlBuilderInterceptorType];
			}
			set
			{
				base[CompilationSection._propControlBuilderInterceptorType] = value;
			}
		}

		/// <summary>Gets or sets whether the "disableObsoleteWarnings" configuration value in the Compilation section is set.</summary>
		/// <returns>
		///     <see langword="true" /> if the "disableObsoleteWarnings" configuration value in the Compilation section is set; otherwise, <see langword="false" />.</returns>
		// Token: 0x170017D3 RID: 6099
		// (get) Token: 0x0600538E RID: 21390 RVA: 0x001254FC File Offset: 0x001236FC
		// (set) Token: 0x0600538F RID: 21391 RVA: 0x0012550E File Offset: 0x0012370E
		[ConfigurationProperty("disableObsoleteWarnings", DefaultValue = true)]
		public bool DisableObsoleteWarnings
		{
			get
			{
				return (bool)base[CompilationSection._propDisableObsoleteWarnings];
			}
			set
			{
				base[CompilationSection._propDisableObsoleteWarnings] = value;
			}
		}

		/// <summary>Gets or sets whether the " maxConcurrentCompilations" configuration value in the Compilation section is set.</summary>
		/// <returns>
		///     <see langword="true" /> if the " maxConcurrentCompilations" configuration value in the Compilation section is set; otherwise, <see langword="false" />.</returns>
		// Token: 0x170017D4 RID: 6100
		// (get) Token: 0x06005390 RID: 21392 RVA: 0x00125521 File Offset: 0x00123721
		// (set) Token: 0x06005391 RID: 21393 RVA: 0x00125533 File Offset: 0x00123733
		[ConfigurationProperty("maxConcurrentCompilations", DefaultValue = 1)]
		public int MaxConcurrentCompilations
		{
			get
			{
				return (int)base[CompilationSection._propMaxConcurrentCompilations];
			}
			set
			{
				base[CompilationSection._propMaxConcurrentCompilations] = value;
			}
		}

		// Token: 0x06005392 RID: 21394 RVA: 0x00125548 File Offset: 0x00123748
		private void EnsureCompilerCacheInit()
		{
			if (this._compilerLanguages == null)
			{
				lock (this)
				{
					if (this._compilerLanguages == null)
					{
						Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
						this._compilerExtensions = new Hashtable(StringComparer.OrdinalIgnoreCase);
						foreach (object obj in this.Compilers)
						{
							Compiler compiler = (Compiler)obj;
							string[] array = compiler.Language.Split(new char[] { ';' });
							string[] array2 = compiler.Extension.Split(new char[] { ';' });
							foreach (string text in array)
							{
								hashtable[text] = compiler;
							}
							foreach (string text2 in array2)
							{
								this._compilerExtensions[text2] = compiler;
							}
						}
						this._compilerLanguages = hashtable;
					}
				}
			}
		}

		// Token: 0x06005393 RID: 21395 RVA: 0x00125688 File Offset: 0x00123888
		internal CompilerType GetCompilerInfoFromExtension(string extension, bool throwOnFail)
		{
			this.EnsureCompilerCacheInit();
			object obj = this._compilerExtensions[extension];
			Compiler compiler = obj as Compiler;
			CompilerType compilerType;
			if (compiler != null)
			{
				compilerType = compiler.CompilerTypeInternal;
				this._compilerExtensions[extension] = compilerType;
			}
			else
			{
				compilerType = obj as CompilerType;
			}
			if (compilerType == null && CodeDomProvider.IsDefinedExtension(extension))
			{
				string languageFromExtension = CodeDomProvider.GetLanguageFromExtension(extension);
				CompilerInfo compilerInfo = CodeDomProvider.GetCompilerInfo(languageFromExtension);
				compilerType = new CompilerType(compilerInfo.CodeDomProviderType, compilerInfo.CreateDefaultCompilerParameters());
				this._compilerExtensions[extension] = compilerType;
			}
			if (compilerType != null)
			{
				compilerType = compilerType.Clone();
				compilerType.CompilerParameters.IncludeDebugInformation = this.Debug;
				return compilerType;
			}
			if (!throwOnFail)
			{
				return null;
			}
			throw new HttpException(SR.GetString("Invalid_lang_extension", new object[] { extension }));
		}

		// Token: 0x06005394 RID: 21396 RVA: 0x00125748 File Offset: 0x00123948
		internal CompilerType GetCompilerInfoFromLanguage(string language)
		{
			this.EnsureCompilerCacheInit();
			object obj = this._compilerLanguages[language];
			Compiler compiler = obj as Compiler;
			CompilerType compilerType;
			if (compiler != null)
			{
				compilerType = compiler.CompilerTypeInternal;
				this._compilerLanguages[language] = compilerType;
			}
			else
			{
				compilerType = obj as CompilerType;
			}
			if (compilerType == null && CodeDomProvider.IsDefinedLanguage(language))
			{
				CompilerInfo compilerInfo = CodeDomProvider.GetCompilerInfo(language);
				compilerType = new CompilerType(compilerInfo.CodeDomProviderType, compilerInfo.CreateDefaultCompilerParameters());
				this._compilerLanguages[language] = compilerType;
			}
			if (compilerType == null)
			{
				throw new HttpException(SR.GetString("Invalid_lang", new object[] { language }));
			}
			CompilationUtil.CheckCompilerOptionsAllowed(compilerType.CompilerParameters.CompilerOptions, true, null, 0);
			compilerType = compilerType.Clone();
			compilerType.CompilerParameters.IncludeDebugInformation = this.Debug;
			return compilerType;
		}

		// Token: 0x06005395 RID: 21397 RVA: 0x0012580C File Offset: 0x00123A0C
		private void EnsureReferenceSet()
		{
			if (!this._referenceSet)
			{
				foreach (object obj in this.GetAssembliesCollection())
				{
					AssemblyInfo assemblyInfo = (AssemblyInfo)obj;
					assemblyInfo.SetCompilationReference(this);
				}
				this._referenceSet = true;
			}
		}

		// Token: 0x06005396 RID: 21398 RVA: 0x00125874 File Offset: 0x00123A74
		internal static string GetOriginalAssemblyName(Assembly a)
		{
			string text = null;
			if (!CompilationSection._assemblyNames.Value.TryGetValue(a, out text))
			{
				text = a.FullName;
			}
			return text;
		}

		// Token: 0x06005397 RID: 21399 RVA: 0x001258A0 File Offset: 0x00123AA0
		internal Assembly[] LoadAssembly(AssemblyInfo ai)
		{
			Assembly[] array = null;
			if (ai.Assembly == "*")
			{
				array = this.LoadAllAssembliesFromAppDomainBinDirectory();
			}
			else
			{
				Assembly assembly = this.LoadAssemblyHelper(ai.Assembly, false);
				if (assembly != null)
				{
					array = new Assembly[] { assembly };
					CompilationSection.RecordAssembly(ai.Assembly, assembly);
				}
			}
			return array;
		}

		// Token: 0x06005398 RID: 21400 RVA: 0x001258FC File Offset: 0x00123AFC
		internal static Assembly LoadAndRecordAssembly(AssemblyName name)
		{
			Assembly assembly = Assembly.Load(name);
			CompilationSection.RecordAssembly(name.FullName, assembly);
			return assembly;
		}

		// Token: 0x06005399 RID: 21401 RVA: 0x0012591D File Offset: 0x00123B1D
		internal static void RecordAssembly(string assemblyName, Assembly a)
		{
			if (!CompilationSection._assemblyNames.Value.ContainsKey(a))
			{
				CompilationSection._assemblyNames.Value.TryAdd(a, assemblyName);
			}
		}

		// Token: 0x0600539A RID: 21402 RVA: 0x00125944 File Offset: 0x00123B44
		internal Assembly LoadAssembly(string assemblyName, bool throwOnFail)
		{
			try
			{
				Assembly assembly = Assembly.Load(assemblyName);
				CompilationSection.RecordAssembly(assemblyName, assembly);
				return assembly;
			}
			catch
			{
				AssemblyName assemblyName2 = new AssemblyName(assemblyName);
				byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
				if ((publicKeyToken == null || publicKeyToken.Length == 0) && assemblyName2.Version == null)
				{
					this.EnsureReferenceSet();
					foreach (object obj in this.GetAssembliesCollection())
					{
						AssemblyInfo assemblyInfo = (AssemblyInfo)obj;
						Assembly[] assemblyInternal = assemblyInfo.AssemblyInternal;
						if (assemblyInternal != null)
						{
							for (int i = 0; i < assemblyInternal.Length; i++)
							{
								if (StringUtil.EqualsIgnoreCase(assemblyName2.Name, new AssemblyName(assemblyInternal[i].FullName).Name))
								{
									return assemblyInternal[i];
								}
							}
						}
					}
				}
				if (throwOnFail)
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x0600539B RID: 21403 RVA: 0x00125A44 File Offset: 0x00123C44
		private Assembly LoadAssemblyHelper(string assemblyName, bool starDirective)
		{
			Assembly assembly = null;
			try
			{
				assembly = Assembly.Load(assemblyName);
			}
			catch (Exception ex)
			{
				bool flag = false;
				if (starDirective)
				{
					int hrforException = Marshal.GetHRForException(ex);
					if (hrforException == -2146234344)
					{
						flag = true;
					}
				}
				if (BuildManager.IgnoreBadImageFormatException)
				{
					BadImageFormatException ex2 = ex as BadImageFormatException;
					if (ex2 != null)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					string text = ex.Message;
					if (string.IsNullOrEmpty(text))
					{
						if (ex is FileLoadException)
						{
							text = SR.GetString("Config_base_file_load_exception_no_message", new object[] { "assembly" });
						}
						else if (ex is BadImageFormatException)
						{
							text = SR.GetString("Config_base_bad_image_exception_no_message", new object[] { assemblyName });
						}
						else
						{
							text = SR.GetString("Config_base_report_exception_type", new object[] { ex.GetType().ToString() });
						}
					}
					string text2 = base.ElementInformation.Properties["assemblies"].Source;
					int num = base.ElementInformation.Properties["assemblies"].LineNumber;
					if (starDirective)
					{
						assemblyName = "*";
					}
					if (this.Assemblies[assemblyName] != null)
					{
						text2 = this.Assemblies[assemblyName].ElementInformation.Source;
						num = this.Assemblies[assemblyName].ElementInformation.LineNumber;
					}
					throw new ConfigurationErrorsException(text, ex, text2, num);
				}
			}
			return assembly;
		}

		// Token: 0x0600539C RID: 21404 RVA: 0x00125BB4 File Offset: 0x00123DB4
		internal Assembly[] LoadAllAssembliesFromAppDomainBinDirectory()
		{
			string binDirectoryInternal = HttpRuntime.BinDirectoryInternal;
			Assembly assembly = null;
			Assembly[] array = null;
			if (FileUtil.DirectoryExists(binDirectoryInternal))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(binDirectoryInternal);
				FileInfo[] files = directoryInfo.GetFiles("*.dll");
				if (files.Length != 0)
				{
					ArrayList arrayList = new ArrayList(files.Length);
					for (int i = 0; i < files.Length; i++)
					{
						string assemblyNameFromFileName = Util.GetAssemblyNameFromFileName(files[i].Name);
						if (!assemblyNameFromFileName.StartsWith("App_Web_", StringComparison.Ordinal))
						{
							if (!this.GetAssembliesCollection().IsRemoved(assemblyNameFromFileName))
							{
								assembly = this.LoadAssemblyHelper(assemblyNameFromFileName, true);
							}
							if (assembly != null)
							{
								arrayList.Add(assembly);
							}
						}
					}
					array = (Assembly[])arrayList.ToArray(typeof(Assembly));
				}
			}
			if (array == null)
			{
				array = new Assembly[0];
			}
			return array;
		}

		// Token: 0x170017D5 RID: 6101
		// (get) Token: 0x0600539D RID: 21405 RVA: 0x00125C78 File Offset: 0x00123E78
		internal long RecompilationHash
		{
			get
			{
				if (this._recompilationHash == -1L)
				{
					lock (this)
					{
						if (this._recompilationHash == -1L)
						{
							this._recompilationHash = CompilationUtil.GetRecompilationHash(this);
						}
					}
				}
				return this._recompilationHash;
			}
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x00125CD4 File Offset: 0x00123ED4
		protected override void PostDeserialize()
		{
			WebContext webContext = base.EvaluationContext.HostingContext as WebContext;
			if (webContext != null && webContext.ApplicationLevel == WebApplicationLevel.BelowApplication)
			{
				if (this.CodeSubDirectories.ElementInformation.IsPresent)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_element_below_app_illegal", new object[] { CompilationSection._propCodeSubDirs.Name }), this.CodeSubDirectories.ElementInformation.Source, this.CodeSubDirectories.ElementInformation.LineNumber);
				}
				if (this.BuildProviders.ElementInformation.IsPresent)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_element_below_app_illegal", new object[] { CompilationSection._propBuildProviders.Name }), this.BuildProviders.ElementInformation.Source, this.BuildProviders.ElementInformation.LineNumber);
				}
				if (this.FolderLevelBuildProviders.ElementInformation.IsPresent)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_element_below_app_illegal", new object[] { CompilationSection._propFolderLevelBuildProviders.Name }), this.FolderLevelBuildProviders.ElementInformation.Source, this.FolderLevelBuildProviders.ElementInformation.LineNumber);
				}
			}
		}

		// Token: 0x170017D6 RID: 6102
		// (get) Token: 0x0600539F RID: 21407 RVA: 0x00125E04 File Offset: 0x00124004
		internal Type ControlBuilderInterceptorTypeInternal
		{
			get
			{
				if (this._controlBuilderInterceptorType == null && !string.IsNullOrWhiteSpace(this.ControlBuilderInterceptorType))
				{
					lock (this)
					{
						if (this._controlBuilderInterceptorType == null)
						{
							this._controlBuilderInterceptorType = CompilationUtil.LoadTypeWithChecks(this.ControlBuilderInterceptorType, typeof(ControlBuilderInterceptor), null, this, "controlBuilderInterceptorType");
						}
					}
				}
				return this._controlBuilderInterceptorType;
			}
		}

		// Token: 0x060053A0 RID: 21408 RVA: 0x00125E8C File Offset: 0x0012408C
		protected override void SetReadOnly()
		{
			ConfigUtil.SetFX45DefaultValue(this, CompilationSection._propTargetFramework, BinaryCompatibility.Current.TargetFramework.ToString());
			base.SetReadOnly();
		}

		// Token: 0x04002BE2 RID: 11234
		private const string tempDirectoryAttributeName = "tempDirectory";

		// Token: 0x04002BE3 RID: 11235
		private const string assemblyPostProcessorTypeAttributeName = "assemblyPostProcessorType";

		// Token: 0x04002BE4 RID: 11236
		private const string controlBuilderInterceptorTypeAttributeName = "controlBuilderInterceptorType";

		// Token: 0x04002BE5 RID: 11237
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002BE6 RID: 11238
		private static readonly ConfigurationProperty _propTempDirectory = new ConfigurationProperty("tempDirectory", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002BE7 RID: 11239
		private static readonly ConfigurationProperty _propDebug = new ConfigurationProperty("debug", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002BE8 RID: 11240
		private static readonly ConfigurationProperty _propStrict = new ConfigurationProperty("strict", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002BE9 RID: 11241
		private static readonly ConfigurationProperty _propExplicit = new ConfigurationProperty("explicit", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002BEA RID: 11242
		private static readonly ConfigurationProperty _propBatch = new ConfigurationProperty("batch", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002BEB RID: 11243
		private static readonly ConfigurationProperty _propOptimizeCompilations = new ConfigurationProperty("optimizeCompilations", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002BEC RID: 11244
		private static readonly ConfigurationProperty _propBatchTimeout = new ConfigurationProperty("batchTimeout", typeof(TimeSpan), TimeSpan.FromMinutes(15.0), StdValidatorsAndConverters.TimeSpanSecondsOrInfiniteConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002BED RID: 11245
		private static readonly ConfigurationProperty _propMaxBatchSize = new ConfigurationProperty("maxBatchSize", typeof(int), 1000, ConfigurationPropertyOptions.None);

		// Token: 0x04002BEE RID: 11246
		private static readonly ConfigurationProperty _propMaxBatchGeneratedFileSize = new ConfigurationProperty("maxBatchGeneratedFileSize", typeof(int), 1000, ConfigurationPropertyOptions.None);

		// Token: 0x04002BEF RID: 11247
		private static readonly ConfigurationProperty _propNumRecompilesBeforeAppRestart = new ConfigurationProperty("numRecompilesBeforeAppRestart", typeof(int), 15, ConfigurationPropertyOptions.None);

		// Token: 0x04002BF0 RID: 11248
		private static readonly ConfigurationProperty _propDefaultLanguage = new ConfigurationProperty("defaultLanguage", typeof(string), "vb", ConfigurationPropertyOptions.None);

		// Token: 0x04002BF1 RID: 11249
		private static readonly ConfigurationProperty _propTargetFramework = new ConfigurationProperty("targetFramework", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002BF2 RID: 11250
		private static readonly ConfigurationProperty _propCompilers = new ConfigurationProperty("compilers", typeof(CompilerCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002BF3 RID: 11251
		private static readonly ConfigurationProperty _propAssemblies = new ConfigurationProperty("assemblies", typeof(AssemblyCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002BF4 RID: 11252
		private static readonly ConfigurationProperty _propBuildProviders = new ConfigurationProperty("buildProviders", typeof(BuildProviderCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002BF5 RID: 11253
		private static readonly ConfigurationProperty _propFolderLevelBuildProviders = new ConfigurationProperty("folderLevelBuildProviders", typeof(FolderLevelBuildProviderCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002BF6 RID: 11254
		private static readonly ConfigurationProperty _propExpressionBuilders = new ConfigurationProperty("expressionBuilders", typeof(ExpressionBuilderCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002BF7 RID: 11255
		private static readonly ConfigurationProperty _propUrlLinePragmas = new ConfigurationProperty("urlLinePragmas", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002BF8 RID: 11256
		private static readonly ConfigurationProperty _propCodeSubDirs = new ConfigurationProperty("codeSubDirectories", typeof(CodeSubDirectoriesCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002BF9 RID: 11257
		private static readonly ConfigurationProperty _propAssemblyPreprocessorType = new ConfigurationProperty("assemblyPostProcessorType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002BFA RID: 11258
		private static readonly ConfigurationProperty _propEnablePrefetchOptimization = new ConfigurationProperty("enablePrefetchOptimization", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002BFB RID: 11259
		private static readonly ConfigurationProperty _propProfileGuidedOptimizations = new ConfigurationProperty("profileGuidedOptimizations", typeof(ProfileGuidedOptimizationsFlags), ProfileGuidedOptimizationsFlags.All, ConfigurationPropertyOptions.None);

		// Token: 0x04002BFC RID: 11260
		private static readonly ConfigurationProperty _propControlBuilderInterceptorType = new ConfigurationProperty("controlBuilderInterceptorType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002BFD RID: 11261
		private static readonly ConfigurationProperty _propDisableObsoleteWarnings = new ConfigurationProperty("disableObsoleteWarnings", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002BFE RID: 11262
		private static readonly ConfigurationProperty _propMaxConcurrentCompilations = new ConfigurationProperty("maxConcurrentCompilations", typeof(int), 1, ConfigurationPropertyOptions.None);

		// Token: 0x04002BFF RID: 11263
		private const char fieldSeparator = ';';

		// Token: 0x04002C00 RID: 11264
		private bool _referenceSet;

		// Token: 0x04002C01 RID: 11265
		private Hashtable _compilerLanguages;

		// Token: 0x04002C02 RID: 11266
		private Hashtable _compilerExtensions;

		// Token: 0x04002C03 RID: 11267
		private long _recompilationHash = -1L;

		// Token: 0x04002C04 RID: 11268
		private bool _isRuntimeObject;

		// Token: 0x04002C05 RID: 11269
		private Type _assemblyPostProcessorType;

		// Token: 0x04002C06 RID: 11270
		private Type _controlBuilderInterceptorType;

		// Token: 0x04002C07 RID: 11271
		private static readonly Lazy<ConcurrentDictionary<Assembly, string>> _assemblyNames = new Lazy<ConcurrentDictionary<Assembly, string>>();
	}
}
