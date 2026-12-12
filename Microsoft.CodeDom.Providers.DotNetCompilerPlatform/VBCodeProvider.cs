using System;
using System.CodeDom.Compiler;
using Microsoft.VisualBasic;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	/// <summary>
	/// Provides access to instances of the .NET Compiler Platform VB code generator and code compiler.
	/// </summary>
	// Token: 0x02000009 RID: 9
	public sealed class VBCodeProvider : VBCodeProvider
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		// Token: 0x0600002C RID: 44 RVA: 0x00002FEE File Offset: 0x000011EE
		public VBCodeProvider()
			: this(null)
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002FF7 File Offset: 0x000011F7
		internal VBCodeProvider(ICompilerSettings compilerSettings = null)
		{
			this._compilerSettings = ((compilerSettings == null) ? CompilationSettingsHelper.VBC2 : compilerSettings);
		}

		/// <summary>
		/// Gets an instance of the .NET Compiler Platform VB code compiler.
		/// </summary>
		/// <returns>An instance of the .NET Compiler Platform VB code compiler</returns>
		// Token: 0x0600002E RID: 46 RVA: 0x00003010 File Offset: 0x00001210
		[Obsolete("Callers should not use the ICodeCompiler interface and should instead use the methods directly on the CodeDomProvider class.")]
		public override ICodeCompiler CreateCompiler()
		{
			return new VBCompiler(this, this._compilerSettings);
		}

		// Token: 0x0400000C RID: 12
		private ICompilerSettings _compilerSettings;
	}
}
