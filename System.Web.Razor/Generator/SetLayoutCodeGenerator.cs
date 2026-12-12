using System;
using System.CodeDom;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a code generator that sets layout for the web Razor.</summary>
	// Token: 0x02000019 RID: 25
	public class SetLayoutCodeGenerator : SpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Generator.SetLayoutCodeGenerator" /> class.</summary>
		/// <param name="layoutPath">The layout path.</param>
		// Token: 0x060000AB RID: 171 RVA: 0x00003BCB File Offset: 0x00001DCB
		public SetLayoutCodeGenerator(string layoutPath)
		{
			this.LayoutPath = layoutPath;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the path of the layout code.</summary>
		/// <returns>The path of the layout code.</returns>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003BDA File Offset: 0x00001DDA
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00003BE2 File Offset: 0x00001DE2
		public string LayoutPath { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates a layout code.</summary>
		/// <param name="target">The target where to generate the code.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x060000AE RID: 174 RVA: 0x00003BEC File Offset: 0x00001DEC
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			if (!context.Host.DesignTimeMode && !string.IsNullOrEmpty(context.Host.GeneratedClassContext.LayoutPropertyName))
			{
				context.TargetMethod.Statements.Add(new CodeAssignStatement(new CodePropertyReferenceExpression(null, context.Host.GeneratedClassContext.LayoutPropertyName), new CodePrimitiveExpression(this.LayoutPath)));
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns a string representation of this current instance.</summary>
		/// <returns>A string representation of this current instance.</returns>
		// Token: 0x060000AF RID: 175 RVA: 0x00003C5A File Offset: 0x00001E5A
		public override string ToString()
		{
			return "Layout: " + this.LayoutPath;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified object is equal to the current object.</summary>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare to.</param>
		// Token: 0x060000B0 RID: 176 RVA: 0x00003C6C File Offset: 0x00001E6C
		public override bool Equals(object obj)
		{
			SetLayoutCodeGenerator setLayoutCodeGenerator = obj as SetLayoutCodeGenerator;
			return setLayoutCodeGenerator != null && string.Equals(setLayoutCodeGenerator.LayoutPath, this.LayoutPath, StringComparison.Ordinal);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Retrieves a hash code for this current instance.</summary>
		/// <returns>A hash code for this current instance.</returns>
		// Token: 0x060000B1 RID: 177 RVA: 0x00003C97 File Offset: 0x00001E97
		public override int GetHashCode()
		{
			return this.LayoutPath.GetHashCode();
		}
	}
}
