using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Razor.Editor;
using System.Web.Razor.Generator;
using System.Web.Razor.Text;
using System.Web.Razor.Tokenizer.Symbols;

namespace System.Web.Razor.Parser.SyntaxTree
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the span builder for the syntax tree.</summary>
	// Token: 0x0200004B RID: 75
	public class SpanBuilder
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.SpanBuilder" /> class.</summary>
		/// <param name="original">The original span.</param>
		// Token: 0x06000359 RID: 857 RVA: 0x0000DEBC File Offset: 0x0000C0BC
		public SpanBuilder(Span original)
		{
			this.Kind = original.Kind;
			this._symbols = new List<ISymbol>(original.Symbols);
			this.EditHandler = original.EditHandler;
			this.CodeGenerator = original.CodeGenerator;
			this.Start = original.Start;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.SpanBuilder" /> class.</summary>
		// Token: 0x0600035A RID: 858 RVA: 0x0000DF26 File Offset: 0x0000C126
		public SpanBuilder()
		{
			this.Reset();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the source location of the span builder.</summary>
		/// <returns>The source location of the span builder.</returns>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000DF4A File Offset: 0x0000C14A
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0000DF52 File Offset: 0x0000C152
		public SourceLocation Start { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the span kind of the span builder.</summary>
		/// <returns>The span kind of the span builder.</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000DF5B File Offset: 0x0000C15B
		// (set) Token: 0x0600035E RID: 862 RVA: 0x0000DF63 File Offset: 0x0000C163
		public SpanKind Kind { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the symbols for a generic read-only collection.</summary>
		/// <returns>The symbols for a generic read-only collection.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000DF6C File Offset: 0x0000C16C
		public ReadOnlyCollection<ISymbol> Symbols
		{
			get
			{
				return new ReadOnlyCollection<ISymbol>(this._symbols);
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the span edit handler of the builder.</summary>
		/// <returns>The span edit handler of the builder.</returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000DF79 File Offset: 0x0000C179
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000DF81 File Offset: 0x0000C181
		public SpanEditHandler EditHandler { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the span code generator.</summary>
		/// <returns>The span code generator.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000DF8A File Offset: 0x0000C18A
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000DF92 File Offset: 0x0000C192
		public ISpanCodeGenerator CodeGenerator { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Resets the span builder.</summary>
		// Token: 0x06000364 RID: 868 RVA: 0x0000DFA4 File Offset: 0x0000C1A4
		public void Reset()
		{
			this._symbols = new List<ISymbol>();
			this.EditHandler = SpanEditHandler.CreateDefault((string s) => Enumerable.Empty<ISymbol>());
			this.CodeGenerator = SpanCodeGenerator.Null;
			this.Start = SourceLocation.Zero;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Builds a span builder for this instance.</summary>
		/// <returns>A span builder for this instance.</returns>
		// Token: 0x06000365 RID: 869 RVA: 0x0000DFFA File Offset: 0x0000C1FA
		public Span Build()
		{
			return new Span(this);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Clears the symbols of the span builder.</summary>
		// Token: 0x06000366 RID: 870 RVA: 0x0000E002 File Offset: 0x0000C202
		public void ClearSymbols()
		{
			this._symbols.Clear();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Accepts the given symbol for the span builder.</summary>
		/// <param name="symbol">The symbol builder.</param>
		// Token: 0x06000367 RID: 871 RVA: 0x0000E010 File Offset: 0x0000C210
		public void Accept(ISymbol symbol)
		{
			if (symbol == null)
			{
				return;
			}
			if (this._symbols.Count == 0)
			{
				this.Start = symbol.Start;
				symbol.ChangeStart(SourceLocation.Zero);
				this._tracker.CurrentLocation = SourceLocation.Zero;
			}
			else
			{
				symbol.ChangeStart(this._tracker.CurrentLocation);
			}
			this._symbols.Add(symbol);
			this._tracker.UpdateLocation(symbol.Content);
		}

		// Token: 0x040000E8 RID: 232
		private IList<ISymbol> _symbols = new List<ISymbol>();

		// Token: 0x040000E9 RID: 233
		private SourceLocationTracker _tracker = new SourceLocationTracker();
	}
}
