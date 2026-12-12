using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Razor.Parser.SyntaxTree;
using System.Web.Razor.Text;
using System.Web.Razor.Tokenizer.Symbols;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Razor.Editor
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Provides methods for handling the span edits.</summary>
	// Token: 0x02000005 RID: 5
	public class SpanEditHandler
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Initializes a new instance of the <see cref="T:System.Web.Razor.Editor.SpanEditHandler" /> class.</summary>
		/// <param name="tokenizer">The method used to parse string into tokens.</param>
		// Token: 0x0600001B RID: 27 RVA: 0x00002335 File Offset: 0x00000535
		public SpanEditHandler(Func<string, IEnumerable<ISymbol>> tokenizer)
			: this(tokenizer, AcceptedCharacters.Any)
		{
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Initializes a new instance of the <see cref="T:System.Web.Razor.Editor.SpanEditHandler" /> class.</summary>
		/// <param name="tokenizer">The method used to parse string into tokens.</param>
		/// <param name="accepted">One of the values of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.AcceptedCharacters" /> enumeration.</param>
		// Token: 0x0600001C RID: 28 RVA: 0x0000233F File Offset: 0x0000053F
		public SpanEditHandler(Func<string, IEnumerable<ISymbol>> tokenizer, AcceptedCharacters accepted)
		{
			this.AcceptedCharacters = accepted;
			this.Tokenizer = tokenizer;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets a value that specifies the accepted characters.</summary>
		/// <returns>One of the values of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.AcceptedCharacters" /> enumeration.</returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002355 File Offset: 0x00000555
		// (set) Token: 0x0600001E RID: 30 RVA: 0x0000235D File Offset: 0x0000055D
		public AcceptedCharacters AcceptedCharacters { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the editor hints.</summary>
		/// <returns>The editor hints.</returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000236E File Offset: 0x0000056E
		public EditorHints EditorHints { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the method used to parse string into tokens. </summary>
		/// <returns>The method used to parse string into tokens.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002377 File Offset: 0x00000577
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000237F File Offset: 0x0000057F
		public Func<string, IEnumerable<ISymbol>> Tokenizer { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates a new default span edit handler.</summary>
		/// <returns>A newly created default span edit handler.</returns>
		// Token: 0x06000023 RID: 35 RVA: 0x0000238F File Offset: 0x0000058F
		public static SpanEditHandler CreateDefault()
		{
			return SpanEditHandler.CreateDefault((string s) => Enumerable.Empty<ISymbol>());
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates a new default span edit handler.</summary>
		/// <returns>A newly created default span edit handler.</returns>
		/// <param name="tokenizer">The method used to parse string into tokens.</param>
		// Token: 0x06000024 RID: 36 RVA: 0x000023B3 File Offset: 0x000005B3
		public static SpanEditHandler CreateDefault(Func<string, IEnumerable<ISymbol>> tokenizer)
		{
			return new SpanEditHandler(tokenizer);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Applies the text change to the span.</summary>
		/// <returns>The result of the apply operation.</returns>
		/// <param name="target">The span to apply changes to.</param>
		/// <param name="change">The change to apply.</param>
		// Token: 0x06000025 RID: 37 RVA: 0x000023BB File Offset: 0x000005BB
		public virtual EditResult ApplyChange(Span target, TextChange change)
		{
			return this.ApplyChange(target, change, false);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Applies the text change to the span.</summary>
		/// <returns>The result of the apply operation.</returns>
		/// <param name="target">The span to apply changes to.</param>
		/// <param name="change">The change to apply.</param>
		/// <param name="force">true to accept partial result; otherwise, false.</param>
		// Token: 0x06000026 RID: 38 RVA: 0x000023C8 File Offset: 0x000005C8
		public virtual EditResult ApplyChange(Span target, TextChange change, bool force)
		{
			PartialParseResult partialParseResult = PartialParseResult.Accepted;
			TextChange textChange = change.Normalize();
			if (!force)
			{
				partialParseResult = this.CanAcceptChange(target, textChange);
			}
			if (partialParseResult.HasFlag(PartialParseResult.Accepted))
			{
				return new EditResult(partialParseResult, this.UpdateSpan(target, textChange));
			}
			return new EditResult(partialParseResult, new SpanBuilder(target));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the span owns the specified change.</summary>
		/// <returns>true if the span owns the specified change; otherwise, false.</returns>
		/// <param name="target">The span to check.</param>
		/// <param name="change">The change to check.</param>
		// Token: 0x06000027 RID: 39 RVA: 0x0000241C File Offset: 0x0000061C
		public virtual bool OwnsChange(Span target, TextChange change)
		{
			int num = target.Start.AbsoluteIndex + target.Length;
			int num2 = change.OldPosition + change.OldLength;
			return change.OldPosition >= target.Start.AbsoluteIndex && (num2 < num || (num2 == num && this.AcceptedCharacters != AcceptedCharacters.None));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the span can accept the specified change.</summary>
		/// <returns>true if the span can accept the specified change; otherwise, false.</returns>
		/// <param name="target">The span to check.</param>
		/// <param name="normalizedChange">The change to apply.</param>
		// Token: 0x06000028 RID: 40 RVA: 0x00002480 File Offset: 0x00000680
		protected virtual PartialParseResult CanAcceptChange(Span target, TextChange normalizedChange)
		{
			return PartialParseResult.Rejected;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Updates the span using the normalized change.</summary>
		/// <returns>The new span builder for the specified target.</returns>
		/// <param name="target">The span to update.</param>
		/// <param name="normalizedChange">The normalized change.</param>
		// Token: 0x06000029 RID: 41 RVA: 0x00002484 File Offset: 0x00000684
		protected virtual SpanBuilder UpdateSpan(Span target, TextChange normalizedChange)
		{
			string text = normalizedChange.ApplyChange(target);
			SpanBuilder spanBuilder = new SpanBuilder(target);
			spanBuilder.ClearSymbols();
			foreach (ISymbol symbol in this.Tokenizer(text))
			{
				symbol.OffsetStart(target.Start);
				spanBuilder.Accept(symbol);
			}
			if (target.Next != null)
			{
				SourceLocation sourceLocation = SourceLocationTracker.CalculateNewLocation(target.Start, text);
				target.Next.ChangeStart(sourceLocation);
			}
			return spanBuilder;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified change is at the end of first line of the span content.</summary>
		/// <returns>true if the specified change is at the end of first line of the span content; otherwise, false.</returns>
		/// <param name="target">The span to check.</param>
		/// <param name="change">The change to check.</param>
		// Token: 0x0600002A RID: 42 RVA: 0x00002528 File Offset: 0x00000728
		protected internal static bool IsAtEndOfFirstLine(Span target, TextChange change)
		{
			int num = target.Content.IndexOfAny(new char[] { '\r', '\n', '\u2028', '\u2029' });
			return num == -1 || change.OldPosition - target.Start.AbsoluteIndex <= num;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified change is at the end the span content and for insertion.</summary>
		/// <returns>true if the specified change is at the end the span content and for insertion; otherwise, false.</returns>
		/// <param name="target">The span to check.</param>
		/// <param name="change">The change to check.</param>
		// Token: 0x0600002B RID: 43 RVA: 0x00002574 File Offset: 0x00000774
		protected internal static bool IsEndInsertion(Span target, TextChange change)
		{
			return change.IsInsert && SpanEditHandler.IsAtEndOfSpan(target, change);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified change is at the end the span content and for deletion.</summary>
		/// <returns>true if the specified change is at the end the span content and for deletion; otherwise, false.</returns>
		/// <param name="target">The span to check.</param>
		/// <param name="change">The change to check.</param>
		// Token: 0x0600002C RID: 44 RVA: 0x00002588 File Offset: 0x00000788
		protected internal static bool IsEndDeletion(Span target, TextChange change)
		{
			return change.IsDelete && SpanEditHandler.IsAtEndOfSpan(target, change);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified change is at the end the span content and for replacement.</summary>
		/// <returns>true if the specified change is at the end the span content and for replacement; otherwise, false.</returns>
		/// <param name="target">The span to check.</param>
		/// <param name="change">The change to check.</param>
		// Token: 0x0600002D RID: 45 RVA: 0x0000259C File Offset: 0x0000079C
		protected internal static bool IsEndReplace(Span target, TextChange change)
		{
			return change.IsReplace && SpanEditHandler.IsAtEndOfSpan(target, change);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified change is at the end of the span.</summary>
		/// <returns>true if the specified change is at the end of the span; otherwise, false.</returns>
		/// <param name="target">The span to check.</param>
		/// <param name="change">The change to chek.</param>
		// Token: 0x0600002E RID: 46 RVA: 0x000025B0 File Offset: 0x000007B0
		protected internal static bool IsAtEndOfSpan(Span target, TextChange change)
		{
			return change.OldPosition + change.OldLength == target.Start.AbsoluteIndex + target.Length;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the old text from the span content.</summary>
		/// <returns>The old text from the span content.</returns>
		/// <param name="target">The span to get old text from.</param>
		/// <param name="change">The text change which contains the location of the old text.</param>
		// Token: 0x0600002F RID: 47 RVA: 0x000025E4 File Offset: 0x000007E4
		protected internal static string GetOldText(Span target, TextChange change)
		{
			return target.Content.Substring(change.OldPosition - target.Start.AbsoluteIndex, change.OldLength);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000261C File Offset: 0x0000081C
		internal static bool IsAdjacentOnRight(Span target, Span other)
		{
			return target.Start.AbsoluteIndex < other.Start.AbsoluteIndex && target.Start.AbsoluteIndex + target.Length == other.Start.AbsoluteIndex;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002670 File Offset: 0x00000870
		internal static bool IsAdjacentOnLeft(Span target, Span other)
		{
			return other.Start.AbsoluteIndex < target.Start.AbsoluteIndex && other.Start.AbsoluteIndex + other.Length == target.Start.AbsoluteIndex;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the string representation of the span edit handler.</summary>
		/// <returns>The string representation of the span edit handler.</returns>
		// Token: 0x06000032 RID: 50 RVA: 0x000026C4 File Offset: 0x000008C4
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				base.GetType().Name,
				";Accepts:",
				this.AcceptedCharacters,
				(this.EditorHints == EditorHints.None) ? string.Empty : (";Hints: " + this.EditorHints.ToString())
			});
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether this instance is equal to a specified object.</summary>
		/// <returns>true if the object is equal to the this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare with this instance.</param>
		// Token: 0x06000033 RID: 51 RVA: 0x00002730 File Offset: 0x00000930
		public override bool Equals(object obj)
		{
			SpanEditHandler spanEditHandler = obj as SpanEditHandler;
			return spanEditHandler != null && this.AcceptedCharacters == spanEditHandler.AcceptedCharacters && this.EditorHints == spanEditHandler.EditorHints;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the hash code for this instance.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x06000034 RID: 52 RVA: 0x00002765 File Offset: 0x00000965
		public override int GetHashCode()
		{
			return HashCodeCombiner.Start().Add(this.AcceptedCharacters).Add(this.EditorHints)
				.CombinedHash;
		}
	}
}
