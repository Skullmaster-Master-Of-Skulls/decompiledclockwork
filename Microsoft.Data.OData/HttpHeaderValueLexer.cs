using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Lexer to parse HTTP header values.
	/// </summary>
	// Token: 0x02000123 RID: 291
	internal abstract class HttpHeaderValueLexer
	{
		/// <summary>
		/// Constructs a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" />.
		/// </summary>
		/// <param name="httpHeaderName">The name of the HTTP header being parsed.</param>
		/// <param name="httpHeaderValue">The value of the HTTP header being parsed.</param>
		/// <param name="value">The value of the current parsed item. If the item type is quoted-string, this returns the unescaped and unquoted string value. For other item types,
		/// the value is the same as the original text from the header.</param>
		/// <param name="originalText">The original text of the current parsed item. If the item type is quoted-string, this returns the escaped and quoted string value straight from the header.
		/// For other item types, the original text is the same as the item value.</param>
		/// <param name="startIndexOfNextItem">The start index of the next item to be parsed.</param>
		// Token: 0x060007C6 RID: 1990 RVA: 0x00019ED4 File Offset: 0x000180D4
		private HttpHeaderValueLexer(string httpHeaderName, string httpHeaderValue, string value, string originalText, int startIndexOfNextItem)
		{
			this.httpHeaderName = httpHeaderName;
			this.httpHeaderValue = httpHeaderValue;
			this.value = value;
			this.originalText = originalText;
			if (this.httpHeaderValue != null)
			{
				HttpUtils.SkipWhitespace(this.httpHeaderValue, ref startIndexOfNextItem);
			}
			this.startIndexOfNextItem = startIndexOfNextItem;
		}

		/// <summary>
		/// The value of the current parsed item. If the item type is quoted-string, this returns the unescaped and unquoted string value. For other item types,
		/// the value is the same as the original text from the header.
		/// </summary>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00019F22 File Offset: 0x00018122
		internal string Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// The original text of the current parsed item. If the item type is quoted-string, this returns the escaped and quoted string value straight from the header.
		/// For other item types, the original text is the same as the item value.
		/// </summary>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00019F2A File Offset: 0x0001812A
		internal string OriginalText
		{
			get
			{
				return this.originalText;
			}
		}

		/// <summary>
		/// The type of the current parsed item.
		/// </summary>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060007C9 RID: 1993
		internal abstract HttpHeaderValueLexer.HttpHeaderValueItemType Type { get; }

		/// <summary>
		/// Constructs a new instance of the HTTP header value item.
		/// </summary>
		/// <param name="httpHeaderName">The name of the HTTP header being parsed.</param>
		/// <param name="httpHeaderValue">The value of the HTTP header being parsed.</param>
		/// <returns>The newly created instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" />.</returns>
		// Token: 0x060007CA RID: 1994 RVA: 0x00019F32 File Offset: 0x00018132
		internal static HttpHeaderValueLexer Create(string httpHeaderName, string httpHeaderValue)
		{
			return new HttpHeaderValueLexer.HttpHeaderStart(httpHeaderName, httpHeaderValue);
		}

		/// <summary>
		/// Reads the content of a HTTP header from this <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> instance to a new <see cref="T:Microsoft.Data.OData.HttpHeaderValue" /> instance.
		/// </summary>
		/// <returns>A new <see cref="T:Microsoft.Data.OData.HttpHeaderValue" /> instance populated with the content from this <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> instance.</returns>
		// Token: 0x060007CB RID: 1995 RVA: 0x00019F3C File Offset: 0x0001813C
		internal HttpHeaderValue ToHttpHeaderValue()
		{
			HttpHeaderValueLexer httpHeaderValueLexer = this;
			HttpHeaderValue httpHeaderValue = new HttpHeaderValue();
			while (httpHeaderValueLexer.Type != HttpHeaderValueLexer.HttpHeaderValueItemType.End)
			{
				httpHeaderValueLexer = httpHeaderValueLexer.ReadNext();
				if (httpHeaderValueLexer.Type == HttpHeaderValueLexer.HttpHeaderValueItemType.Token)
				{
					HttpHeaderValueElement httpHeaderValueElement = HttpHeaderValueLexer.ReadHttpHeaderValueElement(ref httpHeaderValueLexer);
					if (!httpHeaderValue.ContainsKey(httpHeaderValueElement.Name))
					{
						httpHeaderValue.Add(httpHeaderValueElement.Name, httpHeaderValueElement);
					}
				}
			}
			return httpHeaderValue;
		}

		/// <summary>
		/// Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.
		/// Parsing is based on this grammar:
		///     header     = "header-name" ":" 1#element
		///     element    = token [ BWS "=" BWS (token | quoted-string) ]
		///                  *( OWS ";" [ OWS parameter ] )
		///     parameter  = token [ BWS "=" BWS (token | quoted-string) ]
		/// </summary>
		/// <returns>Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.</returns>
		// Token: 0x060007CC RID: 1996
		internal abstract HttpHeaderValueLexer ReadNext();

		/// <summary>
		/// Reads a <see cref="T:Microsoft.Data.OData.HttpHeaderValueElement" /> from <paramref name="lexer" /> and advances the <paramref name="lexer" /> forward.
		/// </summary>
		/// <param name="lexer">The lexer to read from.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.HttpHeaderValueElement" /> that was read.</returns>
		// Token: 0x060007CD RID: 1997 RVA: 0x00019F90 File Offset: 0x00018190
		private static HttpHeaderValueElement ReadHttpHeaderValueElement(ref HttpHeaderValueLexer lexer)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>> { HttpHeaderValueLexer.ReadKeyValuePair(ref lexer) };
			while (lexer.Type == HttpHeaderValueLexer.HttpHeaderValueItemType.ParameterSeparator)
			{
				lexer = lexer.ReadNext();
				list.Add(HttpHeaderValueLexer.ReadKeyValuePair(ref lexer));
			}
			return new HttpHeaderValueElement(list[0].Key, list[0].Value, list.Skip<KeyValuePair<string, string>>(1).ToArray<KeyValuePair<string, string>>());
		}

		/// <summary>
		/// Reads a token or token=(token|quoted-string) from the <paramref name="lexer" />, convert it to a key value pair and advances the <paramref name="lexer" />.
		/// </summary>
		/// <param name="lexer">The lexer to read from.</param>
		/// <returns>The converted key value pair.</returns>
		// Token: 0x060007CE RID: 1998 RVA: 0x0001A004 File Offset: 0x00018204
		private static KeyValuePair<string, string> ReadKeyValuePair(ref HttpHeaderValueLexer lexer)
		{
			string text = lexer.OriginalText;
			string text2 = null;
			lexer = lexer.ReadNext();
			if (lexer.Type == HttpHeaderValueLexer.HttpHeaderValueItemType.ValueSeparator)
			{
				lexer = lexer.ReadNext();
				text2 = lexer.OriginalText;
				lexer = lexer.ReadNext();
			}
			return new KeyValuePair<string, string>(text, text2);
		}

		/// <summary>
		/// Returns true if we've parsed to the end of the header value, false otherwise.
		/// </summary>
		/// <returns>Returns true if we've parsed to the end of the header value, false otherwise.</returns>
		// Token: 0x060007CF RID: 1999 RVA: 0x0001A04F File Offset: 0x0001824F
		private bool EndOfHeaderValue()
		{
			return this.startIndexOfNextItem == this.httpHeaderValue.Length;
		}

		/// <summary>
		/// Reads a token or quoted-string value from the header.
		/// </summary>
		/// <returns>The token or quoted-string value that was read from the header.</returns>
		// Token: 0x060007D0 RID: 2000 RVA: 0x0001A06C File Offset: 0x0001826C
		private HttpHeaderValueLexer ReadNextTokenOrQuotedString()
		{
			int num = this.startIndexOfNextItem;
			bool flag;
			string text = HttpUtils.ReadTokenOrQuotedStringValue(this.httpHeaderName, this.httpHeaderValue, ref num, out flag, (string message) => new ODataException(message));
			if (num == this.startIndexOfNextItem)
			{
				throw new ODataException(Strings.HttpHeaderValueLexer_FailedToReadTokenOrQuotedString(this.httpHeaderName, this.httpHeaderValue, this.startIndexOfNextItem));
			}
			if (flag)
			{
				string text2 = this.httpHeaderValue.Substring(this.startIndexOfNextItem, num - this.startIndexOfNextItem);
				return new HttpHeaderValueLexer.HttpHeaderQuotedString(this.httpHeaderName, this.httpHeaderValue, text, text2, num);
			}
			return new HttpHeaderValueLexer.HttpHeaderToken(this.httpHeaderName, this.httpHeaderValue, text, num);
		}

		/// <summary>
		/// Reads a token from the header.
		/// </summary>
		/// <returns>The token item that was read from the header.</returns>
		// Token: 0x060007D1 RID: 2001 RVA: 0x0001A124 File Offset: 0x00018324
		private HttpHeaderValueLexer.HttpHeaderToken ReadNextToken()
		{
			HttpHeaderValueLexer httpHeaderValueLexer = this.ReadNextTokenOrQuotedString();
			if (httpHeaderValueLexer.Type == HttpHeaderValueLexer.HttpHeaderValueItemType.QuotedString)
			{
				throw new ODataException(Strings.HttpHeaderValueLexer_TokenExpectedButFoundQuotedString(this.httpHeaderName, this.httpHeaderValue, this.startIndexOfNextItem));
			}
			return (HttpHeaderValueLexer.HttpHeaderToken)httpHeaderValueLexer;
		}

		/// <summary>
		/// Reads a separator from the header.
		/// </summary>
		/// <returns>The separator item that was read from the header.</returns>
		// Token: 0x060007D2 RID: 2002 RVA: 0x0001A16C File Offset: 0x0001836C
		private HttpHeaderValueLexer.HttpHeaderSeparator ReadNextSeparator()
		{
			string text = this.httpHeaderValue.Substring(this.startIndexOfNextItem, 1);
			if (text != "," && text != ";" && text != "=")
			{
				throw new ODataException(Strings.HttpHeaderValueLexer_UnrecognizedSeparator(this.httpHeaderName, this.httpHeaderValue, this.startIndexOfNextItem, text));
			}
			return new HttpHeaderValueLexer.HttpHeaderSeparator(this.httpHeaderName, this.httpHeaderValue, text, this.startIndexOfNextItem + 1);
		}

		/// <summary>
		/// The ',' separator.
		/// </summary>
		// Token: 0x040002ED RID: 749
		internal const string ElementSeparator = ",";

		/// <summary>
		/// The ';' separator.
		/// </summary>
		// Token: 0x040002EE RID: 750
		internal const string ParameterSeparator = ";";

		/// <summary>
		/// The '=' separator.
		/// </summary>
		// Token: 0x040002EF RID: 751
		internal const string ValueSeparator = "=";

		/// <summary>
		/// The name of the HTTP header being parsed.
		/// </summary>
		// Token: 0x040002F0 RID: 752
		private readonly string httpHeaderName;

		/// <summary>
		/// The value of the HTTP header being parsed.
		/// </summary>
		// Token: 0x040002F1 RID: 753
		private readonly string httpHeaderValue;

		/// <summary>
		/// The starting index to the next item to be parsed.
		/// </summary>
		// Token: 0x040002F2 RID: 754
		private readonly int startIndexOfNextItem;

		/// <summary>
		/// The value of the current parsed item. If the item type is quoted-string, this returns the unescaped and unquoted string value. For other item types,
		/// the value is the same as the original text from the header.
		/// </summary>
		// Token: 0x040002F3 RID: 755
		private readonly string value;

		/// <summary>
		/// The original text of the current parsed item. If the item type is quoted-string, this returns the escaped and quoted string value straight from the header.
		/// For other item types, the original text is the same as the item value.
		/// </summary>
		// Token: 0x040002F4 RID: 756
		private readonly string originalText;

		/// <summary>
		/// The item type enum.
		/// </summary>
		// Token: 0x02000124 RID: 292
		internal enum HttpHeaderValueItemType
		{
			/// <summary>Currently at the start of the header value.</summary>
			// Token: 0x040002F7 RID: 759
			Start,
			/// <summary>The current item is a token.</summary>
			// Token: 0x040002F8 RID: 760
			Token,
			/// <summary>The current item is a quoted-string.</summary>
			// Token: 0x040002F9 RID: 761
			QuotedString,
			/// <summary>The current item is the header element separator ','.</summary>
			// Token: 0x040002FA RID: 762
			ElementSeparator,
			/// <summary>The current item is the parameter separator ';'.</summary>
			// Token: 0x040002FB RID: 763
			ParameterSeparator,
			/// <summary>The current item is the value separator '='.</summary>
			// Token: 0x040002FC RID: 764
			ValueSeparator,
			/// <summary>At the end of the header value.</summary>
			// Token: 0x040002FD RID: 765
			End
		}

		/// <summary>
		/// Represents the start of the http header value.
		/// </summary>
		// Token: 0x02000125 RID: 293
		private sealed class HttpHeaderStart : HttpHeaderValueLexer
		{
			/// <summary>
			/// Constructs a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer.HttpHeaderStart" />.
			/// </summary>
			/// <param name="httpHeaderName">The name of the HTTP header being parsed.</param>
			/// <param name="httpHeaderValue">The value of the HTTP header being parsed.</param>
			// Token: 0x060007D4 RID: 2004 RVA: 0x0001A1F0 File Offset: 0x000183F0
			internal HttpHeaderStart(string httpHeaderName, string httpHeaderValue)
				: base(httpHeaderName, httpHeaderValue, null, null, 0)
			{
			}

			/// <summary>
			/// The type of the current item.
			/// </summary>
			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0001A1FD File Offset: 0x000183FD
			internal override HttpHeaderValueLexer.HttpHeaderValueItemType Type
			{
				get
				{
					return HttpHeaderValueLexer.HttpHeaderValueItemType.Start;
				}
			}

			/// <summary>
			/// Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.
			/// Parsing is based on this grammar:
			///     header     = "header-name" ":" 1#element
			///     element    = token [ BWS "=" BWS (token | quoted-string) ]
			///                  *( OWS ";" [ OWS parameter ] )
			///     parameter  = token [ BWS "=" BWS (token | quoted-string) ]
			/// </summary>
			/// <returns>Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.</returns>
			// Token: 0x060007D6 RID: 2006 RVA: 0x0001A200 File Offset: 0x00018400
			internal override HttpHeaderValueLexer ReadNext()
			{
				if (this.httpHeaderValue == null || base.EndOfHeaderValue())
				{
					return HttpHeaderValueLexer.HttpHeaderEnd.Instance;
				}
				return base.ReadNextToken();
			}
		}

		/// <summary>
		/// Represents a token in the HTTP header value.
		/// </summary>
		// Token: 0x02000126 RID: 294
		private sealed class HttpHeaderToken : HttpHeaderValueLexer
		{
			/// <summary>
			/// Constructs a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer.HttpHeaderToken" />.
			/// </summary>
			/// <param name="httpHeaderName">The name of the HTTP header being parsed.</param>
			/// <param name="httpHeaderValue">The value of the HTTP header being parsed.</param>
			/// <param name="value">The value of the token.</param>
			/// <param name="startIndexOfNextItem">The start index of the next item.</param>
			// Token: 0x060007D7 RID: 2007 RVA: 0x0001A21E File Offset: 0x0001841E
			internal HttpHeaderToken(string httpHeaderName, string httpHeaderValue, string value, int startIndexOfNextItem)
				: base(httpHeaderName, httpHeaderValue, value, value, startIndexOfNextItem)
			{
			}

			/// <summary>
			/// The type of the current item.
			/// </summary>
			// Token: 0x170001FA RID: 506
			// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0001A22C File Offset: 0x0001842C
			internal override HttpHeaderValueLexer.HttpHeaderValueItemType Type
			{
				get
				{
					return HttpHeaderValueLexer.HttpHeaderValueItemType.Token;
				}
			}

			/// <summary>
			/// Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.
			/// Parsing is based on this grammar:
			///     header     = "header-name" ":" 1#element
			///     element    = token [ BWS "=" BWS (token | quoted-string) ]
			///                  *( OWS ";" [ OWS parameter ] )
			///     parameter  = token [ BWS "=" BWS (token | quoted-string) ]
			/// </summary>
			/// <returns>Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.</returns>
			// Token: 0x060007D9 RID: 2009 RVA: 0x0001A22F File Offset: 0x0001842F
			internal override HttpHeaderValueLexer ReadNext()
			{
				if (base.EndOfHeaderValue())
				{
					return HttpHeaderValueLexer.HttpHeaderEnd.Instance;
				}
				return base.ReadNextSeparator();
			}
		}

		/// <summary>
		/// Represents a quoted-string in the HTTP header value.
		/// </summary>
		// Token: 0x02000127 RID: 295
		private sealed class HttpHeaderQuotedString : HttpHeaderValueLexer
		{
			/// <summary>
			/// Constructs a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer.HttpHeaderQuotedString" />.
			/// </summary>
			/// <param name="httpHeaderName">The name of the HTTP header being parsed.</param>
			/// <param name="httpHeaderValue">The value of the HTTP header being parsed.</param>
			/// <param name="value">The value of the quoted string, unescaped and without quotes.</param>
			/// <param name="originalText">The original text of the quoted string, escaped and with quotes.</param>
			/// <param name="startIndexOfNextItem">The start index of the next item.</param>
			// Token: 0x060007DA RID: 2010 RVA: 0x0001A245 File Offset: 0x00018445
			internal HttpHeaderQuotedString(string httpHeaderName, string httpHeaderValue, string value, string originalText, int startIndexOfNextItem)
				: base(httpHeaderName, httpHeaderValue, value, originalText, startIndexOfNextItem)
			{
			}

			/// <summary>
			/// The type of the current item.
			/// </summary>
			// Token: 0x170001FB RID: 507
			// (get) Token: 0x060007DB RID: 2011 RVA: 0x0001A254 File Offset: 0x00018454
			internal override HttpHeaderValueLexer.HttpHeaderValueItemType Type
			{
				get
				{
					return HttpHeaderValueLexer.HttpHeaderValueItemType.QuotedString;
				}
			}

			/// <summary>
			/// Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.
			/// Parsing is based on this grammar:
			///     header     = "header-name" ":" 1#element
			///     element    = token [ BWS "=" BWS (token | quoted-string) ]
			///                  *( OWS ";" [ OWS parameter ] )
			///     parameter  = token [ BWS "=" BWS (token | quoted-string) ]
			/// </summary>
			/// <returns>Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.</returns>
			// Token: 0x060007DC RID: 2012 RVA: 0x0001A258 File Offset: 0x00018458
			internal override HttpHeaderValueLexer ReadNext()
			{
				if (base.EndOfHeaderValue())
				{
					return HttpHeaderValueLexer.HttpHeaderEnd.Instance;
				}
				HttpHeaderValueLexer.HttpHeaderSeparator httpHeaderSeparator = base.ReadNextSeparator();
				if (httpHeaderSeparator.Value == "," || httpHeaderSeparator.Value == ";")
				{
					return httpHeaderSeparator;
				}
				throw new ODataException(Strings.HttpHeaderValueLexer_InvalidSeparatorAfterQuotedString(this.httpHeaderName, this.httpHeaderValue, this.startIndexOfNextItem, httpHeaderSeparator.Value));
			}
		}

		/// <summary>
		/// Represents a separator in the HTTP header value.
		/// </summary>
		// Token: 0x02000128 RID: 296
		private sealed class HttpHeaderSeparator : HttpHeaderValueLexer
		{
			/// <summary>
			/// Constructs a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer.HttpHeaderSeparator" />.
			/// </summary>
			/// <param name="httpHeaderName">The name of the HTTP header being parsed.</param>
			/// <param name="httpHeaderValue">The value of the HTTP header being parsed.</param>
			/// <param name="value">The value of the separator.</param>
			/// <param name="startIndexOfNextItem">The start index of the next item.</param>
			// Token: 0x060007DD RID: 2013 RVA: 0x0001A2C7 File Offset: 0x000184C7
			internal HttpHeaderSeparator(string httpHeaderName, string httpHeaderValue, string value, int startIndexOfNextItem)
				: base(httpHeaderName, httpHeaderValue, value, value, startIndexOfNextItem)
			{
			}

			/// <summary>
			/// The type of the current item.
			/// </summary>
			// Token: 0x170001FC RID: 508
			// (get) Token: 0x060007DE RID: 2014 RVA: 0x0001A2D8 File Offset: 0x000184D8
			internal override HttpHeaderValueLexer.HttpHeaderValueItemType Type
			{
				get
				{
					string value;
					if ((value = base.Value) != null)
					{
						if (value == ",")
						{
							return HttpHeaderValueLexer.HttpHeaderValueItemType.ElementSeparator;
						}
						if (value == ";")
						{
							return HttpHeaderValueLexer.HttpHeaderValueItemType.ParameterSeparator;
						}
					}
					return HttpHeaderValueLexer.HttpHeaderValueItemType.ValueSeparator;
				}
			}

			/// <summary>
			/// Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.
			/// Parsing is based on this grammar:
			///     header     = "header-name" ":" 1#element
			///     element    = token [ BWS "=" BWS (token | quoted-string) ]
			///                  *( OWS ";" [ OWS parameter ] )
			///     parameter  = token [ BWS "=" BWS (token | quoted-string) ]
			/// </summary>
			/// <returns>Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.</returns>
			// Token: 0x060007DF RID: 2015 RVA: 0x0001A310 File Offset: 0x00018510
			internal override HttpHeaderValueLexer ReadNext()
			{
				if (base.EndOfHeaderValue())
				{
					throw new ODataException(Strings.HttpHeaderValueLexer_EndOfFileAfterSeparator(this.httpHeaderName, this.httpHeaderValue, this.startIndexOfNextItem, this.originalText));
				}
				if (base.Value == "=")
				{
					return base.ReadNextTokenOrQuotedString();
				}
				return base.ReadNextToken();
			}
		}

		/// <summary>
		/// Represents the end of the http header value.
		/// </summary>
		// Token: 0x02000129 RID: 297
		private sealed class HttpHeaderEnd : HttpHeaderValueLexer
		{
			/// <summary>
			/// Constructs a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer.HttpHeaderEnd" />.
			/// </summary>
			// Token: 0x060007E0 RID: 2016 RVA: 0x0001A36C File Offset: 0x0001856C
			private HttpHeaderEnd()
				: base(null, null, null, null, -1)
			{
			}

			/// <summary>
			/// The type of the current item.
			/// </summary>
			// Token: 0x170001FD RID: 509
			// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001A379 File Offset: 0x00018579
			internal override HttpHeaderValueLexer.HttpHeaderValueItemType Type
			{
				get
				{
					return HttpHeaderValueLexer.HttpHeaderValueItemType.End;
				}
			}

			/// <summary>
			/// Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.
			/// Parsing is based on this grammar:
			///     header     = "header-name" ":" 1#element
			///     element    = token [ BWS "=" BWS (token | quoted-string) ]
			///                  *( OWS ";" [ OWS parameter ] )
			///     parameter  = token [ BWS "=" BWS (token | quoted-string) ]
			/// </summary>
			/// <returns>Returns an instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueLexer" /> to parse the rest of the items on the header value.</returns>
			// Token: 0x060007E2 RID: 2018 RVA: 0x0001A37C File Offset: 0x0001857C
			internal override HttpHeaderValueLexer ReadNext()
			{
				return null;
			}

			/// <summary>
			/// Static instance of the end item.
			/// </summary>
			// Token: 0x040002FE RID: 766
			internal static readonly HttpHeaderValueLexer.HttpHeaderEnd Instance = new HttpHeaderValueLexer.HttpHeaderEnd();
		}
	}
}
