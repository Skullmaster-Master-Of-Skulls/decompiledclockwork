using System;
using System.Web.Razor.Generator;
using System.Web.Razor.Parser;
using Microsoft.CSharp;

namespace System.Web.Razor
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Represents a Razor code language that is based on C# syntax.</summary>
	// Token: 0x02000090 RID: 144
	public class CSharpRazorCodeLanguage : RazorCodeLanguage
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the name of the C# code language.</summary>
		/// <returns>The name of the C# code language. Value is ‘csharp’.</returns>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001752F File Offset: 0x0001572F
		public override string LanguageName
		{
			get
			{
				return "csharp";
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the type of the code provider.</summary>
		/// <returns>The type of the code provider.</returns>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00017536 File Offset: 0x00015736
		public override Type CodeDomProviderType
		{
			get
			{
				return typeof(CSharpCodeProvider);
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates a new code parser for C# code language.</summary>
		/// <returns>The newly created code parser for C# code language.</returns>
		// Token: 0x06000622 RID: 1570 RVA: 0x00017542 File Offset: 0x00015742
		public override ParserBase CreateCodeParser()
		{
			return new CSharpCodeParser();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates a new Razor code generator based on C# code language.</summary>
		/// <returns>The newly created Razor code generator based on C# code language.</returns>
		/// <param name="className">The class name for the generated code.</param>
		/// <param name="rootNamespaceName">The name of the root namespace for the generated code.</param>
		/// <param name="sourceFileName">The name of the source code file.</param>
		/// <param name="host">The Razor engine host.</param>
		// Token: 0x06000623 RID: 1571 RVA: 0x00017549 File Offset: 0x00015749
		public override RazorCodeGenerator CreateCodeGenerator(string className, string rootNamespaceName, string sourceFileName, RazorEngineHost host)
		{
			return new CSharpRazorCodeGenerator(className, rootNamespaceName, sourceFileName, host);
		}

		// Token: 0x0400032B RID: 811
		private const string CSharpLanguageName = "csharp";
	}
}
