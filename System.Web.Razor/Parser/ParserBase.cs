using System;
using System.Web.Razor.Parser.SyntaxTree;
using System.Web.Razor.Resources;
using System.Web.Razor.Text;

namespace System.Web.Razor.Parser
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the parser base class for the razor.</summary>
	// Token: 0x0200003A RID: 58
	public abstract class ParserBase
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the <see cref="T:System.Web.Razor.Parser.ParserContext" />.</summary>
		/// <returns>The <see cref="T:System.Web.Razor.Parser.ParserContext" />.</returns>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000792D File Offset: 0x00005B2D
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00007935 File Offset: 0x00005B35
		public virtual ParserContext Context
		{
			get
			{
				return this._context;
			}
			set
			{
				this._context = value;
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets a value that indicates whether the parser is a markup parser.</summary>
		/// <returns>true if the parser is a markup parser; otherwise, false.</returns>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000793E File Offset: 0x00005B3E
		public virtual bool IsMarkupParser
		{
			get
			{
				return false;
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the other parser <see cref="T:System.Web.Razor.Parser.ParserBase" />.</summary>
		/// <returns>The other parser <see cref="T:System.Web.Razor.Parser.ParserBase" />.</returns>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000225 RID: 549
		protected abstract ParserBase OtherParser { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Builds a span for the parser base.</summary>
		/// <param name="span">The span builder.</param>
		/// <param name="start">The beginning of the source location.</param>
		/// <param name="content">The content.</param>
		// Token: 0x06000226 RID: 550
		public abstract void BuildSpan(SpanBuilder span, SourceLocation start, string content);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Blocks the parser.</summary>
		// Token: 0x06000227 RID: 551
		public abstract void ParseBlock();

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Creates documentation for the parse.</summary>
		// Token: 0x06000228 RID: 552 RVA: 0x00007941 File Offset: 0x00005B41
		public virtual void ParseDocument()
		{
			throw new NotSupportedException(RazorResources.ParserIsNotAMarkupParser);
		}

		/// <summary>Parses the section in ordered list of the elements.</summary>
		/// <param name="nestingSequences">The pair of nesting sequences.</param>
		/// <param name="caseSensitive">true if the case is sensitive; otherwise, false.</param>
		// Token: 0x06000229 RID: 553 RVA: 0x0000794D File Offset: 0x00005B4D
		public virtual void ParseSection(Tuple<string, string> nestingSequences, bool caseSensitive)
		{
			throw new NotSupportedException(RazorResources.ParserIsNotAMarkupParser);
		}

		// Token: 0x0400009D RID: 157
		private ParserContext _context;
	}
}
