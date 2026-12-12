using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace System.Web.Compilation
{
	// Token: 0x0200080D RID: 2061
	internal class BuildProvidersCompiler
	{
		// Token: 0x17001BFA RID: 7162
		// (get) Token: 0x060062CD RID: 25293 RVA: 0x0015A14B File Offset: 0x0015834B
		internal ICollection ReferencedAssemblies
		{
			get
			{
				return this._referencedAssemblies;
			}
		}

		// Token: 0x060062CE RID: 25294 RVA: 0x0015A153 File Offset: 0x00158353
		internal BuildProvidersCompiler(VirtualPath configPath, string outputAssemblyName)
			: this(configPath, false, outputAssemblyName)
		{
		}

		// Token: 0x060062CF RID: 25295 RVA: 0x0015A15E File Offset: 0x0015835E
		internal BuildProvidersCompiler(VirtualPath configPath, bool supportLocalization, string outputAssemblyName)
		{
			this._configPath = configPath;
			this._supportLocalization = supportLocalization;
			this._compConfig = MTConfigUtil.GetCompilationConfig(this._configPath);
			this._referencedAssemblies = BuildManager.GetReferencedAssemblies(this.CompConfig);
			this._outputAssemblyName = outputAssemblyName;
		}

		// Token: 0x060062D0 RID: 25296 RVA: 0x0015A1A0 File Offset: 0x001583A0
		internal BuildProvidersCompiler(VirtualPath configPath, bool supportLocalization, string generatedFilesDir, int index)
		{
			this._configPath = configPath;
			this._supportLocalization = supportLocalization;
			this._compConfig = MTConfigUtil.GetCompilationConfig(this._configPath);
			this._referencedAssemblies = BuildManager.GetReferencedAssemblies(this.CompConfig, index);
			this._generatedFilesDir = generatedFilesDir;
		}

		// Token: 0x17001BFB RID: 7163
		// (get) Token: 0x060062D1 RID: 25297 RVA: 0x0015A1EC File Offset: 0x001583EC
		internal CompilationSection CompConfig
		{
			get
			{
				return this._compConfig;
			}
		}

		// Token: 0x17001BFC RID: 7164
		// (get) Token: 0x060062D2 RID: 25298 RVA: 0x0015A1F4 File Offset: 0x001583F4
		internal string OutputAssemblyName
		{
			get
			{
				return this._outputAssemblyName;
			}
		}

		// Token: 0x17001BFD RID: 7165
		// (get) Token: 0x060062D3 RID: 25299 RVA: 0x0015A1FC File Offset: 0x001583FC
		private bool CbmGenerateOnlyMode
		{
			get
			{
				return this._generatedFilesDir != null;
			}
		}

		// Token: 0x060062D4 RID: 25300 RVA: 0x0015A207 File Offset: 0x00158407
		internal void SetBuildProviders(ICollection buildProviders)
		{
			this._buildProviders = buildProviders;
		}

		// Token: 0x060062D5 RID: 25301 RVA: 0x0015A210 File Offset: 0x00158410
		private void ProcessBuildProviders()
		{
			CompilerType compilerType = null;
			BuildProvider buildProvider = null;
			if (this.OutputAssemblyName != null)
			{
				StandardDiskBuildResultCache.RemoveSatelliteAssemblies(this.OutputAssemblyName);
			}
			ArrayList arrayList = null;
			foreach (object obj in this._buildProviders)
			{
				BuildProvider buildProvider2 = (BuildProvider)obj;
				buildProvider2.SetReferencedAssemblies(this._referencedAssemblies);
				if (!BuildManager.ThrowOnFirstParseError)
				{
					InternalBuildProvider internalBuildProvider = buildProvider2 as InternalBuildProvider;
					if (internalBuildProvider != null)
					{
						internalBuildProvider.ThrowOnFirstParseError = false;
					}
				}
				CompilerType compilerTypeFromBuildProvider = BuildProvider.GetCompilerTypeFromBuildProvider(buildProvider2);
				string text = null;
				if (this._supportLocalization)
				{
					text = buildProvider2.GetCultureName();
				}
				if (compilerTypeFromBuildProvider != null)
				{
					if (text != null)
					{
						throw new HttpException(SR.GetString("Both_culture_and_language", new object[] { BuildProvider.GetDisplayName(buildProvider2) }));
					}
					if (compilerType != null)
					{
						if (!compilerTypeFromBuildProvider.Equals(compilerType))
						{
							throw new HttpException(SR.GetString("Inconsistent_language", new object[]
							{
								BuildProvider.GetDisplayName(buildProvider2),
								BuildProvider.GetDisplayName(buildProvider)
							}));
						}
					}
					else
					{
						buildProvider = buildProvider2;
						compilerType = compilerTypeFromBuildProvider;
						this._assemblyBuilder = compilerType.CreateAssemblyBuilder(this.CompConfig, this._referencedAssemblies, this._generatedFilesDir, this.OutputAssemblyName);
					}
				}
				else if (text != null)
				{
					if (!this.CbmGenerateOnlyMode)
					{
						if (this._satelliteAssemblyBuilders == null)
						{
							this._satelliteAssemblyBuilders = new Hashtable(StringComparer.OrdinalIgnoreCase);
						}
						AssemblyBuilder assemblyBuilder = (AssemblyBuilder)this._satelliteAssemblyBuilders[text];
						if (assemblyBuilder == null)
						{
							assemblyBuilder = CompilerType.GetDefaultAssemblyBuilder(this.CompConfig, this._referencedAssemblies, this._configPath, this.OutputAssemblyName);
							assemblyBuilder.CultureName = text;
							this._satelliteAssemblyBuilders[text] = assemblyBuilder;
						}
						assemblyBuilder.AddBuildProvider(buildProvider2);
						continue;
					}
					continue;
				}
				else if (this._assemblyBuilder == null)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					arrayList.Add(buildProvider2);
					continue;
				}
				this._assemblyBuilder.AddBuildProvider(buildProvider2);
			}
			if (this._assemblyBuilder == null && arrayList != null)
			{
				this._assemblyBuilder = CompilerType.GetDefaultAssemblyBuilder(this.CompConfig, this._referencedAssemblies, this._configPath, this._generatedFilesDir, this.OutputAssemblyName);
			}
			if (this._assemblyBuilder != null && arrayList != null)
			{
				foreach (object obj2 in arrayList)
				{
					BuildProvider buildProvider3 = (BuildProvider)obj2;
					this._assemblyBuilder.AddBuildProvider(buildProvider3);
				}
			}
		}

		// Token: 0x060062D6 RID: 25302 RVA: 0x0015A4B0 File Offset: 0x001586B0
		internal CompilerResults PerformBuild()
		{
			this.ProcessBuildProviders();
			if (this._satelliteAssemblyBuilders != null)
			{
				int num = Math.Min(this._satelliteAssemblyBuilders.Count, CompilationUtil.MaxConcurrentCompilations);
				try
				{
					IEnumerable<AssemblyBuilder> enumerable = this._satelliteAssemblyBuilders.Values.Cast<AssemblyBuilder>();
					ParallelOptions parallelOptions = new ParallelOptions();
					parallelOptions.MaxDegreeOfParallelism = num;
					Parallel.ForEach<AssemblyBuilder>(enumerable, parallelOptions, delegate(AssemblyBuilder assemblyBuilder)
					{
						assemblyBuilder.Compile();
					});
				}
				catch (AggregateException ex)
				{
					ExceptionDispatchInfo.Capture(ex.GetBaseException()).Throw();
				}
			}
			if (this._assemblyBuilder != null)
			{
				return this._assemblyBuilder.Compile();
			}
			return null;
		}

		// Token: 0x060062D7 RID: 25303 RVA: 0x0015A55C File Offset: 0x0015875C
		internal void GenerateSources(out Type codeDomProviderType, out CompilerParameters compilerParameters)
		{
			this.ProcessBuildProviders();
			if (this._assemblyBuilder == null)
			{
				this._assemblyBuilder = CompilerType.GetDefaultAssemblyBuilder(this.CompConfig, this._referencedAssemblies, this._configPath, this._generatedFilesDir, null);
			}
			codeDomProviderType = this._assemblyBuilder.CodeDomProviderType;
			compilerParameters = this._assemblyBuilder.GetCompilerParameters();
		}

		// Token: 0x04003343 RID: 13123
		private ICollection _buildProviders;

		// Token: 0x04003344 RID: 13124
		private VirtualPath _configPath;

		// Token: 0x04003345 RID: 13125
		private bool _supportLocalization;

		// Token: 0x04003346 RID: 13126
		private ICollection _referencedAssemblies;

		// Token: 0x04003347 RID: 13127
		private AssemblyBuilder _assemblyBuilder;

		// Token: 0x04003348 RID: 13128
		private IDictionary _satelliteAssemblyBuilders;

		// Token: 0x04003349 RID: 13129
		private string _generatedFilesDir;

		// Token: 0x0400334A RID: 13130
		private CompilationSection _compConfig;

		// Token: 0x0400334B RID: 13131
		private string _outputAssemblyName;
	}
}
