using System;
using System.CodeDom;
using System.Web.Razor.Parser.SyntaxTree;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Represents a code generator for Razor directive attribute. </summary>
	// Token: 0x02000025 RID: 37
	public class RazorDirectiveAttributeCodeGenerator : SpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Initializes a new instance of the <see cref="T:System.Web.Razor.Generator.RazorDirectiveAttributeCodeGenerator" /> class.</summary>
		/// <param name="name">The name of the directive attribute.</param>
		/// <param name="value">The value of the directive attribute.</param>
		// Token: 0x06000153 RID: 339 RVA: 0x00005254 File Offset: 0x00003454
		public RazorDirectiveAttributeCodeGenerator(string name, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(CommonResources.Argument_Cannot_Be_Null_Or_Empty, "name");
			}
			this.Name = name;
			this.Value = value ?? string.Empty;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the name of the directive attribute.</summary>
		/// <returns>The name of the directive attribute.</returns>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000154 RID: 340 RVA: 0x0000528B File Offset: 0x0000348B
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00005293 File Offset: 0x00003493
		public string Name { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the value of the directive attribute.</summary>
		/// <returns>The value of the directive attribute.</returns>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000529C File Offset: 0x0000349C
		// (set) Token: 0x06000157 RID: 343 RVA: 0x000052A4 File Offset: 0x000034A4
		public string Value { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Generates the code for the directive attribute.</summary>
		/// <param name="target">The source span whose content represents the directive attribute to generate.</param>
		/// <param name="context">The context of the code generator.</param>
		// Token: 0x06000158 RID: 344 RVA: 0x000052B0 File Offset: 0x000034B0
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			CodeTypeReference codeTypeReference = new CodeTypeReference(typeof(RazorDirectiveAttribute));
			CodeAttributeDeclaration codeAttributeDeclaration = new CodeAttributeDeclaration(codeTypeReference, new CodeAttributeArgument[]
			{
				new CodeAttributeArgument(new CodePrimitiveExpression(this.Name)),
				new CodeAttributeArgument(new CodePrimitiveExpression(this.Value))
			});
			context.GeneratedClass.CustomAttributes.Add(codeAttributeDeclaration);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the string representation for this instance.</summary>
		/// <returns>The string representation for this instance.</returns>
		// Token: 0x06000159 RID: 345 RVA: 0x00005314 File Offset: 0x00003514
		public override string ToString()
		{
			return "Directive: " + this.Name + ", Value: " + this.Value;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified object is equal to this instance.</summary>
		/// <returns>true if the specified object is equal to this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x0600015A RID: 346 RVA: 0x00005334 File Offset: 0x00003534
		public override bool Equals(object obj)
		{
			RazorDirectiveAttributeCodeGenerator razorDirectiveAttributeCodeGenerator = obj as RazorDirectiveAttributeCodeGenerator;
			return razorDirectiveAttributeCodeGenerator != null && this.Name.Equals(razorDirectiveAttributeCodeGenerator.Name, StringComparison.OrdinalIgnoreCase) && this.Value.Equals(razorDirectiveAttributeCodeGenerator.Value, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the hash code for this instance.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x0600015B RID: 347 RVA: 0x00005373 File Offset: 0x00003573
		public override int GetHashCode()
		{
			return Tuple.Create<string, string>(this.Name.ToUpperInvariant(), this.Value.ToUpperInvariant()).GetHashCode();
		}
	}
}
