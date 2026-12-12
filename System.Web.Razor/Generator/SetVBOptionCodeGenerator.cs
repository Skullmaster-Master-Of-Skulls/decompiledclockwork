using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the conversion of the SetVBOptionCodeGenerator of the value.</summary>
	// Token: 0x0200002F RID: 47
	public class SetVBOptionCodeGenerator : SpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> class.</summary>
		/// <param name="optionName">The option name.</param>
		/// <param name="value">true if the object has a value; otherwise, false.</param>
		// Token: 0x060001CB RID: 459 RVA: 0x00006BAC File Offset: 0x00004DAC
		public SetVBOptionCodeGenerator(string optionName, bool value)
		{
			this.OptionName = optionName;
			this.Value = value;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the option name for the code generator.</summary>
		/// <returns>The option name for the code generator.</returns>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00006BC2 File Offset: 0x00004DC2
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00006BCA File Offset: 0x00004DCA
		public string OptionName { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets a value that indicates whether the <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> has a value.</summary>
		/// <returns>true if the <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> has a value; otherwise, false.</returns>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00006BD3 File Offset: 0x00004DD3
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00006BDB File Offset: 0x00004DDB
		public bool Value { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Strictly converts the <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> to the on and off value.</summary>
		/// <returns>The <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> strictly converts to the on and off value.</returns>
		/// <param name="onOffValue">true if the <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> strictly converts to the on and off value; otherwise, false.</param>
		// Token: 0x060001D0 RID: 464 RVA: 0x00006BE4 File Offset: 0x00004DE4
		public static SetVBOptionCodeGenerator Strict(bool onOffValue)
		{
			return new SetVBOptionCodeGenerator(SetVBOptionCodeGenerator.StrictCodeDomOptionName, !onOffValue);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Converts the <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> explicitly to the on and off value.</summary>
		/// <returns>The <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> explicitly converts to the on and off value.</returns>
		/// <param name="onOffValue">true if the <see cref="T:System.Web.Razor.Generator.SetVBOptionCodeGenerator" /> converts to on and off value; otherwise, false.</param>
		// Token: 0x060001D1 RID: 465 RVA: 0x00006BF4 File Offset: 0x00004DF4
		public static SetVBOptionCodeGenerator Explicit(bool onOffValue)
		{
			return new SetVBOptionCodeGenerator(SetVBOptionCodeGenerator.ExplicitCodeDomOptionName, onOffValue);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates code for the specified parameters.</summary>
		/// <param name="target">The target.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x060001D2 RID: 466 RVA: 0x00006C01 File Offset: 0x00004E01
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			context.CompileUnit.UserData[this.OptionName] = this.Value;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns a String that represents the current Object.</summary>
		/// <returns>A String that represents the current Object.</returns>
		// Token: 0x060001D3 RID: 467 RVA: 0x00006C24 File Offset: 0x00004E24
		public override string ToString()
		{
			return string.Concat(new object[] { "Option:", this.OptionName, "=", this.Value });
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the strict code Dom option name.</summary>
		// Token: 0x04000081 RID: 129
		public static readonly string StrictCodeDomOptionName = "AllowLateBound";

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the explicit code Dom option name.</summary>
		// Token: 0x04000082 RID: 130
		public static readonly string ExplicitCodeDomOptionName = "RequireVariableDeclaration";
	}
}
