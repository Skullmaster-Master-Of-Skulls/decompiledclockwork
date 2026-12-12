using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Microsoft.Data.OData.Query
{
	/// <summary>Use this class to parse an expression in the OData URI format.</summary>
	/// <remarks>
	/// Literals (non-normative "handy" reference - see spec for correct expression):
	/// Null            null
	/// Boolean         true | false
	/// Int32           (digit+)
	/// Int64           (digit+)(L|l)
	/// Decimal         (digit+ ['.' digit+])(M|m)
	/// Float           (digit+ ['.' digit+][e|E [+|-] digit+)(f|F)
	/// Double          (digit+ ['.' digit+][e|E [+|-] digit+)
	/// String          "'" .* "'"
	/// DateTime        datetime"'"dddd-dd-dd[T|' ']dd:mm[ss[.fffffff]]"'"
	/// DateTimeOffset  datetimeoffset"'"dddd-dd-dd[T|' ']dd:mm[ss[.fffffff]]-dd:mm"'"
	/// Time            time"'"dd:mm[ss[.fffffff]]"'"
	/// Binary          (binary|X)'digit*'
	/// GUID            guid'digit*'
	/// </remarks>
	// Token: 0x020000C5 RID: 197
	[DebuggerDisplay("ExpressionLexer ({text} @ {textPos} [{token}]")]
	internal sealed class ExpressionLexer
	{
		/// <summary>Initializes a new <see cref="T:Microsoft.Data.OData.Query.ExpressionLexer" />.</summary>
		/// <param name="expression">Expression to parse.</param>
		/// <param name="moveToFirstToken">If true, this constructor will call NextToken() to move to the first token.</param>
		/// <param name="useSemicolonDelimeter">If true, the lexer will tokenize based on semicolons as well.</param>
		// Token: 0x060004C0 RID: 1216 RVA: 0x00010032 File Offset: 0x0000E232
		internal ExpressionLexer(string expression, bool moveToFirstToken, bool useSemicolonDelimeter)
			: this(expression, moveToFirstToken, useSemicolonDelimeter, false)
		{
		}

		/// <summary>Initializes a new <see cref="T:Microsoft.Data.OData.Query.ExpressionLexer" />.</summary>
		/// <param name="expression">Expression to parse.</param>
		/// <param name="moveToFirstToken">If true, this constructor will call NextToken() to move to the first token.</param>
		/// <param name="useSemicolonDelimeter">If true, the lexer will tokenize based on semicolons as well.</param>
		/// <param name="parsingFunctionParameters">Whether the lexer is being used to parse function parameters. If true, will allow/recognize parameter aliases and typed nulls.</param>
		// Token: 0x060004C1 RID: 1217 RVA: 0x00010040 File Offset: 0x0000E240
		internal ExpressionLexer(string expression, bool moveToFirstToken, bool useSemicolonDelimeter, bool parsingFunctionParameters)
		{
			this.ignoreWhitespace = true;
			this.text = expression;
			this.textLen = this.text.Length;
			this.useSemicolonDelimeter = useSemicolonDelimeter;
			this.parsingFunctionParameters = parsingFunctionParameters;
			this.SetTextPos(0);
			if (moveToFirstToken)
			{
				this.NextToken();
			}
		}

		/// <summary>Token being processed.</summary>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00010092 File Offset: 0x0000E292
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0001009A File Offset: 0x0000E29A
		internal ExpressionToken CurrentToken
		{
			get
			{
				return this.token;
			}
			set
			{
				this.token = value;
			}
		}

		/// <summary>Text being parsed.</summary>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x000100A3 File Offset: 0x0000E2A3
		internal string ExpressionText
		{
			get
			{
				return this.text;
			}
		}

		/// <summary>Position on text being parsed.</summary>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x000100AB File Offset: 0x0000E2AB
		internal int Position
		{
			get
			{
				return this.token.Position;
			}
		}

		/// <summary>
		/// Gets if the current char is whitespace.
		/// </summary>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x000100B8 File Offset: 0x0000E2B8
		private bool IsValidWhiteSpace
		{
			get
			{
				char? c = this.ch;
				int? num = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
				return num != null && char.IsWhiteSpace(this.ch.Value);
			}
		}

		/// <summary>
		/// Gets if the current char is digit.
		/// </summary>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00010108 File Offset: 0x0000E308
		private bool IsValidDigit
		{
			get
			{
				char? c = this.ch;
				int? num = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
				return num != null && char.IsDigit(this.ch.Value);
			}
		}

		/// <summary>
		/// Is the current char a valid starting char for an identifier.
		/// Valid starting chars for identifier include all that are supported by EDM ([\p{Ll}\p{Lu}\p{Lt}\p{Lo}\p{Lm}\p{Nl}]) and '_'.
		/// </summary>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00010158 File Offset: 0x0000E358
		private bool IsValidStartingCharForIdentifier
		{
			get
			{
				char? c = this.ch;
				int? num = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
				return num != null && (char.IsLetter(this.ch.Value) || this.ch == '_' || this.ch == '$' || PlatformHelper.GetUnicodeCategory(this.ch.Value) == UnicodeCategory.LetterNumber);
			}
		}

		/// <summary>
		/// Is the current char a valid non-starting char for an identifier.
		/// Valid non-starting chars for identifier include all that are supported 
		/// by EDM  [\p{Ll}\p{Lu}\p{Lt}\p{Lo}\p{Lm}\p{Nl}\p{Mn}\p{Mc}\p{Nd}\p{Pc}\p{Cf}]. 
		/// This list includes '_', which is ConnectorPunctuation (Pc)
		/// </summary>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00010200 File Offset: 0x0000E400
		private bool IsValidNonStartingCharForIdentifier
		{
			get
			{
				char? c = this.ch;
				int? num = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
				return num != null && (char.IsLetterOrDigit(this.ch.Value) || ExpressionLexer.AdditionalUnicodeCategoriesForIdentifier.Contains(PlatformHelper.GetUnicodeCategory(this.ch.Value)));
			}
		}

		/// <summary>
		/// Determines if the next token can be processed without error without advancing the token.
		/// </summary>
		/// <param name="resultToken">The next ExpressionToken. This value is undefined if error is defined.</param>
		/// <param name="error">Exception generated from trying to process the next token.</param>
		/// <returns>True if the next token can be processed, false otherwise.</returns>
		// Token: 0x060004CA RID: 1226 RVA: 0x00010270 File Offset: 0x0000E470
		internal bool TryPeekNextToken(out ExpressionToken resultToken, out Exception error)
		{
			int num = this.textPos;
			char? c = this.ch;
			int? num2 = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
			char? c2 = ((num2 == null) ? null : new char?(this.ch.Value));
			ExpressionToken expressionToken = this.token;
			resultToken = this.NextTokenImplementation(out error);
			this.textPos = num;
			this.ch = c2;
			this.token = expressionToken;
			return error == null;
		}

		/// <summary>Reads the next token, skipping whitespace as necessary, advancing the Lexer.</summary>
		/// <returns>The next token.</returns>
		/// <remarks>Throws on error.</remarks>
		// Token: 0x060004CB RID: 1227 RVA: 0x00010304 File Offset: 0x0000E504
		internal ExpressionToken NextToken()
		{
			Exception ex = null;
			ExpressionToken expressionToken = this.NextTokenImplementation(out ex);
			if (ex != null)
			{
				throw ex;
			}
			return expressionToken;
		}

		/// <summary>
		/// Starting from an identifier, reads a sequence of dots and 
		/// identifiers, and returns the text for it, with whitespace 
		/// stripped.
		/// </summary>
		/// <param name="acceptStar">do we allow a star in this identifier</param>
		/// <returns>The dotted identifier starting at the current identifier.</returns>
		// Token: 0x060004CC RID: 1228 RVA: 0x00010324 File Offset: 0x0000E524
		internal string ReadDottedIdentifier(bool acceptStar)
		{
			this.ValidateToken(ExpressionTokenKind.Identifier);
			StringBuilder stringBuilder = null;
			string text = this.CurrentToken.Text;
			this.NextToken();
			while (this.CurrentToken.Kind == ExpressionTokenKind.Dot)
			{
				this.NextToken();
				if (this.CurrentToken.Kind != ExpressionTokenKind.Identifier)
				{
					if (this.CurrentToken.Kind != ExpressionTokenKind.Star)
					{
						throw ExpressionLexer.ParseError(Strings.ExpressionLexer_SyntaxError(this.textPos, this.text));
					}
					if (!acceptStar || (this.PeekNextToken().Kind != ExpressionTokenKind.End && this.PeekNextToken().Kind != ExpressionTokenKind.Comma))
					{
						throw ExpressionLexer.ParseError(Strings.ExpressionLexer_SyntaxError(this.textPos, this.text));
					}
				}
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(text, text.Length + 1 + this.CurrentToken.Text.Length);
				}
				stringBuilder.Append('.');
				stringBuilder.Append(this.CurrentToken.Text);
				this.NextToken();
			}
			if (stringBuilder != null)
			{
				text = stringBuilder.ToString();
			}
			return text;
		}

		/// <summary>Returns the next token without advancing the lexer.</summary>
		/// <returns>The next token.</returns>
		// Token: 0x060004CD RID: 1229 RVA: 0x00010430 File Offset: 0x0000E630
		internal ExpressionToken PeekNextToken()
		{
			ExpressionToken expressionToken;
			Exception ex;
			this.TryPeekNextToken(out expressionToken, out ex);
			if (ex != null)
			{
				throw ex;
			}
			return expressionToken;
		}

		/// <summary>
		/// Check whether the current identifier is a function. If so, expand the token text to the function signature
		/// </summary>
		/// <returns>True if the current identifier is a function call</returns>
		// Token: 0x060004CE RID: 1230 RVA: 0x00010450 File Offset: 0x0000E650
		internal bool ExpandIdentifierAsFunction()
		{
			ExpressionTokenKind kind = this.token.Kind;
			if (kind != ExpressionTokenKind.Identifier)
			{
				return false;
			}
			int num = this.textPos;
			char? c = this.ch;
			int? num2 = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
			char? c2 = ((num2 == null) ? null : new char?(this.ch.Value));
			ExpressionToken expressionToken = this.token;
			bool flag = this.ignoreWhitespace;
			this.ignoreWhitespace = false;
			int position = this.token.Position;
			while (this.MoveNextWhenMatch(ExpressionTokenKind.Dot) && this.MoveNextWhenMatch(ExpressionTokenKind.Identifier))
			{
			}
			bool flag2 = this.CurrentToken.Kind == ExpressionTokenKind.Identifier && this.PeekNextToken().Kind == ExpressionTokenKind.OpenParen;
			if (flag2)
			{
				this.token.Text = this.text.Substring(position, this.textPos - position);
				this.token.Position = position;
			}
			else
			{
				this.textPos = num;
				this.ch = c2;
				this.token = expressionToken;
			}
			this.ignoreWhitespace = flag;
			return flag2;
		}

		/// <summary>Validates the current token is of the specified kind.</summary>
		/// <param name="t">Expected token kind.</param>
		// Token: 0x060004CF RID: 1231 RVA: 0x00010572 File Offset: 0x0000E772
		internal void ValidateToken(ExpressionTokenKind t)
		{
			if (this.token.Kind != t)
			{
				throw ExpressionLexer.ParseError(Strings.ExpressionLexer_SyntaxError(this.textPos, this.text));
			}
		}

		/// <summary>Creates an exception for a parse error.</summary>
		/// <param name="message">Message text.</param>
		/// <returns>A new Exception.</returns>
		// Token: 0x060004D0 RID: 1232 RVA: 0x0001059E File Offset: 0x0000E79E
		private static Exception ParseError(string message)
		{
			return new ODataException(message);
		}

		/// <summary>Reads the next token, skipping whitespace as necessary.</summary> 
		/// <param name="error">Error that occurred while trying to process the next token.</param>
		/// <returns>The next token, which may be 'bad' if an error occurs.</returns>
		// Token: 0x060004D1 RID: 1233 RVA: 0x000105A8 File Offset: 0x0000E7A8
		private ExpressionToken NextTokenImplementation(out Exception error)
		{
			error = null;
			if (this.ignoreWhitespace)
			{
				this.ParseWhitespace();
			}
			int num = this.textPos;
			char? c = this.ch;
			char valueOrDefault = c.GetValueOrDefault();
			ExpressionTokenKind expressionTokenKind;
			if (c != null)
			{
				if (valueOrDefault <= ':')
				{
					switch (valueOrDefault)
					{
					case '\'':
					{
						char value = this.ch.Value;
						do
						{
							this.AdvanceToNextOccuranceOf(value);
							if (this.textPos == this.textLen)
							{
								error = ExpressionLexer.ParseError(Strings.ExpressionLexer_UnterminatedStringLiteral(this.textPos, this.text));
							}
							this.NextChar();
						}
						while (this.ch != null && this.ch == value);
						expressionTokenKind = ExpressionTokenKind.StringLiteral;
						goto IL_03D8;
					}
					case '(':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.OpenParen;
						goto IL_03D8;
					case ')':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.CloseParen;
						goto IL_03D8;
					case '*':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.Star;
						goto IL_03D8;
					case '+':
						break;
					case ',':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.Comma;
						goto IL_03D8;
					case '-':
					{
						bool flag = this.textPos + 1 < this.textLen;
						if (flag && char.IsDigit(this.text[this.textPos + 1]))
						{
							this.NextChar();
							expressionTokenKind = this.ParseFromDigit();
							if (ExpressionLexerUtils.IsNumeric(expressionTokenKind))
							{
								goto IL_03D8;
							}
							this.SetTextPos(num);
						}
						else if (flag && this.text[num + 1] == "INF"[0])
						{
							this.NextChar();
							this.ParseIdentifier();
							string text = this.text.Substring(num + 1, this.textPos - num - 1);
							if (ExpressionLexerUtils.IsInfinityLiteralDouble(text))
							{
								expressionTokenKind = ExpressionTokenKind.DoubleLiteral;
								goto IL_03D8;
							}
							if (ExpressionLexerUtils.IsInfinityLiteralSingle(text))
							{
								expressionTokenKind = ExpressionTokenKind.SingleLiteral;
								goto IL_03D8;
							}
							this.SetTextPos(num);
						}
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.Minus;
						goto IL_03D8;
					}
					case '.':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.Dot;
						goto IL_03D8;
					case '/':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.Slash;
						goto IL_03D8;
					default:
						if (valueOrDefault == ':')
						{
							this.NextChar();
							expressionTokenKind = ExpressionTokenKind.Colon;
							goto IL_03D8;
						}
						break;
					}
				}
				else
				{
					switch (valueOrDefault)
					{
					case '=':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.Equal;
						goto IL_03D8;
					case '>':
						break;
					case '?':
						this.NextChar();
						expressionTokenKind = ExpressionTokenKind.Question;
						goto IL_03D8;
					default:
						if (valueOrDefault == '[')
						{
							this.ParseBracketedExpression('[', ']');
							expressionTokenKind = ExpressionTokenKind.BracketedExpression;
							goto IL_03D8;
						}
						if (valueOrDefault == '{')
						{
							this.ParseBracketedExpression('{', '}');
							expressionTokenKind = ExpressionTokenKind.BracketedExpression;
							goto IL_03D8;
						}
						break;
					}
				}
			}
			if (this.IsValidWhiteSpace)
			{
				this.ParseWhitespace();
				expressionTokenKind = ExpressionTokenKind.Unknown;
			}
			else if (this.IsValidStartingCharForIdentifier)
			{
				this.ParseIdentifier();
				expressionTokenKind = ExpressionTokenKind.Identifier;
			}
			else if (this.IsValidDigit)
			{
				expressionTokenKind = this.ParseFromDigit();
			}
			else if (this.textPos == this.textLen)
			{
				expressionTokenKind = ExpressionTokenKind.End;
			}
			else if (this.useSemicolonDelimeter && this.ch == ';')
			{
				this.NextChar();
				expressionTokenKind = ExpressionTokenKind.SemiColon;
			}
			else if (this.parsingFunctionParameters && this.ch == '@')
			{
				this.NextChar();
				if (this.textPos == this.textLen)
				{
					error = ExpressionLexer.ParseError(Strings.ExpressionLexer_SyntaxError(this.textPos, this.text));
					expressionTokenKind = ExpressionTokenKind.Unknown;
				}
				else if (!this.IsValidStartingCharForIdentifier)
				{
					error = ExpressionLexer.ParseError(Strings.ExpressionLexer_InvalidCharacter(this.ch, this.textPos, this.text));
					expressionTokenKind = ExpressionTokenKind.Unknown;
				}
				else
				{
					this.ParseIdentifier();
					expressionTokenKind = ExpressionTokenKind.ParameterAlias;
				}
			}
			else
			{
				error = ExpressionLexer.ParseError(Strings.ExpressionLexer_InvalidCharacter(this.ch, this.textPos, this.text));
				expressionTokenKind = ExpressionTokenKind.Unknown;
			}
			IL_03D8:
			this.token.Kind = expressionTokenKind;
			this.token.Text = this.text.Substring(num, this.textPos - num);
			this.token.Position = num;
			this.HandleTypePrefixedLiterals();
			if (this.token.Kind == ExpressionTokenKind.Identifier)
			{
				if (ExpressionLexerUtils.IsInfinityOrNaNDouble(this.token.Text))
				{
					this.token.Kind = ExpressionTokenKind.DoubleLiteral;
				}
				else if (ExpressionLexerUtils.IsInfinityOrNanSingle(this.token.Text))
				{
					this.token.Kind = ExpressionTokenKind.SingleLiteral;
				}
				else if (this.token.Text == "true" || this.token.Text == "false")
				{
					this.token.Kind = ExpressionTokenKind.BooleanLiteral;
				}
				else if (this.token.Text == "null")
				{
					this.token.Kind = ExpressionTokenKind.NullLiteral;
				}
			}
			return this.token;
		}

		/// <summary>
		/// Expand the token selection if the next token matches the input token
		/// </summary>
		/// <param name="id">the list of token id to match</param>
		/// <returns>true if matched</returns>
		// Token: 0x060004D2 RID: 1234 RVA: 0x00010A88 File Offset: 0x0000EC88
		private bool MoveNextWhenMatch(ExpressionTokenKind id)
		{
			if (id == this.PeekNextToken().Kind)
			{
				this.NextToken();
				return true;
			}
			return false;
		}

		/// <summary>Handles lexemes that are formed by an identifier followed by a quoted string.</summary>
		/// <remarks>This method modified the token field as necessary.</remarks>
		// Token: 0x060004D3 RID: 1235 RVA: 0x00010AB0 File Offset: 0x0000ECB0
		private void HandleTypePrefixedLiterals()
		{
			ExpressionTokenKind expressionTokenKind = this.token.Kind;
			if (expressionTokenKind != ExpressionTokenKind.Identifier)
			{
				return;
			}
			if (!(this.ch == '\''))
			{
				return;
			}
			string text = this.token.Text;
			if (string.Equals(text, "datetime", StringComparison.OrdinalIgnoreCase))
			{
				expressionTokenKind = ExpressionTokenKind.DateTimeLiteral;
			}
			else if (string.Equals(text, "datetimeoffset", StringComparison.OrdinalIgnoreCase))
			{
				expressionTokenKind = ExpressionTokenKind.DateTimeOffsetLiteral;
			}
			else if (string.Equals(text, "time", StringComparison.OrdinalIgnoreCase))
			{
				expressionTokenKind = ExpressionTokenKind.TimeLiteral;
			}
			else if (string.Equals(text, "guid", StringComparison.OrdinalIgnoreCase))
			{
				expressionTokenKind = ExpressionTokenKind.GuidLiteral;
			}
			else if (string.Equals(text, "binary", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "X", StringComparison.OrdinalIgnoreCase))
			{
				expressionTokenKind = ExpressionTokenKind.BinaryLiteral;
			}
			else if (string.Equals(text, "geography", StringComparison.OrdinalIgnoreCase))
			{
				expressionTokenKind = ExpressionTokenKind.GeographyLiteral;
			}
			else if (string.Equals(text, "geometry", StringComparison.OrdinalIgnoreCase))
			{
				expressionTokenKind = ExpressionTokenKind.GeometryLiteral;
			}
			else
			{
				if (!this.parsingFunctionParameters || !string.Equals(text, "null", StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
				expressionTokenKind = ExpressionTokenKind.NullLiteral;
			}
			int position = this.token.Position;
			do
			{
				this.NextChar();
			}
			while (this.ch != null && this.ch != '\'');
			char? c = this.ch;
			int? num = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
			if (num == null)
			{
				throw ExpressionLexer.ParseError(Strings.ExpressionLexer_UnterminatedLiteral(this.textPos, this.text));
			}
			this.NextChar();
			this.token.Kind = expressionTokenKind;
			this.token.Text = this.text.Substring(position, this.textPos - position);
		}

		/// <summary>Advanced to the next character.</summary>
		// Token: 0x060004D4 RID: 1236 RVA: 0x00010C74 File Offset: 0x0000EE74
		private void NextChar()
		{
			if (this.textPos < this.textLen)
			{
				this.textPos++;
				if (this.textPos < this.textLen)
				{
					this.ch = new char?(this.text[this.textPos]);
					return;
				}
			}
			this.ch = null;
		}

		/// <summary>Parses a token that starts with a digit.</summary>
		/// <returns>The kind of token recognized.</returns>
		// Token: 0x060004D5 RID: 1237 RVA: 0x00010CD4 File Offset: 0x0000EED4
		private ExpressionTokenKind ParseFromDigit()
		{
			char value = this.ch.Value;
			this.NextChar();
			ExpressionTokenKind expressionTokenKind;
			if ((value == '0' && this.ch == 'x') || this.ch == 'X')
			{
				expressionTokenKind = ExpressionTokenKind.BinaryLiteral;
				do
				{
					this.NextChar();
					if (this.ch == null)
					{
						break;
					}
				}
				while (UriPrimitiveTypeParser.IsCharHexDigit(this.ch.Value));
			}
			else
			{
				expressionTokenKind = ExpressionTokenKind.IntegerLiteral;
				while (this.IsValidDigit)
				{
					this.NextChar();
				}
				if (this.ch == '.')
				{
					expressionTokenKind = ExpressionTokenKind.DoubleLiteral;
					this.NextChar();
					this.ValidateDigit();
					do
					{
						this.NextChar();
					}
					while (this.IsValidDigit);
				}
				if (this.ch == 'E' || this.ch == 'e')
				{
					expressionTokenKind = ExpressionTokenKind.DoubleLiteral;
					this.NextChar();
					if (this.ch == '+' || this.ch == '-')
					{
						this.NextChar();
					}
					this.ValidateDigit();
					do
					{
						this.NextChar();
					}
					while (this.IsValidDigit);
				}
				if (this.ch == 'M' || this.ch == 'm')
				{
					expressionTokenKind = ExpressionTokenKind.DecimalLiteral;
					this.NextChar();
				}
				else if (this.ch == 'd' || this.ch == 'D')
				{
					expressionTokenKind = ExpressionTokenKind.DoubleLiteral;
					this.NextChar();
				}
				else if (this.ch == 'L' || this.ch == 'l')
				{
					expressionTokenKind = ExpressionTokenKind.Int64Literal;
					this.NextChar();
				}
				else if (this.ch == 'f' || this.ch == 'F')
				{
					expressionTokenKind = ExpressionTokenKind.SingleLiteral;
					this.NextChar();
				}
			}
			return expressionTokenKind;
		}

		/// <summary>
		/// Parses white spaces
		/// </summary>
		// Token: 0x060004D6 RID: 1238 RVA: 0x00010F79 File Offset: 0x0000F179
		private void ParseWhitespace()
		{
			while (this.IsValidWhiteSpace)
			{
				this.NextChar();
			}
		}

		/// <summary>
		/// Parses a complex value
		/// </summary>
		/// <param name="startingCharacter">the starting delimiter</param>
		/// <param name="endingCharacter">the ending delimiter.</param>
		// Token: 0x060004D7 RID: 1239 RVA: 0x00010F8C File Offset: 0x0000F18C
		private void ParseBracketedExpression(char startingCharacter, char endingCharacter)
		{
			int i = 1;
			this.NextChar();
			while (i > 0)
			{
				if (this.ch == '\'')
				{
					this.AdvanceToNextOccuranceOf('\'');
				}
				if (this.ch == startingCharacter)
				{
					i++;
				}
				else if (this.ch == endingCharacter)
				{
					i--;
				}
				char? c = this.ch;
				int? num = ((c != null) ? new int?((int)c.GetValueOrDefault()) : null);
				if (num == null)
				{
					throw new ODataException(Strings.ExpressionLexer_UnbalancedBracketExpression);
				}
				this.NextChar();
			}
		}

		/// <summary>
		/// Advance the pointer to the next occurance of the given value, swallowing all characters in between.
		/// </summary>
		/// <param name="endingValue">the ending delimiter.</param>
		// Token: 0x060004D8 RID: 1240 RVA: 0x00011064 File Offset: 0x0000F264
		private void AdvanceToNextOccuranceOf(char endingValue)
		{
			this.NextChar();
			while (this.ch != null && this.ch != endingValue)
			{
				this.NextChar();
			}
		}

		/// <summary>Parses an identifier by advancing the current character.</summary>
		// Token: 0x060004D9 RID: 1241 RVA: 0x000110AE File Offset: 0x0000F2AE
		private void ParseIdentifier()
		{
			do
			{
				this.NextChar();
			}
			while (this.IsValidNonStartingCharForIdentifier);
		}

		/// <summary>Sets the text position.</summary>
		/// <param name="pos">New text position.</param>
		// Token: 0x060004DA RID: 1242 RVA: 0x000110C0 File Offset: 0x0000F2C0
		private void SetTextPos(int pos)
		{
			this.textPos = pos;
			this.ch = ((this.textPos < this.textLen) ? new char?(this.text[this.textPos]) : null);
		}

		/// <summary>Validates the current character is a digit.</summary>
		// Token: 0x060004DB RID: 1243 RVA: 0x00011109 File Offset: 0x0000F309
		private void ValidateDigit()
		{
			if (!this.IsValidDigit)
			{
				throw ExpressionLexer.ParseError(Strings.ExpressionLexer_DigitExpected(this.textPos, this.text));
			}
		}

		/// <summary>
		/// For an identifier, EMD supports chars that match the regex  [\p{Ll}\p{Lu}\p{Lt}\p{Lo}\p{Lm}\p{Nl}\p{Mn}\p{Mc}\p{Nd}\p{Pc}\p{Cf}]
		/// IsLetterOrDigit covers Ll, Lu, Lt, Lo, Lm, Nd, this set covers the rest 
		/// </summary>
		// Token: 0x0400019E RID: 414
		private static readonly HashSet<UnicodeCategory> AdditionalUnicodeCategoriesForIdentifier = new HashSet<UnicodeCategory>(new ExpressionLexer.UnicodeCategoryEqualityComparer())
		{
			UnicodeCategory.LetterNumber,
			UnicodeCategory.NonSpacingMark,
			UnicodeCategory.SpacingCombiningMark,
			UnicodeCategory.ConnectorPunctuation,
			UnicodeCategory.Format
		};

		/// <summary>Text being parsed.</summary>
		// Token: 0x0400019F RID: 415
		private readonly string text;

		/// <summary>Length of text being parsed.</summary>
		// Token: 0x040001A0 RID: 416
		private readonly int textLen;

		/// <summary> flag to indicate whether to delimit on a semicolon. </summary>
		// Token: 0x040001A1 RID: 417
		private readonly bool useSemicolonDelimeter;

		/// <summary>Whether the lexer is being used to parse function parameters. If true, will allow/recognize parameter aliases and typed nulls.</summary>
		// Token: 0x040001A2 RID: 418
		private readonly bool parsingFunctionParameters;

		/// <summary>Position on text being parsed.</summary>
		// Token: 0x040001A3 RID: 419
		private int textPos;

		/// <summary>Character being processed.</summary>
		// Token: 0x040001A4 RID: 420
		private char? ch;

		/// <summary>Token being processed.</summary>
		// Token: 0x040001A5 RID: 421
		private ExpressionToken token;

		/// <summary>Lexer ignores whitespace</summary>
		// Token: 0x040001A6 RID: 422
		private bool ignoreWhitespace;

		/// <summary>This class implements IEqualityComparer for UnicodeCategory</summary>
		/// <remarks>
		/// Using this class rather than EqualityComparer&lt;T&gt;.Default 
		/// saves from JIT'ing it in each AppDomain.
		/// </remarks>
		// Token: 0x020000C6 RID: 198
		private sealed class UnicodeCategoryEqualityComparer : IEqualityComparer<UnicodeCategory>
		{
			/// <summary>
			/// Checks whether two unicode categories are equal
			/// </summary>
			/// <param name="x">first unicode category</param>
			/// <param name="y">second unicode category</param>
			/// <returns>true if they are equal, false otherwise</returns>
			// Token: 0x060004DD RID: 1245 RVA: 0x00011179 File Offset: 0x0000F379
			public bool Equals(UnicodeCategory x, UnicodeCategory y)
			{
				return x == y;
			}

			/// <summary>
			/// Gets a hash code for the specified unicode category
			/// </summary>
			/// <param name="obj">the input value</param>
			/// <returns>The hash code for the given input unicode category, the underlying int</returns>
			// Token: 0x060004DE RID: 1246 RVA: 0x0001117F File Offset: 0x0000F37F
			public int GetHashCode(UnicodeCategory obj)
			{
				return (int)obj;
			}
		}
	}
}
