using System;
using System.Collections.Generic;
using System.Web.Razor.Generator;
using System.Web.Razor.Parser;

namespace System.Web.Razor
{
	/// <summary>Represents the base for all Razor code language.This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x02000085 RID: 133
	public abstract class RazorCodeLanguage
	{
		/// <summary>Gets the list of language supported by the Razor code.This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>The list of language supported by the Razor code.</returns>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00016399 File Offset: 0x00014599
		public static IDictionary<string, RazorCodeLanguage> Languages
		{
			get
			{
				return RazorCodeLanguage._services;
			}
		}

		/// <summary>Gets the language name of the current Razor code, that is “csharp” or “vb”.This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>The language name of the current Razor code.</returns>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005A1 RID: 1441
		public abstract string LanguageName { get; }

		/// <summary>Gets the type of the CodeDOM provider.This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>The type of the CodeDOM provider.</returns>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060005A2 RID: 1442
		public abstract Type CodeDomProviderType { get; }

		/// <summary>Gets the language of the Razor code using the specified file extension.This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>The language of the Razor code.</returns>
		/// <param name="fileExtension">The file extension.</param>
		// Token: 0x060005A3 RID: 1443 RVA: 0x000163A0 File Offset: 0x000145A0
		public static RazorCodeLanguage GetLanguageByExtension(string fileExtension)
		{
			RazorCodeLanguage razorCodeLanguage = null;
			RazorCodeLanguage.Languages.TryGetValue(fileExtension.TrimStart(new char[] { '.' }), out razorCodeLanguage);
			return razorCodeLanguage;
		}

		/// <summary>Creates the code parser for the Razor code language.This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>The code parser for the Razor code language.</returns>
		// Token: 0x060005A4 RID: 1444
		public abstract ParserBase CreateCodeParser();

		/// <summary>Creates the code generator for the Razor code language.This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>The code generator for the Razor code language.</returns>
		/// <param name="className">The class name.</param>
		/// <param name="rootNamespaceName">The name of the root namespace.</param>
		/// <param name="sourceFileName">The source file name.</param>
		/// <param name="host">The Razor engine host.</param>
		// Token: 0x060005A5 RID: 1445
		public abstract RazorCodeGenerator CreateCodeGenerator(string className, string rootNamespaceName, string sourceFileName, RazorEngineHost host);

		// Token: 0x040002FB RID: 763
		private static IDictionary<string, RazorCodeLanguage> _services = new Dictionary<string, RazorCodeLanguage>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"cshtml",
				new CSharpRazorCodeLanguage()
			},
			{
				"vbhtml",
				new VBRazorCodeLanguage()
			}
		};
	}
}
