using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a literal value.
	/// </summary>
	// Token: 0x020000CD RID: 205
	internal sealed class LiteralToken : QueryToken
	{
		/// <summary>
		/// Create a new LiteralToken given value and originalText
		/// </summary>
		/// <param name="value">The value of the literal. This is a parsed primitive value.</param>
		// Token: 0x060004FF RID: 1279 RVA: 0x00011590 File Offset: 0x0000F790
		public LiteralToken(object value)
		{
			this.value = value;
		}

		/// <summary>
		/// Create a new LiteralToken given value and originalText
		/// </summary>
		/// <param name="value">The value of the literal. This is a parsed primitive value.</param>
		/// <param name="originalText">The original text value of the literal.</param>
		/// <remarks>This is used only internally to simulate correct compat behavior with WCF DS.
		/// We should only use this during type promotion when applying metadata.</remarks>
		// Token: 0x06000500 RID: 1280 RVA: 0x0001159F File Offset: 0x0000F79F
		internal LiteralToken(object value, string originalText)
			: this(value)
		{
			this.originalText = originalText;
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x000115AF File Offset: 0x0000F7AF
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.Literal;
			}
		}

		/// <summary>
		/// The value of the literal. This is a parsed primitive value.
		/// </summary>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x000115B2 File Offset: 0x0000F7B2
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// The original text value of the literal.
		/// </summary>
		/// <remarks>This is used only internally to simulate correct compat behavior with WCF DS.
		/// We should only use this during type promotion when applying metadata.</remarks>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x000115BA File Offset: 0x0000F7BA
		internal string OriginalText
		{
			get
			{
				return this.originalText;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000504 RID: 1284 RVA: 0x000115C2 File Offset: 0x0000F7C2
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// The original text value of the literal.
		/// </summary>
		/// <remarks>This is used only internally to simulate correct compat behavior with WCF DS.
		/// We should only use this during type promotion when applying metadata.</remarks>
		// Token: 0x040001DA RID: 474
		private readonly string originalText;

		/// <summary>
		/// The value of the literal. This is a parsed primitive value.
		/// </summary>
		// Token: 0x040001DB RID: 475
		private readonly object value;
	}
}
