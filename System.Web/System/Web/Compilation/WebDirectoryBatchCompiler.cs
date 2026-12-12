using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x0200080E RID: 2062
	internal class WebDirectoryBatchCompiler
	{
		// Token: 0x060062D8 RID: 25304 RVA: 0x0015A5B8 File Offset: 0x001587B8
		internal WebDirectoryBatchCompiler(VirtualDirectory vdir)
		{
			this._vdir = vdir;
			this._utcStart = DateTime.UtcNow;
			this._compConfig = MTConfigUtil.GetCompilationConfig(this._vdir.VirtualPath);
			this._referencedAssemblies = BuildManager.GetReferencedAssemblies(this._compConfig);
		}

		// Token: 0x060062D9 RID: 25305 RVA: 0x0015A614 File Offset: 0x00158814
		internal void SetIgnoreErrors()
		{
			this._ignoreProvidersWithErrors = true;
		}

		// Token: 0x060062DA RID: 25306 RVA: 0x0015A620 File Offset: 0x00158820
		internal void Process()
		{
			this.AddBuildProviders(true);
			if (this._buildProviders.Count == 0)
			{
				return;
			}
			BuildManager.ReportDirectoryCompilationProgress(this._vdir.VirtualPathObject);
			this.GetBuildResultDependencies();
			this.ProcessDependencies();
			foreach (ArrayList collection in this._nonDependentBuckets)
			{
				if (!this.CompileNonDependentBuildProviders(collection))
				{
					break;
				}
			}
			if (this._parserErrors != null && this._parserErrors.Count > 0)
			{
				HttpParseException ex = new HttpParseException(this._firstException.Message, this._firstException, this._firstException.VirtualPath, this._firstException.Source, this._firstException.Line);
				for (int j = 1; j < this._parserErrors.Count; j++)
				{
					ex.ParserErrors.Add(this._parserErrors[j]);
				}
				throw ex;
			}
		}

		// Token: 0x060062DB RID: 25307 RVA: 0x0015A704 File Offset: 0x00158904
		private void AddBuildProviders(bool retryIfDeletionHappens)
		{
			DiskBuildResultCache.ResetAssemblyDeleted();
			foreach (object obj in this._vdir.Files)
			{
				VirtualFile virtualFile = (VirtualFile)obj;
				BuildResult buildResult = null;
				try
				{
					buildResult = BuildManager.GetVPathBuildResultFromCache(virtualFile.VirtualPathObject);
				}
				catch
				{
					if (!BuildManager.PerformingPrecompilation)
					{
						continue;
					}
				}
				if (buildResult == null)
				{
					BuildProvider buildProvider = BuildManager.CreateBuildProvider(virtualFile.VirtualPathObject, this._compConfig, this._referencedAssemblies, false);
					if (buildProvider != null)
					{
						this._buildProviders[virtualFile.VirtualPath] = buildProvider;
					}
				}
			}
			if (DiskBuildResultCache.InUseAssemblyWasDeleted && retryIfDeletionHappens && BuildManager.PerformingPrecompilation)
			{
				this.AddBuildProviders(false);
			}
		}

		// Token: 0x060062DC RID: 25308 RVA: 0x0015A7D4 File Offset: 0x001589D4
		private void CacheAssemblyResults(AssemblyBuilder assemblyBuilder, CompilerResults results)
		{
			foreach (object obj in assemblyBuilder.BuildProviders)
			{
				BuildProvider buildProvider = (BuildProvider)obj;
				BuildResult buildResult = buildProvider.GetBuildResult(results);
				if (buildResult != null && !BuildManager.CacheVPathBuildResult(buildProvider.VirtualPathObject, buildResult, this._utcStart))
				{
					break;
				}
			}
		}

		// Token: 0x060062DD RID: 25309 RVA: 0x0015A848 File Offset: 0x00158A48
		private void CacheCompileErrors(AssemblyBuilder assemblyBuilder, CompilerResults results)
		{
			BuildProvider buildProvider = null;
			foreach (object obj in results.Errors)
			{
				CompilerError compilerError = (CompilerError)obj;
				if (!compilerError.IsWarning)
				{
					BuildProvider buildProviderFromLinePragma = assemblyBuilder.GetBuildProviderFromLinePragma(compilerError.FileName);
					if (buildProviderFromLinePragma != null && buildProviderFromLinePragma is BaseTemplateBuildProvider && buildProviderFromLinePragma != buildProvider)
					{
						buildProvider = buildProviderFromLinePragma;
						CompilerResults compilerResults = new CompilerResults(null);
						foreach (string text in results.Output)
						{
							compilerResults.Output.Add(text);
						}
						compilerResults.PathToAssembly = results.PathToAssembly;
						compilerResults.NativeCompilerReturnValue = results.NativeCompilerReturnValue;
						compilerResults.Errors.Add(compilerError);
						HttpCompileException ex = new HttpCompileException(compilerResults, assemblyBuilder.GetGeneratedSourceFromBuildProvider(buildProviderFromLinePragma));
						BuildResult buildResult = new BuildResultCompileError(buildProviderFromLinePragma.VirtualPathObject, ex);
						buildProviderFromLinePragma.SetBuildResultDependencies(buildResult);
						BuildManager.CacheVPathBuildResult(buildProviderFromLinePragma.VirtualPathObject, buildResult, this._utcStart);
					}
				}
			}
		}

		// Token: 0x060062DE RID: 25310 RVA: 0x0015A9B0 File Offset: 0x00158BB0
		private void GetBuildResultDependencies()
		{
			foreach (object obj in this._buildProviders.Values)
			{
				BuildProvider buildProvider = (BuildProvider)obj;
				ICollection buildResultVirtualPathDependencies = buildProvider.GetBuildResultVirtualPathDependencies();
				if (buildResultVirtualPathDependencies != null)
				{
					foreach (object obj2 in buildResultVirtualPathDependencies)
					{
						string text = (string)obj2;
						BuildProvider buildProvider2 = (BuildProvider)this._buildProviders[text];
						if (buildProvider2 != null)
						{
							buildProvider.AddBuildProviderDependency(buildProvider2);
						}
					}
				}
			}
		}

		// Token: 0x060062DF RID: 25311 RVA: 0x0015AA74 File Offset: 0x00158C74
		private void ProcessDependencies()
		{
			int num = 0;
			Hashtable hashtable = new Hashtable();
			Stack stack = new Stack();
			foreach (object obj in this._buildProviders.Values)
			{
				BuildProvider buildProvider = (BuildProvider)obj;
				stack.Push(buildProvider);
				while (stack.Count > 0)
				{
					BuildProvider buildProvider2 = (BuildProvider)stack.Peek();
					bool flag = false;
					int num2 = 0;
					if (buildProvider2.BuildProviderDependencies != null)
					{
						foreach (object obj2 in ((IEnumerable)buildProvider2.BuildProviderDependencies))
						{
							BuildProvider buildProvider3 = (BuildProvider)obj2;
							if (hashtable.ContainsKey(buildProvider3))
							{
								if (num2 <= (int)hashtable[buildProvider3])
								{
									num2 = (int)hashtable[buildProvider3] + 1;
								}
								else if ((int)hashtable[buildProvider3] == -1)
								{
									throw new HttpException(SR.GetString("File_Circular_Reference", new object[] { buildProvider3.VirtualPath }));
								}
							}
							else
							{
								flag = true;
								stack.Push(buildProvider3);
							}
						}
					}
					if (flag)
					{
						hashtable[buildProvider2] = -1;
					}
					else
					{
						stack.Pop();
						hashtable[buildProvider2] = num2;
						if (num <= num2)
						{
							num = num2 + 1;
						}
					}
				}
			}
			this._nonDependentBuckets = new ArrayList[num];
			IDictionaryEnumerator enumerator3 = hashtable.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				int num3 = (int)enumerator3.Value;
				if (this._nonDependentBuckets[num3] == null)
				{
					this._nonDependentBuckets[num3] = new ArrayList();
				}
				this._nonDependentBuckets[num3].Add(enumerator3.Key);
			}
		}

		// Token: 0x060062E0 RID: 25312 RVA: 0x0015AC78 File Offset: 0x00158E78
		private bool IsBuildProviderSkipable(BuildProvider buildProvider)
		{
			return !buildProvider.IsDependedOn && (buildProvider is SourceFileBuildProvider || buildProvider is ResXBuildProvider);
		}

		// Token: 0x060062E1 RID: 25313 RVA: 0x0015AC9C File Offset: 0x00158E9C
		private bool CompileNonDependentBuildProviders(ICollection buildProviders)
		{
			IDictionary dictionary = new Hashtable();
			ArrayList arrayList = null;
			AssemblyBuilder assemblyBuilder = null;
			bool flag = false;
			foreach (object obj in buildProviders)
			{
				BuildProvider buildProvider = (BuildProvider)obj;
				if (!this.IsBuildProviderSkipable(buildProvider))
				{
					if (!BuildManager.ThrowOnFirstParseError)
					{
						InternalBuildProvider internalBuildProvider = buildProvider as InternalBuildProvider;
						if (internalBuildProvider != null)
						{
							internalBuildProvider.ThrowOnFirstParseError = false;
						}
					}
					CompilerType compilerType = null;
					try
					{
						compilerType = BuildProvider.GetCompilerTypeFromBuildProvider(buildProvider);
					}
					catch (HttpParseException ex)
					{
						if (this._ignoreProvidersWithErrors)
						{
							continue;
						}
						flag = true;
						if (this._firstException == null)
						{
							this._firstException = ex;
						}
						if (this._parserErrors == null)
						{
							this._parserErrors = new ParserErrorCollection();
						}
						this._parserErrors.AddRange(ex.ParserErrors);
						continue;
					}
					catch
					{
						if (this._ignoreProvidersWithErrors)
						{
							continue;
						}
						throw;
					}
					AssemblyBuilder assemblyBuilder2 = assemblyBuilder;
					ICollection generatedTypeNames = buildProvider.GetGeneratedTypeNames();
					if (compilerType == null)
					{
						if (assemblyBuilder == null || assemblyBuilder.IsBatchFull || assemblyBuilder.ContainsTypeNames(generatedTypeNames))
						{
							if (arrayList == null)
							{
								arrayList = new ArrayList();
							}
							arrayList.Add(buildProvider);
							continue;
						}
					}
					else
					{
						assemblyBuilder2 = (AssemblyBuilder)dictionary[compilerType];
					}
					if (assemblyBuilder2 == null || assemblyBuilder2.IsBatchFull || assemblyBuilder2.ContainsTypeNames(generatedTypeNames))
					{
						if (assemblyBuilder2 != null)
						{
							this.CompileAssemblyBuilder(assemblyBuilder2);
						}
						AssemblyBuilder assemblyBuilder3 = compilerType.CreateAssemblyBuilder(this._compConfig, this._referencedAssemblies);
						dictionary[compilerType] = assemblyBuilder3;
						if (assemblyBuilder == null || assemblyBuilder == assemblyBuilder2)
						{
							assemblyBuilder = assemblyBuilder3;
						}
						assemblyBuilder2 = assemblyBuilder3;
					}
					assemblyBuilder2.AddTypeNames(generatedTypeNames);
					assemblyBuilder2.AddBuildProvider(buildProvider);
				}
			}
			if (flag)
			{
				return false;
			}
			if (arrayList != null)
			{
				bool flag2 = assemblyBuilder == null;
				foreach (object obj2 in arrayList)
				{
					BuildProvider buildProvider2 = (BuildProvider)obj2;
					ICollection generatedTypeNames2 = buildProvider2.GetGeneratedTypeNames();
					if (assemblyBuilder == null || assemblyBuilder.IsBatchFull || assemblyBuilder.ContainsTypeNames(generatedTypeNames2))
					{
						if (assemblyBuilder != null)
						{
							this.CompileAssemblyBuilder(assemblyBuilder);
						}
						assemblyBuilder = CompilerType.GetDefaultAssemblyBuilder(this._compConfig, this._referencedAssemblies, this._vdir.VirtualPathObject, null);
						flag2 = true;
					}
					assemblyBuilder.AddTypeNames(generatedTypeNames2);
					assemblyBuilder.AddBuildProvider(buildProvider2);
				}
				if (flag2)
				{
					this.CompileAssemblyBuilder(assemblyBuilder);
				}
			}
			this.CompileAssemblyBuilderParallel(dictionary.Values);
			return true;
		}

		// Token: 0x060062E2 RID: 25314 RVA: 0x0015AF50 File Offset: 0x00159150
		private void CompileAssemblyBuilderParallel(ICollection assemblyBuilders)
		{
			int num = Math.Min(assemblyBuilders.Count, CompilationUtil.MaxConcurrentCompilations);
			if (num < 2)
			{
				using (IEnumerator enumerator = assemblyBuilders.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						AssemblyBuilder assemblyBuilder = (AssemblyBuilder)obj;
						this.CompileAssemblyBuilder(assemblyBuilder);
					}
					return;
				}
			}
			ConcurrentDictionary<AssemblyBuilder, CompilerResults> buildResults = new ConcurrentDictionary<AssemblyBuilder, CompilerResults>();
			ConcurrentDictionary<AssemblyBuilder, CompilerResults> buildErrors = new ConcurrentDictionary<AssemblyBuilder, CompilerResults>();
			try
			{
				Parallel.ForEach<AssemblyBuilder>(assemblyBuilders.Cast<AssemblyBuilder>(), new ParallelOptions
				{
					MaxDegreeOfParallelism = num
				}, delegate(AssemblyBuilder builder)
				{
					CompilerResults compilerResults;
					try
					{
						compilerResults = builder.Compile();
					}
					catch (HttpCompileException ex2)
					{
						buildErrors[builder] = ex2.Results;
						throw;
					}
					buildResults[builder] = compilerResults;
				});
			}
			catch (AggregateException ex)
			{
				ExceptionDispatchInfo.Capture(ex.GetBaseException()).Throw();
			}
			finally
			{
				foreach (KeyValuePair<AssemblyBuilder, CompilerResults> keyValuePair in buildErrors)
				{
					this.CacheCompileErrors(keyValuePair.Key, keyValuePair.Value);
				}
				foreach (KeyValuePair<AssemblyBuilder, CompilerResults> keyValuePair2 in buildResults)
				{
					this.CacheAssemblyResults(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
		}

		// Token: 0x060062E3 RID: 25315 RVA: 0x0015B0D8 File Offset: 0x001592D8
		private void CompileAssemblyBuilder(AssemblyBuilder builder)
		{
			CompilerResults compilerResults;
			try
			{
				compilerResults = builder.Compile();
			}
			catch (HttpCompileException ex)
			{
				this.CacheCompileErrors(builder, ex.Results);
				throw;
			}
			this.CacheAssemblyResults(builder, compilerResults);
		}

		// Token: 0x0400334C RID: 13132
		private DateTime _utcStart;

		// Token: 0x0400334D RID: 13133
		private ICollection _referencedAssemblies;

		// Token: 0x0400334E RID: 13134
		private CompilationSection _compConfig;

		// Token: 0x0400334F RID: 13135
		private IDictionary _buildProviders = new Hashtable(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003350 RID: 13136
		private VirtualDirectory _vdir;

		// Token: 0x04003351 RID: 13137
		private ArrayList[] _nonDependentBuckets;

		// Token: 0x04003352 RID: 13138
		private bool _ignoreProvidersWithErrors;

		// Token: 0x04003353 RID: 13139
		private ParserErrorCollection _parserErrors;

		// Token: 0x04003354 RID: 13140
		private HttpParseException _firstException;
	}
}
