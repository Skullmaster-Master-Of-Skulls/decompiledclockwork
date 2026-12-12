using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Reader for the JSON format. http://www.json.org
	/// </summary>
	// Token: 0x0200016E RID: 366
	[DebuggerDisplay("{NodeType}: {Value}")]
	internal class JsonReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="reader">The text reader to read input characters from.</param>
		/// <param name="jsonFormat">The specific JSON-based format expected by the reader.</param>
		// Token: 0x06000A4A RID: 2634 RVA: 0x000215F4 File Offset: 0x0001F7F4
		public JsonReader(TextReader reader, ODataFormat jsonFormat)
		{
			this.nodeType = JsonNodeType.None;
			this.nodeValue = null;
			this.reader = reader;
			this.characterBuffer = new char[2040];
			this.storedCharacterCount = 0;
			this.tokenStartIndex = 0;
			this.endOfInputReached = false;
			this.allowAnnotations = jsonFormat == ODataFormat.Json;
			this.supportAspNetDateTimeFormat = jsonFormat == ODataFormat.VerboseJson;
			this.scopes = new Stack<JsonReader.Scope>();
			this.scopes.Push(new JsonReader.Scope(JsonReader.ScopeType.Root));
		}

		/// <summary>
		/// The value of the last reported node.
		/// </summary>
		/// <remarks>This is non-null only if the last node was a PrimitiveValue or Property.
		/// If the last node is a PrimitiveValue this property returns the value:
		/// - null if the null token was found.
		/// - boolean if the true or false token was found.
		/// - string if a string token was found.
		/// - DateTime if a string token formatted as DateTime was found.
		/// - Int32 if a number which fits into the Int32 was found.
		/// - Double if a number which doesn't fit into Int32 was found.
		/// If the last node is a Property this property returns a string which is the name of the property.
		/// </remarks>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00021679 File Offset: 0x0001F879
		public virtual object Value
		{
			get
			{
				return this.nodeValue;
			}
		}

		/// <summary>
		/// The type of the last node read.
		/// </summary>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00021681 File Offset: 0x0001F881
		public virtual JsonNodeType NodeType
		{
			get
			{
				return this.nodeType;
			}
		}

		/// <summary>
		/// Gets json raw string/char.
		/// </summary>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00021689 File Offset: 0x0001F889
		public virtual string RawValue
		{
			get
			{
				return this.nodeRawValue;
			}
		}

		/// <summary>
		/// Reads the next node from the input.
		/// </summary>
		/// <returns>true if a new node was found, or false if end of input was reached.</returns>
		// Token: 0x06000A4E RID: 2638 RVA: 0x00021694 File Offset: 0x0001F894
		public virtual bool Read()
		{
			this.nodeValue = null;
			this.nodeRawValue = null;
			if (!this.SkipWhitespaces())
			{
				return this.EndOfInput();
			}
			JsonReader.Scope scope = this.scopes.Peek();
			bool flag = false;
			if (this.characterBuffer[this.tokenStartIndex] == ',')
			{
				flag = true;
				this.TryAppendJsonRawValue(this.characterBuffer[this.tokenStartIndex]);
				this.tokenStartIndex++;
				if (!this.SkipWhitespaces())
				{
					return this.EndOfInput();
				}
			}
			string text = null;
			switch (scope.Type)
			{
			case JsonReader.ScopeType.Root:
				if (flag)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(JsonReader.ScopeType.Root));
				}
				if (scope.ValueCount > 0)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_MultipleTopLevelValues);
				}
				this.nodeType = this.ParseValue(out text);
				this.TryAppendJsonRawValue(text);
				break;
			case JsonReader.ScopeType.Array:
				if (flag && scope.ValueCount == 0)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(JsonReader.ScopeType.Array));
				}
				if (this.characterBuffer[this.tokenStartIndex] == ']')
				{
					this.TryAppendJsonRawValue(this.characterBuffer[this.tokenStartIndex]);
					this.tokenStartIndex++;
					if (flag)
					{
						throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(JsonReader.ScopeType.Array));
					}
					this.PopScope();
					this.nodeType = JsonNodeType.EndArray;
				}
				else
				{
					if (!flag && scope.ValueCount > 0)
					{
						throw JsonReaderExtensions.CreateException(Strings.JsonReader_MissingComma(JsonReader.ScopeType.Array));
					}
					this.nodeType = this.ParseValue(out text);
					this.TryAppendJsonRawValue(text);
				}
				break;
			case JsonReader.ScopeType.Object:
				if (flag && scope.ValueCount == 0)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(JsonReader.ScopeType.Object));
				}
				if (this.characterBuffer[this.tokenStartIndex] == '}')
				{
					this.TryAppendJsonRawValue(this.characterBuffer[this.tokenStartIndex]);
					this.tokenStartIndex++;
					if (flag)
					{
						throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(JsonReader.ScopeType.Object));
					}
					this.PopScope();
					this.nodeType = JsonNodeType.EndObject;
				}
				else
				{
					if (!flag && scope.ValueCount > 0)
					{
						throw JsonReaderExtensions.CreateException(Strings.JsonReader_MissingComma(JsonReader.ScopeType.Object));
					}
					this.nodeType = this.ParseProperty(out text);
					this.TryAppendJsonRawValue(text);
				}
				break;
			case JsonReader.ScopeType.Property:
				if (flag)
				{
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedComma(JsonReader.ScopeType.Property));
				}
				this.nodeType = this.ParseValue(out text);
				this.TryAppendJsonRawValue(text);
				break;
			default:
				throw JsonReaderExtensions.CreateException(Strings.General_InternalError(InternalErrorCodes.JsonReader_Read));
			}
			return true;
		}

		/// <summary>
		/// Appends current JSON raw string.
		/// </summary>
		/// <param name="rawValue">The string.</param>
		// Token: 0x06000A4F RID: 2639 RVA: 0x00021903 File Offset: 0x0001FB03
		private void TryAppendJsonRawValue(string rawValue)
		{
			this.nodeRawValue += rawValue;
		}

		/// <summary>
		/// Appends current JSON raw string.
		/// </summary>
		/// <param name="rawValue">The char.</param>
		// Token: 0x06000A50 RID: 2640 RVA: 0x00021917 File Offset: 0x0001FB17
		private void TryAppendJsonRawValue(char rawValue)
		{
			this.nodeRawValue += rawValue;
		}

		/// <summary>
		/// Determines if a given character is a whitespace character.
		/// </summary>
		/// <param name="character">The character to test.</param>
		/// <returns>true if the <paramref name="character" /> is a whitespace; false otherwise.</returns>
		/// <remarks>Note that the behavior of this method is different from Char.IsWhitespace, since that method
		/// returns true for all characters defined as whitespace by the Unicode spec (which is a lot of characters),
		/// this one on the other hand recognizes just the whitespaces as defined by the JSON spec.</remarks>
		// Token: 0x06000A51 RID: 2641 RVA: 0x00021930 File Offset: 0x0001FB30
		private static bool IsWhitespaceCharacter(char character)
		{
			return character <= ' ' && (character == ' ' || character == '\t' || character == '\n' || character == '\r');
		}

		/// <summary>
		/// Parses a date time primitive value.
		/// </summary>
		/// <param name="stringValue">The string value to parse.</param>
		/// <returns>The parsed date time value, or null if the string value doesn't represent a date time value.</returns>
		// Token: 0x06000A52 RID: 2642 RVA: 0x00021950 File Offset: 0x0001FB50
		private static object TryParseDateTimePrimitiveValue(string stringValue)
		{
			if (!stringValue.StartsWith("/Date(", StringComparison.Ordinal) || !stringValue.EndsWith(")/", StringComparison.Ordinal))
			{
				return null;
			}
			string text = stringValue.Substring("/Date(".Length, stringValue.Length - ("/Date(".Length + ")/".Length));
			int num = text.IndexOfAny(new char[] { '+', '-' }, 1);
			if (num == -1)
			{
				long num2;
				if (long.TryParse(text, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num2))
				{
					return new DateTime(JsonValueUtils.JsonTicksToDateTimeTicks(num2), DateTimeKind.Utc);
				}
			}
			else
			{
				string text2 = text.Substring(num);
				text = text.Substring(0, num);
				long num3;
				int num4;
				if (long.TryParse(text, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num3) && int.TryParse(text2, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num4))
				{
					return new DateTimeOffset(JsonValueUtils.JsonTicksToDateTimeTicks(num3), new TimeSpan(0, num4, 0));
				}
			}
			return null;
		}

		/// <summary>
		/// Parses a "value", that is an array, object or primitive value.
		/// </summary>
		/// <param name="rawValue">The raw string, out parameter.</param>
		/// <returns>The node type to report to the user.</returns>
		// Token: 0x06000A53 RID: 2643 RVA: 0x00021A3C File Offset: 0x0001FC3C
		private JsonNodeType ParseValue(out string rawValue)
		{
			this.scopes.Peek().ValueCount++;
			char c = this.characterBuffer[this.tokenStartIndex];
			char c2 = c;
			if (c2 > '[')
			{
				if (c2 <= 'n')
				{
					if (c2 != 'f')
					{
						if (c2 != 'n')
						{
							goto IL_0131;
						}
						this.nodeValue = this.ParseNullPrimitiveValue(out rawValue);
						goto IL_015D;
					}
				}
				else if (c2 != 't')
				{
					if (c2 == '{')
					{
						this.PushScope(JsonReader.ScopeType.Object);
						this.tokenStartIndex++;
						rawValue = c.ToString();
						return JsonNodeType.StartObject;
					}
					goto IL_0131;
				}
				this.nodeValue = this.ParseBooleanPrimitiveValue(out rawValue);
				goto IL_015D;
			}
			if (c2 != '"' && c2 != '\'')
			{
				if (c2 == '[')
				{
					this.PushScope(JsonReader.ScopeType.Array);
					this.tokenStartIndex++;
					rawValue = c.ToString();
					return JsonNodeType.StartArray;
				}
			}
			else
			{
				bool flag;
				string text;
				rawValue = (text = this.ParseStringPrimitiveValue(out flag));
				this.nodeValue = text;
				rawValue = string.Format(CultureInfo.InvariantCulture, "{0}{1}{0}", new object[] { c, rawValue });
				if (!flag || !this.supportAspNetDateTimeFormat)
				{
					goto IL_015D;
				}
				object obj = JsonReader.TryParseDateTimePrimitiveValue((string)this.nodeValue);
				if (obj != null)
				{
					this.nodeValue = obj;
					goto IL_015D;
				}
				goto IL_015D;
			}
			IL_0131:
			if (!char.IsDigit(c) && c != '-' && c != '.')
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedToken);
			}
			this.nodeValue = this.ParseNumberPrimitiveValue(out rawValue);
			IL_015D:
			this.TryPopPropertyScope();
			return JsonNodeType.PrimitiveValue;
		}

		/// <summary>
		/// Parses a property name and the colon after it.
		/// </summary>
		/// <param name="rawValue">The raw string, out parameter.</param>
		/// <returns>The node type to report to the user.</returns>
		// Token: 0x06000A54 RID: 2644 RVA: 0x00021BB0 File Offset: 0x0001FDB0
		private JsonNodeType ParseProperty(out string rawValue)
		{
			this.scopes.Peek().ValueCount++;
			this.PushScope(JsonReader.ScopeType.Property);
			this.nodeValue = this.ParseName(out rawValue);
			if (string.IsNullOrEmpty((string)this.nodeValue))
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_InvalidPropertyNameOrUnexpectedComma((string)this.nodeValue));
			}
			if (!this.SkipWhitespaces() || this.characterBuffer[this.tokenStartIndex] != ':')
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_MissingColon((string)this.nodeValue));
			}
			rawValue += ":";
			this.tokenStartIndex++;
			return JsonNodeType.Property;
		}

		/// <summary>
		/// Parses a primitive string value.
		/// </summary>
		/// <returns>The value of the string primitive value.</returns>
		/// <remarks>
		/// Assumes that the current token position points to the opening quote.
		/// Note that the string parsing can never end with EndOfInput, since we're already seen the quote.
		/// So it can either return a string succesfully or fail.</remarks>
		// Token: 0x06000A55 RID: 2645 RVA: 0x00021C60 File Offset: 0x0001FE60
		private string ParseStringPrimitiveValue()
		{
			bool flag;
			return this.ParseStringPrimitiveValue(out flag);
		}

		/// <summary>
		/// Parses a primitive string value.
		/// </summary>
		/// <param name="hasLeadingBackslash">Set to true if the first character in the string was a backslash. This is used when parsing DateTime values
		/// since they must start with an escaped slash character (\/).</param>
		/// <returns>The value of the string primitive value.</returns>
		/// <remarks>
		/// Assumes that the current token position points to the opening quote.
		/// Note that the string parsing can never end with EndOfInput, since we're already seen the quote.
		/// So it can either return a string succesfully or fail.</remarks>
		// Token: 0x06000A56 RID: 2646 RVA: 0x00021C78 File Offset: 0x0001FE78
		private string ParseStringPrimitiveValue(out bool hasLeadingBackslash)
		{
			hasLeadingBackslash = false;
			char c = this.characterBuffer[this.tokenStartIndex];
			this.tokenStartIndex++;
			StringBuilder stringBuilder = null;
			int num = 0;
			while (this.tokenStartIndex + num < this.storedCharacterCount || this.ReadInput())
			{
				char c2 = this.characterBuffer[this.tokenStartIndex + num];
				if (c2 == '\\')
				{
					if (num == 0 && stringBuilder == null)
					{
						hasLeadingBackslash = true;
					}
					if (stringBuilder == null)
					{
						if (this.stringValueBuilder == null)
						{
							this.stringValueBuilder = new StringBuilder();
						}
						else
						{
							this.stringValueBuilder.Length = 0;
						}
						stringBuilder = this.stringValueBuilder;
					}
					stringBuilder.Append(this.ConsumeTokenToString(num));
					num = 0;
					if (!this.EnsureAvailableCharacters(2))
					{
						throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\"));
					}
					c2 = this.characterBuffer[this.tokenStartIndex + 1];
					this.tokenStartIndex += 2;
					char c3 = c2;
					if (c3 <= '\\')
					{
						if (c3 <= '\'')
						{
							if (c3 != '"' && c3 != '\'')
							{
								goto IL_01E0;
							}
						}
						else if (c3 != '/' && c3 != '\\')
						{
							goto IL_01E0;
						}
						stringBuilder.Append(c2);
						continue;
					}
					if (c3 <= 'f')
					{
						if (c3 == 'b')
						{
							stringBuilder.Append('\b');
							continue;
						}
						if (c3 == 'f')
						{
							stringBuilder.Append('\f');
							continue;
						}
					}
					else
					{
						if (c3 == 'n')
						{
							stringBuilder.Append('\n');
							continue;
						}
						switch (c3)
						{
						case 'r':
							stringBuilder.Append('\r');
							continue;
						case 't':
							stringBuilder.Append('\t');
							continue;
						case 'u':
						{
							if (!this.EnsureAvailableCharacters(4))
							{
								throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\uXXXX"));
							}
							string text = this.ConsumeTokenToString(4);
							int num2;
							if (!int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num2))
							{
								throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\u" + text));
							}
							stringBuilder.Append((char)num2);
							continue;
						}
						}
					}
					IL_01E0:
					throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnrecognizedEscapeSequence("\\" + c2));
				}
				else
				{
					if (c2 == c)
					{
						string text2 = this.ConsumeTokenToString(num);
						this.tokenStartIndex++;
						if (stringBuilder != null)
						{
							stringBuilder.Append(text2);
							text2 = stringBuilder.ToString();
						}
						return text2;
					}
					num++;
				}
			}
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedEndOfString);
		}

		/// <summary>
		/// Parses the null primitive value.
		/// </summary>
		/// <param name="rawValue">The raw string, out parameter.</param>
		/// <returns>Always returns null if successful. Otherwise throws.</returns>
		/// <remarks>Assumes that the current token position points to the 'n' character.</remarks>
		// Token: 0x06000A57 RID: 2647 RVA: 0x00021EE0 File Offset: 0x000200E0
		private object ParseNullPrimitiveValue(out string rawValue)
		{
			string text = this.ParseName(out rawValue);
			if (!string.Equals(text, "null"))
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedToken(text));
			}
			return null;
		}

		/// <summary>
		/// Parses the true or false primitive values.
		/// </summary>
		/// <param name="rawValue">The raw string, out parameter.</param>
		/// <returns>true of false boolean value if successful. Otherwise throws.</returns>
		/// <remarks>Assumes that the current token position points to the 't' or 'f' character.</remarks>
		// Token: 0x06000A58 RID: 2648 RVA: 0x00021F10 File Offset: 0x00020110
		private object ParseBooleanPrimitiveValue(out string rawValue)
		{
			string text = this.ParseName(out rawValue);
			if (string.Equals(text, "false"))
			{
				return false;
			}
			if (string.Equals(text, "true"))
			{
				return true;
			}
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_UnexpectedToken(text));
		}

		/// <summary>
		/// Parses the number primitive values.
		/// </summary>
		/// <param name="rawValue">The raw string, out parameter.</param>
		/// <returns>Int32 or Double value if successful. Otherwise throws.</returns>
		/// <remarks>Assumes that the current token position points to the first character of the number, so either digit, dot or dash.</remarks>
		// Token: 0x06000A59 RID: 2649 RVA: 0x00021F58 File Offset: 0x00020158
		private object ParseNumberPrimitiveValue(out string rawValue)
		{
			int num = 1;
			while (this.tokenStartIndex + num < this.storedCharacterCount || this.ReadInput())
			{
				char c = this.characterBuffer[this.tokenStartIndex + num];
				if (!char.IsDigit(c) && c != '.' && c != 'E' && c != 'e' && c != '-' && c != '+')
				{
					break;
				}
				num++;
			}
			string text = this.ConsumeTokenToString(num);
			rawValue = text;
			int num2;
			if (int.TryParse(text, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num2))
			{
				return num2;
			}
			double num3;
			if (double.TryParse(text, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out num3))
			{
				return num3;
			}
			throw JsonReaderExtensions.CreateException(Strings.JsonReader_InvalidNumberFormat(text));
		}

		/// <summary>
		/// Parses a name token.
		/// </summary>
		/// <param name="rawValue">The raw string, out parameter.</param>
		/// <returns>The value of the name token.</returns>
		/// <remarks>Name tokens are (for backward compat reasons) either
		/// - string value quoted with double quotes.
		/// - string value quoted with single quotes.
		/// - sequence of letters, digits, underscores and dollar signs (without quoted and in any order).</remarks>
		// Token: 0x06000A5A RID: 2650 RVA: 0x00022000 File Offset: 0x00020200
		private string ParseName(out string rawValue)
		{
			char c = this.characterBuffer[this.tokenStartIndex];
			if (c == '"' || c == '\'')
			{
				string text = this.ParseStringPrimitiveValue();
				rawValue = string.Format(CultureInfo.InvariantCulture, "{0}{1}{0}", new object[] { c, text });
				return text;
			}
			int num = 0;
			do
			{
				char c2 = this.characterBuffer[this.tokenStartIndex + num];
				if (c2 != '_' && !char.IsLetterOrDigit(c2) && c2 != '$' && (!this.allowAnnotations || (c2 != '.' && c2 != '@')))
				{
					break;
				}
				num++;
			}
			while (this.tokenStartIndex + num < this.storedCharacterCount || this.ReadInput());
			rawValue = this.ConsumeTokenToString(num);
			return rawValue;
		}

		/// <summary>
		/// Called when end of input is reached.
		/// </summary>
		/// <returns>Always returns false, used for easy readability of the callers.</returns>
		// Token: 0x06000A5B RID: 2651 RVA: 0x000220B5 File Offset: 0x000202B5
		private bool EndOfInput()
		{
			if (this.scopes.Count > 1)
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReader_EndOfInputWithOpenScope);
			}
			this.nodeType = JsonNodeType.EndOfInput;
			return false;
		}

		/// <summary>
		/// Creates a new scope of type <paramref name="newScopeType" /> and pushes the stack.
		/// </summary>
		/// <param name="newScopeType">The scope type to push.</param>
		// Token: 0x06000A5C RID: 2652 RVA: 0x000220D8 File Offset: 0x000202D8
		private void PushScope(JsonReader.ScopeType newScopeType)
		{
			this.scopes.Push(new JsonReader.Scope(newScopeType));
		}

		/// <summary>
		/// Pops a scope from the stack.
		/// </summary>
		// Token: 0x06000A5D RID: 2653 RVA: 0x000220EB File Offset: 0x000202EB
		private void PopScope()
		{
			this.scopes.Pop();
			this.TryPopPropertyScope();
		}

		/// <summary>
		/// Pops a property scope if it's present on the stack.
		/// </summary>
		// Token: 0x06000A5E RID: 2654 RVA: 0x000220FF File Offset: 0x000202FF
		private void TryPopPropertyScope()
		{
			if (this.scopes.Peek().Type == JsonReader.ScopeType.Property)
			{
				this.scopes.Pop();
			}
		}

		/// <summary>
		/// Skips all whitespace characters in the input.
		/// </summary>
		/// <returns>true if a non-whitespace character was found in which case the tokenStartIndex is pointing at that character.
		/// false if there are no non-whitespace characters left in the input.</returns>
		// Token: 0x06000A5F RID: 2655 RVA: 0x00022120 File Offset: 0x00020320
		private bool SkipWhitespaces()
		{
			for (;;)
			{
				if (this.tokenStartIndex >= this.storedCharacterCount)
				{
					if (!this.ReadInput())
					{
						return false;
					}
				}
				else
				{
					if (!JsonReader.IsWhitespaceCharacter(this.characterBuffer[this.tokenStartIndex]))
					{
						break;
					}
					this.tokenStartIndex++;
				}
			}
			return true;
		}

		/// <summary>
		/// Ensures that a specified number of characters after the token start is available in the buffer.
		/// </summary>
		/// <param name="characterCountAfterTokenStart">The number of character after the token to make available.</param>
		/// <returns>true if at least the required number of characters is available; false if end of input was reached.</returns>
		// Token: 0x06000A60 RID: 2656 RVA: 0x0002215F File Offset: 0x0002035F
		private bool EnsureAvailableCharacters(int characterCountAfterTokenStart)
		{
			while (this.tokenStartIndex + characterCountAfterTokenStart > this.storedCharacterCount)
			{
				if (!this.ReadInput())
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Consumes the <paramref name="characterCount" /> characters starting at the start of the token
		/// and returns them as a string.
		/// </summary>
		/// <param name="characterCount">The number of characters after the token start to consume.</param>
		/// <returns>The string value of the consumed token.</returns>
		// Token: 0x06000A61 RID: 2657 RVA: 0x00022180 File Offset: 0x00020380
		private string ConsumeTokenToString(int characterCount)
		{
			string text = new string(this.characterBuffer, this.tokenStartIndex, characterCount);
			this.tokenStartIndex += characterCount;
			return text;
		}

		/// <summary>
		/// Reads more characters from the input.
		/// </summary>
		/// <returns>true if more characters are available; false if end of input was reached.</returns>
		/// <remarks>This may move characters in the characterBuffer, so after this is called
		/// all indeces to the characterBuffer are invalid except for tokenStartIndex.</remarks>
		// Token: 0x06000A62 RID: 2658 RVA: 0x000221B0 File Offset: 0x000203B0
		private bool ReadInput()
		{
			if (this.endOfInputReached)
			{
				return false;
			}
			if (this.storedCharacterCount == this.characterBuffer.Length)
			{
				if (this.tokenStartIndex == this.storedCharacterCount)
				{
					this.tokenStartIndex = 0;
					this.storedCharacterCount = 0;
				}
				else if (this.tokenStartIndex > this.characterBuffer.Length - 64)
				{
					Array.Copy(this.characterBuffer, this.tokenStartIndex, this.characterBuffer, 0, this.storedCharacterCount - this.tokenStartIndex);
					this.storedCharacterCount -= this.tokenStartIndex;
					this.tokenStartIndex = 0;
				}
				else
				{
					int num = this.characterBuffer.Length * 2;
					char[] array = new char[num];
					Array.Copy(this.characterBuffer, 0, array, 0, this.characterBuffer.Length);
					this.characterBuffer = array;
				}
			}
			int num2 = this.reader.Read(this.characterBuffer, this.storedCharacterCount, this.characterBuffer.Length - this.storedCharacterCount);
			if (num2 == 0)
			{
				this.endOfInputReached = true;
				return false;
			}
			this.storedCharacterCount += num2;
			return true;
		}

		/// <summary>
		/// The initial size of the buffer of characters.
		/// </summary>
		/// <remarks>
		/// 4K (page size) divided by the size of a single character 2 and a little less
		/// so that array structures also fit into that page.
		/// The goal is for the entire buffer to fit into one page so that we don't cause
		/// too many L1 cache misses.
		/// </remarks>
		// Token: 0x040003C7 RID: 967
		private const int InitialCharacterBufferSize = 2040;

		/// <summary>
		/// Maximum number of characters to move in the buffer. If the current token size is bigger than this, we will allocate a larger buffer.
		/// </summary>
		/// <remarks>This threshold is copied from the XmlReader implementation.</remarks>
		// Token: 0x040003C8 RID: 968
		private const int MaxCharacterCountToMove = 64;

		/// <summary>
		/// The text which every date time value starts with.
		/// </summary>
		// Token: 0x040003C9 RID: 969
		private const string DateTimeFormatPrefix = "/Date(";

		/// <summary>
		/// The text which every date time value ends with.
		/// </summary>
		// Token: 0x040003CA RID: 970
		private const string DateTimeFormatSuffix = ")/";

		/// <summary>
		/// The text reader to read input characters from.
		/// </summary>
		// Token: 0x040003CB RID: 971
		private readonly TextReader reader;

		/// <summary>
		/// Stack of scopes.
		/// </summary>
		/// <remarks>
		/// At the begining the Root scope is pushed to the stack and stays there for the entire parsing 
		///   (so that we don't have to check for empty stack and also to track the number of root-level values)
		/// Each time a new object or array is started the Object or Array scope is pushed to the stack.
		/// If a property inside an Object is found, the Property scope is pushed to the stack.
		/// The Property is popped once we find the value for the property.
		/// The Object and Array scopes are popped when their end is found.
		/// </remarks>
		// Token: 0x040003CC RID: 972
		private readonly Stack<JsonReader.Scope> scopes;

		/// <summary>true if annotations are allowed and thus the reader has to 
		/// accept more characters in property names than we do normally; otherwise false.</summary>
		// Token: 0x040003CD RID: 973
		private readonly bool allowAnnotations;

		/// <summary>true if the reader should recognize ASP.NET JSON DateTime and DateTimeOffset format "\/Date(...)\/".
		/// false if the reader should not recognize such strings and read them as arbitrary string.</summary>
		// Token: 0x040003CE RID: 974
		private readonly bool supportAspNetDateTimeFormat;

		/// <summary>
		/// End of input from the reader was already reached.
		/// </summary>
		/// <remarks>This is used to avoid calling Read on the text reader multiple times
		/// even though it already reported the end of input.</remarks>
		// Token: 0x040003CF RID: 975
		private bool endOfInputReached;

		/// <summary>
		/// Buffer of characters from the input.
		/// </summary>
		// Token: 0x040003D0 RID: 976
		private char[] characterBuffer;

		/// <summary>
		/// Number of characters available in the input buffer.
		/// </summary>
		/// <remarks>This can have value of 0 to characterBuffer.Length.</remarks>
		// Token: 0x040003D1 RID: 977
		private int storedCharacterCount;

		/// <summary>
		/// Index into the characterBuffer which points to the first character
		/// of the token being currently processed (while in the Read method)
		/// or of the next token to be processed (while in the caller code).
		/// </summary>
		/// <remarks>This can have value from 0 to storedCharacterCount.</remarks>
		// Token: 0x040003D2 RID: 978
		private int tokenStartIndex;

		/// <summary>
		/// The last reported node type.
		/// </summary>
		// Token: 0x040003D3 RID: 979
		private JsonNodeType nodeType;

		/// <summary>
		/// The value of the last reported node.
		/// </summary>
		// Token: 0x040003D4 RID: 980
		private object nodeValue;

		/// <summary>
		/// The json raw string or char of the last reported node.
		/// </summary>
		// Token: 0x040003D5 RID: 981
		private string nodeRawValue;

		/// <summary>
		/// Cached string builder to be used when constructing string values (needed to resolve escape sequences).
		/// </summary>
		/// <remarks>The string builder instance is cached to avoid excessive allocation when many string values with escape sequences
		/// are found in the payload.</remarks>
		// Token: 0x040003D6 RID: 982
		private StringBuilder stringValueBuilder;

		/// <summary>
		/// Various scope types for Json writer.
		/// </summary>
		// Token: 0x0200016F RID: 367
		private enum ScopeType
		{
			/// <summary>
			/// Root scope - the top-level of the JSON content.
			/// </summary>
			/// <remarks>This scope is only once on the stack and that is at the bottom, always.
			/// It's used to track the fact that only one top-level value is allowed.</remarks>
			// Token: 0x040003D8 RID: 984
			Root,
			/// <summary>
			/// Array scope - inside an array.
			/// </summary>
			/// <remarks>This scope is pushed when [ is found and is active before the first and between the elements in the array.
			/// Between the elements it's active when the parser is in front of the comma, the parser is never after comma as then
			/// it always immediately processed the next token.</remarks>
			// Token: 0x040003D9 RID: 985
			Array,
			/// <summary>
			/// Object scope - inside the object (but not in a property value).
			/// </summary>
			/// <remarks>This scope is pushed when { is found and is active before the first and between the properties in the object.
			/// Between the properties it's active when the parser is in front of the comma, the parser is never after comma as then
			/// it always immediately processed the next token.</remarks>
			// Token: 0x040003DA RID: 986
			Object,
			/// <summary>
			/// Property scope - after the property name and colon and througout the value.
			/// </summary>
			/// <remarks>This scope is pushed when a property name and colon is found.
			/// The scope remains on the stack while the property value is parsed, but once the property value ends, it's immediately removed
			/// so that it doesn't appear on the stack after the value (ever).</remarks>
			// Token: 0x040003DB RID: 987
			Property
		}

		/// <summary>
		/// Class representing scope information.
		/// </summary>
		// Token: 0x02000170 RID: 368
		private sealed class Scope
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="type">The type of the scope.</param>
			// Token: 0x06000A63 RID: 2659 RVA: 0x000222C0 File Offset: 0x000204C0
			public Scope(JsonReader.ScopeType type)
			{
				this.type = type;
			}

			/// <summary>
			/// Get/Set the number of values found under the current scope.
			/// </summary>
			// Token: 0x17000270 RID: 624
			// (get) Token: 0x06000A64 RID: 2660 RVA: 0x000222CF File Offset: 0x000204CF
			// (set) Token: 0x06000A65 RID: 2661 RVA: 0x000222D7 File Offset: 0x000204D7
			public int ValueCount { get; set; }

			/// <summary>
			/// Gets the scope type for this scope.
			/// </summary>
			// Token: 0x17000271 RID: 625
			// (get) Token: 0x06000A66 RID: 2662 RVA: 0x000222E0 File Offset: 0x000204E0
			public JsonReader.ScopeType Type
			{
				get
				{
					return this.type;
				}
			}

			/// <summary>
			/// The type of the scope.
			/// </summary>
			// Token: 0x040003DC RID: 988
			private readonly JsonReader.ScopeType type;
		}
	}
}
