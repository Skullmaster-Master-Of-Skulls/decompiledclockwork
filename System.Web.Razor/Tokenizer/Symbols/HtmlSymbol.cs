using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Razor.Parser.SyntaxTree;
using System.Web.Razor.Text;

namespace System.Web.Razor.Tokenizer.Symbols
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the Html symbols.</summary>
	// Token: 0x02000080 RID: 128
	public class HtmlSymbol : SymbolBase<HtmlSymbolType>
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbol" /> class.</summary>
		/// <param name="offset">The location of the symbol.</param>
		/// <param name="line">The exact line the symbol is found.</param>
		/// <param name="column">The column number the symbol is found.</param>
		/// <param name="content">The content value.</param>
		/// <param name="type">The <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbolType" />.</param>
		// Token: 0x06000576 RID: 1398 RVA: 0x00015784 File Offset: 0x00013984
		public HtmlSymbol(int offset, int line, int column, string content, HtmlSymbolType type)
			: this(new SourceLocation(offset, line, column), content, type, Enumerable.Empty<RazorError>())
		{
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbol" /> class.</summary>
		/// <param name="start">The start of the source location.</param>
		/// <param name="content">The content value.</param>
		/// <param name="type">The <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbolType" />.</param>
		// Token: 0x06000577 RID: 1399 RVA: 0x0001579D File Offset: 0x0001399D
		public HtmlSymbol(SourceLocation start, string content, HtmlSymbolType type)
			: base(start, content, type, Enumerable.Empty<RazorError>())
		{
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbol" /> class.</summary>
		/// <param name="offset">The location of the symbol.</param>
		/// <param name="line">The exact line the symbol is found.</param>
		/// <param name="column">The column number the symbol is found.</param>
		/// <param name="content">The content value.</param>
		/// <param name="type">The <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbolType" />.</param>
		/// <param name="errors">The razor error.</param>
		// Token: 0x06000578 RID: 1400 RVA: 0x000157AD File Offset: 0x000139AD
		public HtmlSymbol(int offset, int line, int column, string content, HtmlSymbolType type, IEnumerable<RazorError> errors)
			: base(new SourceLocation(offset, line, column), content, type, errors)
		{
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbol" /> class.</summary>
		/// <param name="start">The start of the source location.</param>
		/// <param name="content">The content value.</param>
		/// <param name="type">The <see cref="T:System.Web.Razor.Tokenizer.Symbols.HtmlSymbolType" />.</param>
		/// <param name="errors">The razor error.</param>
		// Token: 0x06000579 RID: 1401 RVA: 0x000157C3 File Offset: 0x000139C3
		public HtmlSymbol(SourceLocation start, string content, HtmlSymbolType type, IEnumerable<RazorError> errors)
			: base(start, content, type, errors)
		{
		}
	}
}
