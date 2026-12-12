using System;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.Data.OData.Query
{
	/// <summary>Use this class to represent a lexical expression token.</summary>
	// Token: 0x020000C7 RID: 199
	[DebuggerDisplay("{InternalKind} @ {Position}: [{Text}]")]
	internal struct ExpressionToken
	{
		/// <summary>Checks whether this token is a comparison operator.</summary>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0001118C File Offset: 0x0000F38C
		internal bool IsComparisonOperator
		{
			get
			{
				return this.Kind == ExpressionTokenKind.Identifier && (this.Text == "eq" || this.Text == "ne" || this.Text == "lt" || this.Text == "gt" || this.Text == "le" || this.Text == "ge");
			}
		}

		/// <summary>Checks whether this token is an equality operator.</summary>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00011210 File Offset: 0x0000F410
		internal bool IsEqualityOperator
		{
			get
			{
				return this.Kind == ExpressionTokenKind.Identifier && (this.Text == "eq" || this.Text == "ne");
			}
		}

		/// <summary>Checks whether this token is a valid token for a key value.</summary>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00011244 File Offset: 0x0000F444
		internal bool IsKeyValueToken
		{
			get
			{
				return this.Kind == ExpressionTokenKind.BinaryLiteral || this.Kind == ExpressionTokenKind.BooleanLiteral || this.Kind == ExpressionTokenKind.DateTimeLiteral || this.Kind == ExpressionTokenKind.DateTimeOffsetLiteral || this.Kind == ExpressionTokenKind.TimeLiteral || this.Kind == ExpressionTokenKind.GuidLiteral || this.Kind == ExpressionTokenKind.StringLiteral || this.Kind == ExpressionTokenKind.GeographyLiteral || this.Kind == ExpressionTokenKind.GeometryLiteral || ExpressionLexerUtils.IsNumeric(this.Kind);
			}
		}

		/// <summary>Checks whether this token is a valid token for a function parameter.</summary>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x000112B6 File Offset: 0x0000F4B6
		internal bool IsFunctionParameterToken
		{
			get
			{
				return this.IsKeyValueToken || this.Kind == ExpressionTokenKind.BracketedExpression || this.Kind == ExpressionTokenKind.NullLiteral;
			}
		}

		/// <summary>Provides a string representation of this token.</summary>
		/// <returns>String representation of this token.</returns>
		// Token: 0x060004E4 RID: 1252 RVA: 0x000112D8 File Offset: 0x0000F4D8
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} @ {1}: [{2}]", new object[] { this.Kind, this.Position, this.Text });
		}

		/// <summary>Gets the current identifier text.</summary>
		/// <returns>The current identifier text.</returns>
		// Token: 0x060004E5 RID: 1253 RVA: 0x00011324 File Offset: 0x0000F524
		internal string GetIdentifier()
		{
			if (this.Kind != ExpressionTokenKind.Identifier)
			{
				string text = Strings.ExpressionToken_IdentifierExpected(this.Position);
				throw new ODataException(text);
			}
			return this.Text;
		}

		/// <summary>Checks that this token has the specified identifier.</summary>
		/// <param name="id">Identifier to check.</param>
		/// <returns>true if this is an identifier with the specified text.</returns>
		// Token: 0x060004E6 RID: 1254 RVA: 0x00011358 File Offset: 0x0000F558
		internal bool IdentifierIs(string id)
		{
			return this.Kind == ExpressionTokenKind.Identifier && this.Text == id;
		}

		/// <summary>Token representing gt keyword</summary>
		// Token: 0x040001A7 RID: 423
		internal static readonly ExpressionToken GreaterThan = new ExpressionToken
		{
			Text = "gt",
			Kind = ExpressionTokenKind.Identifier,
			Position = 0
		};

		/// <summary>Token representing eq keyword</summary>
		// Token: 0x040001A8 RID: 424
		internal static readonly ExpressionToken EqualsTo = new ExpressionToken
		{
			Text = "eq",
			Kind = ExpressionTokenKind.Identifier,
			Position = 0
		};

		/// <summary>Token representing lt keyword</summary>
		// Token: 0x040001A9 RID: 425
		internal static readonly ExpressionToken LessThan = new ExpressionToken
		{
			Text = "lt",
			Kind = ExpressionTokenKind.Identifier,
			Position = 0
		};

		/// <summary>InternalKind of token.</summary>
		// Token: 0x040001AA RID: 426
		internal ExpressionTokenKind Kind;

		/// <summary>Token text.</summary>
		// Token: 0x040001AB RID: 427
		internal string Text;

		/// <summary>Position of token.</summary>
		// Token: 0x040001AC RID: 428
		internal int Position;
	}
}
