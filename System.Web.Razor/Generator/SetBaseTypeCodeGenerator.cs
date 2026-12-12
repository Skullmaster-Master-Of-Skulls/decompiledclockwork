using System;
using System.CodeDom;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Represents a code generator for set base type.</summary>
	// Token: 0x0200002C RID: 44
	public class SetBaseTypeCodeGenerator : SpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Initializes a new instance of the <see cref="T:System.Web.Razor.Generator.SetBaseTypeCodeGenerator" /> class.</summary>
		/// <param name="baseType">The set base type.</param>
		// Token: 0x060001AD RID: 429 RVA: 0x00006500 File Offset: 0x00004700
		public SetBaseTypeCodeGenerator(string baseType)
		{
			this.BaseType = baseType;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the set base type.</summary>
		/// <returns>The set base type.</returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000650F File Offset: 0x0000470F
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00006517 File Offset: 0x00004717
		public string BaseType { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Generates the code for this set base type.</summary>
		/// <param name="target">The source span that contains the set base type to generate code.</param>
		/// <param name="context">The context of the code generator.</param>
		// Token: 0x060001B0 RID: 432 RVA: 0x0000655C File Offset: 0x0000475C
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			context.GeneratedClass.BaseTypes.Clear();
			context.GeneratedClass.BaseTypes.Add(new CodeTypeReference(this.ResolveType(context, this.BaseType.Trim())));
			if (context.Host.DesignTimeMode)
			{
				int generatedCodeStart = 0;
				string text = context.BuildCodeString(delegate(CodeWriter cw)
				{
					generatedCodeStart = cw.WriteVariableDeclaration(target.Content, "__inheritsHelper", null);
					cw.WriteEndStatement();
				});
				int num;
				CodeSnippetStatement codeSnippetStatement = new CodeSnippetStatement(CodeGeneratorPaddingHelper.Pad(context.Host, text, target, generatedCodeStart, out num))
				{
					LinePragma = context.GenerateLinePragma(target, generatedCodeStart + num)
				};
				context.AddDesignTimeHelperStatement(codeSnippetStatement);
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Resolves the given set base type.</summary>
		/// <returns>The resolved set base type.</returns>
		/// <param name="context">The context of the code generator.</param>
		/// <param name="baseType">The set base type to resolve.</param>
		// Token: 0x060001B1 RID: 433 RVA: 0x00006630 File Offset: 0x00004830
		protected virtual string ResolveType(CodeGeneratorContext context, string baseType)
		{
			return baseType;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the string representation for this instance.</summary>
		/// <returns>The string representation for this instance.</returns>
		// Token: 0x060001B2 RID: 434 RVA: 0x00006633 File Offset: 0x00004833
		public override string ToString()
		{
			return "Base:" + this.BaseType;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified object is equal to this instance.</summary>
		/// <returns>true if the specified object is equal to this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060001B3 RID: 435 RVA: 0x00006648 File Offset: 0x00004848
		public override bool Equals(object obj)
		{
			SetBaseTypeCodeGenerator setBaseTypeCodeGenerator = obj as SetBaseTypeCodeGenerator;
			return setBaseTypeCodeGenerator != null && string.Equals(this.BaseType, setBaseTypeCodeGenerator.BaseType, StringComparison.Ordinal);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the hash code for this current instance.</summary>
		/// <returns>The hash code for this current instance.</returns>
		// Token: 0x060001B4 RID: 436 RVA: 0x00006673 File Offset: 0x00004873
		public override int GetHashCode()
		{
			return this.BaseType.GetHashCode();
		}
	}
}
