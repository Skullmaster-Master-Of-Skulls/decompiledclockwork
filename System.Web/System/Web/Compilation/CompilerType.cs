using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Web.Configuration;

namespace System.Web.Compilation
{
	/// <summary>Represents the compiler settings used within the ASP.NET build environment to generate and compile source code from a virtual path. This class cannot be inherited.</summary>
	// Token: 0x02000834 RID: 2100
	public sealed class CompilerType
	{
		/// <summary>Gets a <see cref="T:System.Type" /> for the configured <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> implementation.</summary>
		/// <returns>A read-only <see cref="T:System.Type" /> that represents the configured code provider type.</returns>
		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x0600642C RID: 25644 RVA: 0x0015F8F4 File Offset: 0x0015DAF4
		public Type CodeDomProviderType
		{
			get
			{
				return this._codeDomProviderType;
			}
		}

		/// <summary>Gets the settings and options used to compile source code into an assembly.</summary>
		/// <returns>A read-only <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> object that represents the settings and options of the code compiler.</returns>
		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x0600642D RID: 25645 RVA: 0x0015F8FC File Offset: 0x0015DAFC
		public CompilerParameters CompilerParameters
		{
			get
			{
				return this._compilParams;
			}
		}

		// Token: 0x0600642E RID: 25646 RVA: 0x0015F904 File Offset: 0x0015DB04
		internal CompilerType(Type codeDomProviderType, CompilerParameters compilParams)
		{
			this._codeDomProviderType = codeDomProviderType;
			if (compilParams == null)
			{
				this._compilParams = new CompilerParameters();
				return;
			}
			this._compilParams = compilParams;
		}

		// Token: 0x0600642F RID: 25647 RVA: 0x0015F929 File Offset: 0x0015DB29
		internal CompilerType Clone()
		{
			return new CompilerType(this._codeDomProviderType, this.CloneCompilerParameters());
		}

		// Token: 0x06006430 RID: 25648 RVA: 0x0015F93C File Offset: 0x0015DB3C
		private CompilerParameters CloneCompilerParameters()
		{
			return new CompilerParameters
			{
				IncludeDebugInformation = this._compilParams.IncludeDebugInformation,
				TreatWarningsAsErrors = this._compilParams.TreatWarningsAsErrors,
				WarningLevel = this._compilParams.WarningLevel,
				CompilerOptions = this._compilParams.CompilerOptions
			};
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code for the current instance of <see cref="T:System.Web.Compilation.CompilerType" />, suitable for use in hashing algorithms and data structures, such as a hash table.</returns>
		// Token: 0x06006431 RID: 25649 RVA: 0x0015F994 File Offset: 0x0015DB94
		public override int GetHashCode()
		{
			return this._codeDomProviderType.GetHashCode();
		}

		/// <summary>Determines whether the specified object represents the same code provider and compiler settings as the current instance of <see cref="T:System.Web.Compilation.CompilerType" />.</summary>
		/// <param name="o">The object to compare with the current instance of <see cref="T:System.Web.Compilation.CompilerType" />.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="o" /> is a <see cref="T:System.Web.Compilation.CompilerType" /> object and its value is the same as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006432 RID: 25650 RVA: 0x0015F9A4 File Offset: 0x0015DBA4
		public override bool Equals(object o)
		{
			CompilerType compilerType = o as CompilerType;
			return o != null && (this._codeDomProviderType == compilerType._codeDomProviderType && this._compilParams.WarningLevel == compilerType._compilParams.WarningLevel && this._compilParams.IncludeDebugInformation == compilerType._compilParams.IncludeDebugInformation) && this._compilParams.CompilerOptions == compilerType._compilParams.CompilerOptions;
		}

		// Token: 0x06006433 RID: 25651 RVA: 0x0015FA1D File Offset: 0x0015DC1D
		internal AssemblyBuilder CreateAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies)
		{
			return this.CreateAssemblyBuilder(compConfig, referencedAssemblies, null, null);
		}

		// Token: 0x06006434 RID: 25652 RVA: 0x0015FA29 File Offset: 0x0015DC29
		internal AssemblyBuilder CreateAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies, string generatedFilesDir, string outputAssemblyName)
		{
			if (generatedFilesDir != null)
			{
				return new CbmCodeGeneratorBuildProviderHost(compConfig, referencedAssemblies, this, generatedFilesDir, outputAssemblyName);
			}
			return new AssemblyBuilder(compConfig, referencedAssemblies, this, outputAssemblyName);
		}

		// Token: 0x06006435 RID: 25653 RVA: 0x0015FA44 File Offset: 0x0015DC44
		private static CompilerType GetDefaultCompilerTypeWithParams(CompilationSection compConfig, VirtualPath configPath)
		{
			return CompilationUtil.GetCSharpCompilerInfo(compConfig, configPath);
		}

		// Token: 0x06006436 RID: 25654 RVA: 0x0015FA4D File Offset: 0x0015DC4D
		internal static AssemblyBuilder GetDefaultAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies, VirtualPath configPath, string outputAssemblyName)
		{
			return CompilerType.GetDefaultAssemblyBuilder(compConfig, referencedAssemblies, configPath, null, outputAssemblyName);
		}

		// Token: 0x06006437 RID: 25655 RVA: 0x0015FA5C File Offset: 0x0015DC5C
		internal static AssemblyBuilder GetDefaultAssemblyBuilder(CompilationSection compConfig, ICollection referencedAssemblies, VirtualPath configPath, string generatedFilesDir, string outputAssemblyName)
		{
			CompilerType defaultCompilerTypeWithParams = CompilerType.GetDefaultCompilerTypeWithParams(compConfig, configPath);
			return defaultCompilerTypeWithParams.CreateAssemblyBuilder(compConfig, referencedAssemblies, generatedFilesDir, outputAssemblyName);
		}

		// Token: 0x040033D5 RID: 13269
		private Type _codeDomProviderType;

		// Token: 0x040033D6 RID: 13270
		private CompilerParameters _compilParams;
	}
}
