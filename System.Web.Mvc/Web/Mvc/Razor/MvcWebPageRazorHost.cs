using System;
using System.Web.Razor.Generator;
using System.Web.Razor.Parser;
using System.Web.WebPages.Razor;

namespace System.Web.Mvc.Razor
{
	/// <summary>Configures the ASP.NET Razor parser and code generator for a specified file.</summary>
	// Token: 0x020000D0 RID: 208
	public class MvcWebPageRazorHost : WebPageRazorHost
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Razor.MvcWebPageRazorHost" /> class. </summary>
		/// <param name="virtualPath">The virtual path of the ASP.NET Razor file.</param>
		/// <param name="physicalPath">The physical path of the ASP.NET Razor file.</param>
		// Token: 0x06000561 RID: 1377 RVA: 0x0000F10E File Offset: 0x0000D30E
		public MvcWebPageRazorHost(string virtualPath, string physicalPath)
			: base(virtualPath, physicalPath)
		{
			base.RegisterSpecialFile(RazorViewEngine.ViewStartFileName, typeof(ViewStartPage));
			base.DefaultPageBaseClass = typeof(WebViewPage).FullName;
			this.GetRidOfNamespace("System.Web.WebPages.Html");
		}

		/// <summary>Returns the ASP.NET MVC language-specific Razor code generator.</summary>
		/// <returns>The ASP.NET MVC language-specific Razor code generator.</returns>
		/// <param name="incomingCodeGenerator">The C# or Visual Basic code generator.</param>
		// Token: 0x06000562 RID: 1378 RVA: 0x0000F14D File Offset: 0x0000D34D
		public override RazorCodeGenerator DecorateCodeGenerator(RazorCodeGenerator incomingCodeGenerator)
		{
			if (incomingCodeGenerator is CSharpRazorCodeGenerator)
			{
				return new MvcCSharpRazorCodeGenerator(incomingCodeGenerator.ClassName, incomingCodeGenerator.RootNamespaceName, incomingCodeGenerator.SourceFileName, incomingCodeGenerator.Host);
			}
			return base.DecorateCodeGenerator(incomingCodeGenerator);
		}

		/// <summary>Returns the ASP.NET MVC language-specific Razor code parser using the specified language parser.</summary>
		/// <returns>The ASP.NET MVC language-specific Razor code parser.</returns>
		/// <param name="incomingCodeParser">The C# or Visual Basic code parser.</param>
		// Token: 0x06000563 RID: 1379 RVA: 0x0000F17C File Offset: 0x0000D37C
		public override ParserBase DecorateCodeParser(ParserBase incomingCodeParser)
		{
			if (incomingCodeParser is CSharpCodeParser)
			{
				return new MvcCSharpRazorCodeParser();
			}
			if (incomingCodeParser is VBCodeParser)
			{
				return new MvcVBRazorCodeParser();
			}
			return base.DecorateCodeParser(incomingCodeParser);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0000F1A1 File Offset: 0x0000D3A1
		private void GetRidOfNamespace(string ns)
		{
			if (this.NamespaceImports.Contains(ns))
			{
				this.NamespaceImports.Remove(ns);
			}
		}
	}
}
