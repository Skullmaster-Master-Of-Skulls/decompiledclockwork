using System;
using System.CodeDom.Compiler;
using Microsoft.CSharp;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	/// <summary>
	/// Provides access to instances of the .NET Compiler Platform C# code generator and code compiler.
	/// </summary>
	// Token: 0x02000004 RID: 4
	public sealed class CSharpCodeProvider : CSharpCodeProvider
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		// Token: 0x0600001F RID: 31 RVA: 0x00002F00 File Offset: 0x00001100
		public CSharpCodeProvider()
			: this(null)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002F09 File Offset: 0x00001109
		internal CSharpCodeProvider(ICompilerSettings compilerSettings = null)
		{
			this._compilerSettings = ((compilerSettings == null) ? CompilationSettingsHelper.CSC2 : compilerSettings);
		}

		/// <summary>
		/// Gets an instance of the .NET Compiler Platform C# code compiler.
		/// </summary>
		/// <returns>An instance of the .NET Compiler Platform C# code compiler</returns>
		// Token: 0x06000021 RID: 33 RVA: 0x00002F22 File Offset: 0x00001122
		[Obsolete("Callers should not use the ICodeCompiler interface and should instead use the methods directly on the CodeDomProvider class.")]
		public override ICodeCompiler CreateCompiler()
		{
			return new CSharpCompiler(this, this._compilerSettings);
		}

		// Token: 0x04000006 RID: 6
		private ICompilerSettings _compilerSettings;
	}
}
