using System;
using System.Collections.Generic;
using System.Web.Razor.Editor;
using System.Web.Razor.Text;
using System.Web.Razor.Tokenizer.Symbols;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Razor.Parser.SyntaxTree
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the auto-complete editing handler class.</summary>
	// Token: 0x02000006 RID: 6
	public class AutoCompleteEditHandler : SpanEditHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.AutoCompleteEditHandler" /> class.</summary>
		/// <param name="tokenizer">The tokenizer.</param>
		// Token: 0x06000036 RID: 54 RVA: 0x00002791 File Offset: 0x00000991
		public AutoCompleteEditHandler(Func<string, IEnumerable<ISymbol>> tokenizer)
			: base(tokenizer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.AutoCompleteEditHandler" /> class.</summary>
		/// <param name="tokenizer">The tokenizer.</param>
		/// <param name="accepted">The accepted characters.</param>
		// Token: 0x06000037 RID: 55 RVA: 0x0000279A File Offset: 0x0000099A
		public AutoCompleteEditHandler(Func<string, IEnumerable<ISymbol>> tokenizer, AcceptedCharacters accepted)
			: base(tokenizer, accepted)
		{
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets a value that indicates whether the auto-complete function is at the end of this span.</summary>
		/// <returns>true if the auto-complete function is at the end of this span; otherwise, false.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000027A4 File Offset: 0x000009A4
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000027AC File Offset: 0x000009AC
		public bool AutoCompleteAtEndOfSpan { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets a string value to auto-complete.</summary>
		/// <returns>A string value to auto-complete.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000027B5 File Offset: 0x000009B5
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000027BD File Offset: 0x000009BD
		public string AutoCompleteString { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates a parse result that can accept changes.</summary>
		/// <param name="target">The phase of the target.</param>
		/// <param name="normalizedChange">The normalized <see cref="T:System.Web.Razor.Text.TextChange" />.</param>
		// Token: 0x0600003C RID: 60 RVA: 0x000027C6 File Offset: 0x000009C6
		protected override PartialParseResult CanAcceptChange(Span target, TextChange normalizedChange)
		{
			if (((this.AutoCompleteAtEndOfSpan && SpanEditHandler.IsAtEndOfSpan(target, normalizedChange)) || SpanEditHandler.IsAtEndOfFirstLine(target, normalizedChange)) && normalizedChange.IsInsert && ParserHelpers.IsNewLine(normalizedChange.NewText) && this.AutoCompleteString != null)
			{
				return PartialParseResult.Rejected | PartialParseResult.AutoCompleteBlock;
			}
			return PartialParseResult.Rejected;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns the fully qualified type name of this instance.</summary>
		/// <returns>A String containing a fully qualified type name.</returns>
		// Token: 0x0600003D RID: 61 RVA: 0x00002808 File Offset: 0x00000A08
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				base.ToString(),
				",AutoComplete:[",
				this.AutoCompleteString ?? "<null>",
				"]",
				this.AutoCompleteAtEndOfSpan ? ";AtEnd" : ";AtEOL"
			});
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates whether this instance and a specified object are equal.</summary>
		/// <returns>true if <paramref name="obj" /> and this instance are the same type and represent the same value; otherwise, false.</returns>
		/// <param name="obj">The object.</param>
		// Token: 0x0600003E RID: 62 RVA: 0x00002864 File Offset: 0x00000A64
		public override bool Equals(object obj)
		{
			AutoCompleteEditHandler autoCompleteEditHandler = obj as AutoCompleteEditHandler;
			return base.Equals(obj) && autoCompleteEditHandler != null && string.Equals(autoCompleteEditHandler.AutoCompleteString, this.AutoCompleteString, StringComparison.Ordinal) && this.AutoCompleteAtEndOfSpan == autoCompleteEditHandler.AutoCompleteAtEndOfSpan;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
		// Token: 0x0600003F RID: 63 RVA: 0x000028A8 File Offset: 0x00000AA8
		public override int GetHashCode()
		{
			return HashCodeCombiner.Start().Add(base.GetHashCode()).Add(this.AutoCompleteString)
				.CombinedHash;
		}
	}
}
