using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Razor.Parser.SyntaxTree;
using System.Web.Razor.Text;
using System.Web.Razor.Tokenizer;
using System.Web.Razor.Tokenizer.Symbols;

namespace System.Web.Razor.Parser
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Provides methods that define the behavior of a Razor code language.</summary>
	/// <typeparam name="TTokenizer">The type of the code tokenizer for the Razor language.</typeparam>
	/// <typeparam name="TSymbol">The type for the language symbol.</typeparam>
	/// <typeparam name="TSymbolType">The enumeration type for the language symbol.</typeparam>
	// Token: 0x0200003E RID: 62
	public abstract class LanguageCharacteristics<TTokenizer, TSymbol, TSymbolType> where TTokenizer : Tokenizer<TSymbol, TSymbolType> where TSymbol : SymbolBase<TSymbolType>
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the actual symbol for the given language symbol type.</summary>
		/// <returns>The actual symbol for the given language symbol type.</returns>
		/// <param name="type">The language symbol type to get.</param>
		// Token: 0x060002D0 RID: 720
		public abstract string GetSample(TSymbolType type);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates a Razor code language tokenizer for the specified source document.</summary>
		/// <returns>A Razor code language tokenizer for the specified source document.</returns>
		/// <param name="source">The source document.</param>
		// Token: 0x060002D1 RID: 721
		public abstract TTokenizer CreateTokenizer(ITextDocument source);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the opposite bracket symbol for the specified bracket symbol.</summary>
		/// <returns>The opposite bracket symbol for the specified bracket symbol.</returns>
		/// <param name="bracket">The bracket symbol to flip.</param>
		// Token: 0x060002D2 RID: 722
		public abstract TSymbolType FlipBracket(TSymbolType bracket);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates a code language symbol with the specified source location as the start marker.</summary>
		/// <returns>The symbol for the code language.</returns>
		/// <param name="location">The source location as the start marker.</param>
		// Token: 0x060002D3 RID: 723
		public abstract TSymbol CreateMarkerSymbol(SourceLocation location);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Splits the specified string into tokens.</summary>
		/// <returns>The collection of token.</returns>
		/// <param name="content">The string to tokenize.</param>
		// Token: 0x060002D4 RID: 724 RVA: 0x0000B444 File Offset: 0x00009644
		public virtual IEnumerable<TSymbol> TokenizeString(string content)
		{
			return this.TokenizeString(SourceLocation.Zero, content);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Splits the specified string into tokens.</summary>
		/// <returns>The collection of token.</returns>
		/// <param name="start">The source location as the start marker for the tokenizer.</param>
		/// <param name="input">The string to tokenize.</param>
		// Token: 0x060002D5 RID: 725 RVA: 0x0000B628 File Offset: 0x00009828
		public virtual IEnumerable<TSymbol> TokenizeString(SourceLocation start, string input)
		{
			using (SeekableTextReader reader = new SeekableTextReader(input))
			{
				TTokenizer tok = this.CreateTokenizer(reader);
				TSymbol sym;
				while ((sym = tok.NextSymbol()) != null)
				{
					sym.OffsetStart(start);
					yield return sym;
				}
			}
			yield break;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is a whitespace type.</summary>
		/// <returns>true if the symbol is a whitespace type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002D6 RID: 726 RVA: 0x0000B653 File Offset: 0x00009853
		public virtual bool IsWhiteSpace(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.WhiteSpace);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is a new line type.</summary>
		/// <returns>true if the symbol is a new line type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002D7 RID: 727 RVA: 0x0000B65D File Offset: 0x0000985D
		public virtual bool IsNewLine(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.NewLine);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is an identifier type.</summary>
		/// <returns>true if the symbol is an identifier type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002D8 RID: 728 RVA: 0x0000B667 File Offset: 0x00009867
		public virtual bool IsIdentifier(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.Identifier);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is a keyword type.</summary>
		/// <returns>true if the symbol is a keyword type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002D9 RID: 729 RVA: 0x0000B671 File Offset: 0x00009871
		public virtual bool IsKeyword(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.Keyword);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is a transition type.</summary>
		/// <returns>true if the symbol is a transition type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002DA RID: 730 RVA: 0x0000B67B File Offset: 0x0000987B
		public virtual bool IsTransition(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.Transition);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is a comment start type.</summary>
		/// <returns>true if the symbol is a comment start type; otherwise, false. </returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002DB RID: 731 RVA: 0x0000B685 File Offset: 0x00009885
		public virtual bool IsCommentStart(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.CommentStart);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is a comment star type.</summary>
		/// <returns>true if the symbol is a comment star type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002DC RID: 732 RVA: 0x0000B68F File Offset: 0x0000988F
		public virtual bool IsCommentStar(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.CommentStar);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is a comment body type.</summary>
		/// <returns>true if the symbol is a comment body type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002DD RID: 733 RVA: 0x0000B699 File Offset: 0x00009899
		public virtual bool IsCommentBody(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.CommentBody);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is an unknown type.</summary>
		/// <returns>true if the symbol is an unknown type; otherwise, false.</returns>
		/// <param name="symbol">The symbol to check.</param>
		// Token: 0x060002DE RID: 734 RVA: 0x0000B6A3 File Offset: 0x000098A3
		public virtual bool IsUnknown(TSymbol symbol)
		{
			return this.IsKnownSymbolType(symbol, KnownSymbolType.Unknown);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol type is a known symbol type.</summary>
		/// <returns>true if the symbol type is a known symbol type; otherwise, false.</returns>
		/// <param name="symbol">The symbol whose type is to be checked.</param>
		/// <param name="type">The known type of the symbol.</param>
		// Token: 0x060002DF RID: 735 RVA: 0x0000B6AD File Offset: 0x000098AD
		public virtual bool IsKnownSymbolType(TSymbol symbol, KnownSymbolType type)
		{
			return symbol != null && object.Equals(symbol.Type, this.GetKnownSymbolType(type));
		}

		/// <summary>Splits the content of the code language symbol at the specified index.</summary>
		/// <returns>A tuple of code language symbol.</returns>
		/// <param name="symbol">The symbol whose content is to be splitted.</param>
		/// <param name="splitAt">The index where the split occurs.</param>
		/// <param name="leftType">The enumeration type for the language symbol.</param>
		// Token: 0x060002E0 RID: 736 RVA: 0x0000B6DC File Offset: 0x000098DC
		public virtual Tuple<TSymbol, TSymbol> SplitSymbol(TSymbol symbol, int splitAt, TSymbolType leftType)
		{
			TSymbol tsymbol = this.CreateSymbol(symbol.Start, symbol.Content.Substring(0, splitAt), leftType, Enumerable.Empty<RazorError>());
			TSymbol tsymbol2 = default(TSymbol);
			if (splitAt < symbol.Content.Length)
			{
				tsymbol2 = this.CreateSymbol(SourceLocationTracker.CalculateNewLocation(symbol.Start, tsymbol.Content), symbol.Content.Substring(splitAt), symbol.Type, symbol.Errors);
			}
			return Tuple.Create<TSymbol, TSymbol>(tsymbol, tsymbol2);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the specific language symbol type for the given symbol type.</summary>
		/// <returns>The specific language symbol type for the given symbol type.</returns>
		/// <param name="type">The symbol type to get.</param>
		// Token: 0x060002E1 RID: 737
		public abstract TSymbolType GetKnownSymbolType(KnownSymbolType type);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the symbol is an unknown type.</summary>
		/// <returns>true if the symbol is an unknown type; otherwise, false.</returns>
		/// <param name="type">The known type of the symbol.</param>
		// Token: 0x060002E2 RID: 738 RVA: 0x0000B78E File Offset: 0x0000998E
		public virtual bool KnowsSymbolType(KnownSymbolType type)
		{
			return type == KnownSymbolType.Unknown || !object.Equals(this.GetKnownSymbolType(type), this.GetKnownSymbolType(KnownSymbolType.Unknown));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates a code language symbol with the specified source location with the specified source location as the start marker.</summary>
		/// <returns>The symbol for the code language.</returns>
		/// <param name="location">The source location as the start marker.</param>
		/// <param name="content">The content.</param>
		/// <param name="type">The enumeration type for the language symbol.</param>
		/// <param name="errors">The collection of error.</param>
		// Token: 0x060002E3 RID: 739
		protected abstract TSymbol CreateSymbol(SourceLocation location, string content, TSymbolType type, IEnumerable<RazorError> errors);
	}
}
