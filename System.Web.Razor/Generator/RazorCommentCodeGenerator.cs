using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the razor comment code generator for the webpages.</summary>
	// Token: 0x02000018 RID: 24
	public class RazorCommentCodeGenerator : BlockCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates the start block code with the specified parameters.</summary>
		/// <param name="target">The target block.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x060000A8 RID: 168 RVA: 0x00003B74 File Offset: 0x00001D74
		public override void GenerateStartBlockCode(Block target, CodeGeneratorContext context)
		{
			if (!string.IsNullOrEmpty(context.CurrentBufferedStatement))
			{
				context.MarkEndOfGeneratedCode();
				context.BufferStatementFragment(context.BuildCodeString(delegate(CodeWriter cw)
				{
					cw.WriteLineContinuation();
				}));
			}
			context.FlushBufferedStatement();
		}
	}
}
