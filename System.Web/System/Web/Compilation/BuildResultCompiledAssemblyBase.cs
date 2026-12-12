using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000813 RID: 2067
	internal abstract class BuildResultCompiledAssemblyBase : BuildResult
	{
		// Token: 0x17001C0E RID: 7182
		// (get) Token: 0x0600630E RID: 25358 RVA: 0x0015B552 File Offset: 0x00159752
		// (set) Token: 0x0600630F RID: 25359 RVA: 0x0015B564 File Offset: 0x00159764
		internal bool UsesExistingAssembly
		{
			get
			{
				return this._flags[131072];
			}
			set
			{
				this._flags[131072] = value;
			}
		}

		// Token: 0x17001C0F RID: 7183
		// (get) Token: 0x06006310 RID: 25360 RVA: 0x0015B577 File Offset: 0x00159777
		internal override bool IsUnloadable
		{
			get
			{
				return this.ResultAssembly == null;
			}
		}

		// Token: 0x17001C10 RID: 7184
		// (get) Token: 0x06006311 RID: 25361
		// (set) Token: 0x06006312 RID: 25362
		internal abstract Assembly ResultAssembly { get; set; }

		// Token: 0x17001C11 RID: 7185
		// (get) Token: 0x06006313 RID: 25363 RVA: 0x0015B585 File Offset: 0x00159785
		internal virtual bool HasResultAssembly
		{
			get
			{
				return this.ResultAssembly != null;
			}
		}

		// Token: 0x17001C12 RID: 7186
		// (get) Token: 0x06006314 RID: 25364 RVA: 0x0015B593 File Offset: 0x00159793
		protected virtual bool IsGacAssembly
		{
			get
			{
				return this.ResultAssembly.GlobalAssemblyCache;
			}
		}

		// Token: 0x17001C13 RID: 7187
		// (get) Token: 0x06006315 RID: 25365 RVA: 0x0015B5A0 File Offset: 0x001597A0
		protected virtual string ShortAssemblyName
		{
			get
			{
				return this.ResultAssembly.GetName().Name;
			}
		}

		// Token: 0x06006316 RID: 25366 RVA: 0x0015B5B4 File Offset: 0x001597B4
		internal static Assembly GetPreservedAssembly(PreservationFileReader pfr)
		{
			string attribute = pfr.GetAttribute("assembly");
			if (attribute == null)
			{
				return null;
			}
			Assembly assembly2;
			try
			{
				Assembly assembly = Assembly.Load(attribute);
				if (BuildResultCompiledAssemblyBase.AssemblyIsInvalid(assembly))
				{
					throw new InvalidOperationException();
				}
				BuildResultCompiledAssemblyBase.CheckAssemblyIsValid(assembly, new Hashtable());
				assembly2 = assembly;
			}
			catch
			{
				pfr.DiskCache.RemoveAssemblyAndRelatedFiles(attribute);
				throw;
			}
			return assembly2;
		}

		// Token: 0x06006317 RID: 25367 RVA: 0x0015B618 File Offset: 0x00159818
		private static void CheckAssemblyIsValid(Assembly a, Hashtable checkedAssemblies)
		{
			checkedAssemblies.Add(a, null);
			foreach (AssemblyName assemblyName in a.GetReferencedAssemblies())
			{
				Assembly assembly = Assembly.Load(assemblyName);
				if (!assembly.GlobalAssemblyCache && BuildResultCompiledAssemblyBase.AssemblyIsInCodegenDir(assembly) && !checkedAssemblies.Contains(assembly))
				{
					if (BuildResultCompiledAssemblyBase.AssemblyIsInvalid(assembly))
					{
						throw new InvalidOperationException();
					}
					BuildResultCompiledAssemblyBase.CheckAssemblyIsValid(assembly, checkedAssemblies);
				}
			}
		}

		// Token: 0x06006318 RID: 25368 RVA: 0x0015B67C File Offset: 0x0015987C
		internal static bool AssemblyIsInCodegenDir(Assembly a)
		{
			string assemblyCodeBase = Util.GetAssemblyCodeBase(a);
			FileInfo fileInfo = new FileInfo(assemblyCodeBase);
			string text = FileUtil.RemoveTrailingDirectoryBackSlash(fileInfo.Directory.FullName);
			if (BuildResultCompiledAssemblyBase.s_codegenDir == null)
			{
				BuildResultCompiledAssemblyBase.s_codegenDir = FileUtil.RemoveTrailingDirectoryBackSlash(HttpRuntime.CodegenDir);
			}
			return string.Equals(text, BuildResultCompiledAssemblyBase.s_codegenDir, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06006319 RID: 25369 RVA: 0x0015B6D0 File Offset: 0x001598D0
		private static bool AssemblyIsInvalid(Assembly a)
		{
			string assemblyCodeBase = Util.GetAssemblyCodeBase(a);
			return !FileUtil.FileExists(assemblyCodeBase) || DiskBuildResultCache.HasDotDeleteFile(assemblyCodeBase);
		}

		// Token: 0x0600631A RID: 25370 RVA: 0x0015B6F4 File Offset: 0x001598F4
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			if (this.HasResultAssembly)
			{
				string text;
				if (this.IsGacAssembly)
				{
					text = this.ResultAssembly.FullName;
				}
				else
				{
					text = this.ShortAssemblyName;
				}
				pfw.SetAttribute("assembly", text);
			}
		}

		// Token: 0x0600631B RID: 25371 RVA: 0x0015B73C File Offset: 0x0015993C
		internal override void RemoveOutOfDateResources(PreservationFileReader pfr)
		{
			base.ReadPreservedFlags(pfr);
			if (this.UsesExistingAssembly)
			{
				return;
			}
			string attribute = pfr.GetAttribute("assembly");
			if (attribute != null)
			{
				pfr.DiskCache.RemoveAssemblyAndRelatedFiles(attribute);
			}
		}

		// Token: 0x0600631C RID: 25372 RVA: 0x0015B774 File Offset: 0x00159974
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			CompilationSection compilationConfig = MTConfigUtil.GetCompilationConfig(base.VirtualPath);
			hashCodeCombiner.AddObject(compilationConfig.RecompilationHash);
		}

		// Token: 0x0400336D RID: 13165
		private static string s_codegenDir;
	}
}
