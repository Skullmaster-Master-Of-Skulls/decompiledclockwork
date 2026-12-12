using System;
using System.Web.Razor.Generator;
using System.Web.Razor.Parser;
using Microsoft.VisualBasic;

namespace System.Web.Razor
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a language generator and provider of the VB razor code.</summary>
	// Token: 0x02000086 RID: 134
	public class VBRazorCodeLanguage : RazorCodeLanguage
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the language name.</summary>
		/// <returns>The language name.</returns>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00016416 File Offset: 0x00014616
		public override string LanguageName
		{
			get
			{
				return "vb";
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the type of CodeDomProvider.</summary>
		/// <returns>The type of CodeDomProvider.</returns>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001641D File Offset: 0x0001461D
		public override Type CodeDomProviderType
		{
			get
			{
				return typeof(VBCodeProvider);
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Creates a code parser in a <see cref="T:System.Web.Razor.Parser.ParserBase" />.</summary>
		/// <returns>A code parser in a <see cref="T:System.Web.Razor.Parser.ParserBase" />.</returns>
		// Token: 0x060005AA RID: 1450 RVA: 0x00016429 File Offset: 0x00014629
		public override ParserBase CreateCodeParser()
		{
			return new VBCodeParser();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Creates the code language generator.</summary>
		/// <returns>The code language generator.</returns>
		/// <param name="className">The name of the class.</param>
		/// <param name="rootNamespaceName">The root namespace name.</param>
		/// <param name="sourceFileName">The source File name.</param>
		/// <param name="host">The <see cref="T:System.Web.Razor.RazorEngineHost" />.</param>
		// Token: 0x060005AB RID: 1451 RVA: 0x00016430 File Offset: 0x00014630
		public override RazorCodeGenerator CreateCodeGenerator(string className, string rootNamespaceName, string sourceFileName, RazorEngineHost host)
		{
			return new VBRazorCodeGenerator(className, rootNamespaceName, sourceFileName, host);
		}

		// Token: 0x040002FC RID: 764
		private const string VBLanguageName = "vb";
	}
}
