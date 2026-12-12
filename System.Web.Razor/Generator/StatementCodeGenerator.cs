using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Represents a code generator for the statement.</summary>
	// Token: 0x02000030 RID: 48
	public class StatementCodeGenerator : SpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Generates the code for the statement.</summary>
		/// <param name="target">The span source whose content contains the statement to generate.</param>
		/// <param name="context">The context of the code generator.</param>
		// Token: 0x060001D5 RID: 469 RVA: 0x00006C98 File Offset: 0x00004E98
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			context.FlushBufferedStatement();
			string text = context.BuildCodeString(delegate(CodeWriter cw)
			{
				cw.WriteSnippet(target.Content);
			});
			int characterIndex = target.Start.CharacterIndex;
			int num;
			text = CodeGeneratorPaddingHelper.PadStatement(context.Host, text, target, ref characterIndex, out num);
			context.AddStatement(text, context.GenerateLinePragma(target, num));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the string representation for this instance.</summary>
		/// <returns>The string representation for this instance.</returns>
		// Token: 0x060001D6 RID: 470 RVA: 0x00006D0B File Offset: 0x00004F0B
		public override string ToString()
		{
			return "Stmt";
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified object is equal to this instance.</summary>
		/// <returns>true if the specified object is equal to this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060001D7 RID: 471 RVA: 0x00006D12 File Offset: 0x00004F12
		public override bool Equals(object obj)
		{
			return obj is StatementCodeGenerator;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the hash code for this current instance.</summary>
		/// <returns>The hash code for this current instance.</returns>
		// Token: 0x060001D8 RID: 472 RVA: 0x00006D1D File Offset: 0x00004F1D
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
