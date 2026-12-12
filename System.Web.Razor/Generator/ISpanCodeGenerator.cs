using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a phase of the code generator.</summary>
	// Token: 0x02000014 RID: 20
	public interface ISpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates code for the data model with the specified target and context.</summary>
		/// <param name="target">The target object.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x06000092 RID: 146
		void GenerateCode(Span target, CodeGeneratorContext context);
	}
}
