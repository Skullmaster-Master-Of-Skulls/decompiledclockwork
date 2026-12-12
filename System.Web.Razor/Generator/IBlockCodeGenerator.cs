using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the <see cref="T:System.Web.Razor.Generator.IBlockCodeGenerator" /> for the webpages.</summary>
	// Token: 0x0200000D RID: 13
	public interface IBlockCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates the start block code for the razor.</summary>
		/// <param name="target">The target block.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x06000069 RID: 105
		void GenerateStartBlockCode(Block target, CodeGeneratorContext context);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates the end block code for the razor.</summary>
		/// <param name="target">The target block.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x0600006A RID: 106
		void GenerateEndBlockCode(Block target, CodeGeneratorContext context);
	}
}
