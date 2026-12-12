using System;
using System.CodeDom;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a type member code generator.</summary>
	// Token: 0x02000032 RID: 50
	public class TypeMemberCodeGenerator : SpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates code with a given target and context.</summary>
		/// <param name="target">The target where to generate the code.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x060001DE RID: 478 RVA: 0x00006E84 File Offset: 0x00005084
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			string text = context.BuildCodeString(delegate(CodeWriter cw)
			{
				cw.WriteSnippet(target.Content);
			});
			int num;
			string text2 = CodeGeneratorPaddingHelper.Pad(context.Host, text, target, out num);
			context.GeneratedClass.Members.Add(new CodeSnippetTypeMember(text2)
			{
				LinePragma = context.GenerateLinePragma(target, num)
			});
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns a string representation of this code.</summary>
		/// <returns>A string representation of this code.</returns>
		// Token: 0x060001DF RID: 479 RVA: 0x00006EF7 File Offset: 0x000050F7
		public override string ToString()
		{
			return "TypeMember";
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified object is equal to the current object.</summary>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare to.</param>
		// Token: 0x060001E0 RID: 480 RVA: 0x00006EFE File Offset: 0x000050FE
		public override bool Equals(object obj)
		{
			return obj is TypeMemberCodeGenerator;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Retrieves the hash code for this current instance.</summary>
		/// <returns>The hash code for this current instance.</returns>
		// Token: 0x060001E1 RID: 481 RVA: 0x00006F09 File Offset: 0x00005109
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
