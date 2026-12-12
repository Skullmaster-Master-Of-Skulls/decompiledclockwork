using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods to work with HTTP concepts
	/// </summary>
	// Token: 0x0200028B RID: 651
	internal static class HttpUtils
	{
		/// <summary>Reads a Content-Type header and extracts the media type's name (type/subtype) and parameters.</summary>
		/// <param name="contentType">The Content-Type header.</param>
		/// <param name="mediaTypeName">The media type in standard type/subtype form, without parameters.</param>
		/// <param name="mediaTypeCharset">The (optional) charset parameter of the media type.</param>
		/// <returns>The parameters of the media type not including the 'charset' parameter.</returns>
		// Token: 0x060015A0 RID: 5536 RVA: 0x0004F294 File Offset: 0x0004D494
		internal static IList<KeyValuePair<string, string>> ReadMimeType(string contentType, out string mediaTypeName, out string mediaTypeCharset)
		{
			if (string.IsNullOrEmpty(contentType))
			{
				throw new ODataContentTypeException(Strings.HttpUtils_ContentTypeMissing);
			}
			IList<KeyValuePair<MediaType, string>> list = HttpUtils.ReadMediaTypes(contentType);
			if (list.Count != 1)
			{
				throw new ODataContentTypeException(Strings.HttpUtils_NoOrMoreThanOneContentTypeSpecified(contentType));
			}
			MediaType key = list[0].Key;
			MediaTypeUtils.CheckMediaTypeForWildCards(key);
			mediaTypeName = key.FullTypeName;
			mediaTypeCharset = list[0].Value;
			return key.Parameters;
		}

		/// <summary>Builds a Content-Type header which includes media type and encoding information.</summary>
		/// <param name="mediaType">Media type to be used.</param>
		/// <param name="encoding">Encoding to be used in response, possibly null.</param>
		/// <returns>The value for the Content-Type header.</returns>
		// Token: 0x060015A1 RID: 5537 RVA: 0x0004F305 File Offset: 0x0004D505
		internal static string BuildContentType(MediaType mediaType, Encoding encoding)
		{
			return mediaType.ToText(encoding);
		}

		/// <summary>Returns all media types from the specified (non-blank) <paramref name="text" />.</summary>
		/// <param name="text">Non-blank text, as it appears on an HTTP Accepts header.</param>
		/// <returns>An enumerable object with key/value pairs of media type descriptions with their (optional) charset parameter values.</returns>
		// Token: 0x060015A2 RID: 5538 RVA: 0x0004F30E File Offset: 0x0004D50E
		internal static IList<KeyValuePair<MediaType, string>> MediaTypesFromString(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return HttpUtils.ReadMediaTypes(text);
		}

		/// <summary>
		/// Does an ordinal ignore case comparision of the given media type names.
		/// </summary>
		/// <param name="mediaTypeName1">First media type name.</param>
		/// <param name="mediaTypeName2">Second media type name.</param>
		/// <returns>returns true if the media type names are the same.</returns>
		// Token: 0x060015A3 RID: 5539 RVA: 0x0004F320 File Offset: 0x0004D520
		internal static bool CompareMediaTypeNames(string mediaTypeName1, string mediaTypeName2)
		{
			return string.Equals(mediaTypeName1, mediaTypeName2, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Does an ordinal ignore case comparision of the given MIME type parameter name.
		/// </summary>
		/// <param name="parameterName1">First parameter name.</param>
		/// <param name="parameterName2">Second parameter name.</param>
		/// <returns>returns true if the parameter names are the same.</returns>
		// Token: 0x060015A4 RID: 5540 RVA: 0x0004F32A File Offset: 0x0004D52A
		internal static bool CompareMediaTypeParameterNames(string parameterName1, string parameterName2)
		{
			return string.Equals(parameterName1, parameterName2, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>Gets the best encoding available for the specified charset request.</summary>
		/// <param name="acceptableCharsets">
		/// The Accept-Charset header value (eg: "iso-8859-5, unicode-1-1;q=0.8").
		/// </param>
		/// <param name="mediaType">The media type used to compute the default encoding for the payload.</param>
		/// <param name="utf8Encoding">The encoding to use for UTF-8 charsets; we use the one without the BOM.</param>
		/// <param name="defaultEncoding">The encoding to use if no encoding could be computed from the <paramref name="acceptableCharsets" /> or <paramref name="mediaType" />.</param>
		/// <returns>An Encoding object appropriate to the specifed charset request.</returns>
		// Token: 0x060015A5 RID: 5541 RVA: 0x0004F348 File Offset: 0x0004D548
		internal static Encoding EncodingFromAcceptableCharsets(string acceptableCharsets, MediaType mediaType, Encoding utf8Encoding, Encoding defaultEncoding)
		{
			Encoding encoding = null;
			if (!string.IsNullOrEmpty(acceptableCharsets))
			{
				HttpUtils.CharsetPart[] array = new List<HttpUtils.CharsetPart>(HttpUtils.AcceptCharsetParts(acceptableCharsets)).ToArray();
				KeyValuePair<int, HttpUtils.CharsetPart>[] array2 = array.StableSort<HttpUtils.CharsetPart>((HttpUtils.CharsetPart x, HttpUtils.CharsetPart y) => y.Quality - x.Quality);
				foreach (KeyValuePair<int, HttpUtils.CharsetPart> keyValuePair in array2)
				{
					HttpUtils.CharsetPart value = keyValuePair.Value;
					if (value.Quality > 0)
					{
						if (string.Compare("utf-8", value.Charset, StringComparison.OrdinalIgnoreCase) == 0)
						{
							encoding = utf8Encoding;
							break;
						}
						encoding = HttpUtils.GetEncodingFromCharsetName(value.Charset);
						if (encoding != null)
						{
							break;
						}
					}
				}
			}
			if (encoding == null)
			{
				encoding = mediaType.SelectEncoding();
				if (encoding == null)
				{
					return defaultEncoding;
				}
			}
			return encoding;
		}

		/// <summary>
		/// Reads the numeric part of a quality value substring, normalizing it to 0-1000
		/// rather than the standard 0.000-1.000 ranges.
		/// </summary>
		/// <param name="text">Text to read qvalue from.</param>
		/// <param name="textIndex">Index into text where the qvalue starts.</param>
		/// <param name="qualityValue">After the method executes, the normalized qvalue.</param>
		/// <remarks>
		/// For more information, see RFC 2616.3.8.
		/// </remarks>
		// Token: 0x060015A6 RID: 5542 RVA: 0x0004F408 File Offset: 0x0004D608
		internal static void ReadQualityValue(string text, ref int textIndex, out int qualityValue)
		{
			char c = text[textIndex++];
			switch (c)
			{
			case '0':
				qualityValue = 0;
				break;
			case '1':
				qualityValue = 1;
				break;
			default:
				throw new ODataContentTypeException(Strings.HttpUtils_InvalidQualityValueStartChar(text, c));
			}
			if (textIndex < text.Length && text[textIndex] == '.')
			{
				textIndex++;
				int num = 1000;
				while (num > 1 && textIndex < text.Length)
				{
					char c2 = text[textIndex];
					int num2 = HttpUtils.DigitToInt32(c2);
					if (num2 < 0)
					{
						break;
					}
					textIndex++;
					num /= 10;
					qualityValue *= 10;
					qualityValue += num2;
				}
				qualityValue *= num;
				if (qualityValue > 1000)
				{
					throw new ODataContentTypeException(Strings.HttpUtils_InvalidQualityValue(qualityValue / 1000, text));
				}
			}
			else
			{
				qualityValue *= 1000;
			}
		}

		/// <summary>
		/// Validates that the HTTP method string matches one of the supported HTTP methods.
		/// </summary>
		/// <param name="httpMethodString">The HTTP method string to validate.</param>
		// Token: 0x060015A7 RID: 5543 RVA: 0x0004F4EC File Offset: 0x0004D6EC
		internal static void ValidateHttpMethod(string httpMethodString)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(httpMethodString, "httpMethodString");
			if (string.CompareOrdinal(httpMethodString, "GET") != 0 && string.CompareOrdinal(httpMethodString, "DELETE") != 0 && string.CompareOrdinal(httpMethodString, "MERGE") != 0 && string.CompareOrdinal(httpMethodString, "PATCH") != 0 && string.CompareOrdinal(httpMethodString, "POST") != 0 && string.CompareOrdinal(httpMethodString, "PUT") != 0)
			{
				throw new ODataException(Strings.HttpUtils_InvalidHttpMethodString(httpMethodString));
			}
		}

		/// <summary>
		/// Determines whether the given HTTP method is one that is accepted for queries. GET is accepted for queries.
		/// </summary>
		/// <param name="httpMethod">The HTTP method to check.</param>
		/// <returns>True if the given httpMethod is GET.</returns>
		// Token: 0x060015A8 RID: 5544 RVA: 0x0004F55E File Offset: 0x0004D75E
		internal static bool IsQueryMethod(string httpMethod)
		{
			return string.CompareOrdinal(httpMethod, "GET") == 0;
		}

		/// <summary>
		/// Gets the string status message for a given Http response status code.
		/// </summary>
		/// <param name="statusCode">The status code to get the status message for.</param>
		/// <returns>The string status message for the <paramref name="statusCode" />.</returns>
		// Token: 0x060015A9 RID: 5545 RVA: 0x0004F570 File Offset: 0x0004D770
		internal static string GetStatusMessage(int statusCode)
		{
			if (statusCode <= 206)
			{
				switch (statusCode)
				{
				case 100:
					return "Continue";
				case 101:
					return "Switching Protocols";
				default:
					switch (statusCode)
					{
					case 200:
						return "OK";
					case 201:
						return "Created";
					case 202:
						return "Accepted";
					case 203:
						return "Non-Authoritative Information";
					case 204:
						return "No Content";
					case 205:
						return "Reset Content";
					case 206:
						return "Partial Content";
					}
					break;
				}
			}
			else
			{
				switch (statusCode)
				{
				case 300:
					return "Multiple Choices";
				case 301:
					return "Moved Permanently";
				case 302:
					return "Found";
				case 303:
					return "See Other";
				case 304:
					return "Not Modified";
				case 305:
					return "Use Proxy";
				case 306:
					break;
				case 307:
					return "Temporary Redirect";
				default:
					switch (statusCode)
					{
					case 400:
						return "Bad Request";
					case 401:
						return "Unauthorized";
					case 402:
						return "Payment Required";
					case 403:
						return "Forbidden";
					case 404:
						return "Not Found";
					case 405:
						return "Method Not Allowed";
					case 406:
						return "Not Acceptable";
					case 407:
						return "Proxy Authentication Required";
					case 408:
						return "Request Time-out";
					case 409:
						return "Conflict";
					case 410:
						return "Gone";
					case 411:
						return "Length Required";
					case 412:
						return "Precondition Failed";
					case 413:
						return "Request Entity Too Large";
					case 414:
						return "Request-URI Too Large";
					case 415:
						return "Unsupported Media Type";
					case 416:
						return "Requested range not satisfiable";
					case 417:
						return "Expectation Failed";
					default:
						switch (statusCode)
						{
						case 500:
							return "Internal Server Error";
						case 501:
							return "Not Implemented";
						case 502:
							return "Bad Gateway";
						case 503:
							return "Service Unavailable";
						case 504:
							return "Gateway Time-out";
						case 505:
							return "HTTP Version not supported";
						}
						break;
					}
					break;
				}
			}
			return "Unknown Status Code";
		}

		/// <summary>
		/// Returns the encoding object for the specified charset name.
		/// </summary>
		/// <param name="charsetName">The of the charset to get the encoding for.</param>
		/// <returns>The encoding object or null if such encoding is not supported.</returns>
		// Token: 0x060015AA RID: 5546 RVA: 0x0004F764 File Offset: 0x0004D964
		internal static Encoding GetEncodingFromCharsetName(string charsetName)
		{
			Encoding encoding;
			try
			{
				encoding = Encoding.GetEncoding(charsetName, new EncoderExceptionFallback(), new DecoderExceptionFallback());
			}
			catch (ArgumentException)
			{
				encoding = null;
			}
			return encoding;
		}

		/// <summary>
		/// Reads a token or quoted-string value from the header.
		/// </summary>
		/// <param name="headerName">Name of the header.</param>
		/// <param name="headerText">Header text.</param>
		/// <param name="textIndex">Parsing index in <paramref name="headerText" />.</param>
		/// <param name="isQuotedString">Returns true if the value is a quoted-string, false if the value is a token.</param>
		/// <param name="createException">Func to create the appropriate exception to throw from the given error message.</param>
		/// <returns>The token or quoted-string value that was read from the header.</returns>
		// Token: 0x060015AB RID: 5547 RVA: 0x0004F79C File Offset: 0x0004D99C
		internal static string ReadTokenOrQuotedStringValue(string headerName, string headerText, ref int textIndex, out bool isQuotedString, Func<string, Exception> createException)
		{
			StringBuilder stringBuilder = new StringBuilder();
			isQuotedString = false;
			if (textIndex < headerText.Length && headerText[textIndex] == '"')
			{
				textIndex++;
				isQuotedString = true;
			}
			char c = '\0';
			while (textIndex < headerText.Length)
			{
				c = headerText[textIndex];
				if (c == '\\' || c == '"')
				{
					if (!isQuotedString)
					{
						throw createException(Strings.HttpUtils_EscapeCharWithoutQuotes(headerName, headerText, textIndex, c));
					}
					textIndex++;
					if (c == '"')
					{
						break;
					}
					if (textIndex >= headerText.Length)
					{
						throw createException(Strings.HttpUtils_EscapeCharAtEnd(headerName, headerText, textIndex, c));
					}
					c = headerText[textIndex];
				}
				else
				{
					if (!isQuotedString && !HttpUtils.IsHttpToken(c))
					{
						break;
					}
					if (isQuotedString && !HttpUtils.IsValidInQuotedHeaderValue(c))
					{
						throw createException(Strings.HttpUtils_InvalidCharacterInQuotedParameterValue(headerName, headerText, textIndex, c));
					}
				}
				stringBuilder.Append(c);
				textIndex++;
			}
			if (isQuotedString && c != '"')
			{
				throw createException(Strings.HttpUtils_ClosingQuoteNotFound(headerName, headerText, textIndex));
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Skips whitespace in the specified text by advancing an index to
		/// the next non-whitespace character.
		/// </summary>
		/// <param name="text">Text to scan.</param>
		/// <param name="textIndex">Index to begin scanning from.</param>
		/// <returns>true if the end of the string was reached, false otherwise.</returns>
		// Token: 0x060015AC RID: 5548 RVA: 0x0004F8BE File Offset: 0x0004DABE
		internal static bool SkipWhitespace(string text, ref int textIndex)
		{
			while (textIndex < text.Length && char.IsWhiteSpace(text, textIndex))
			{
				textIndex++;
			}
			return textIndex == text.Length;
		}

		/// <summary>
		/// Enumerates each charset part in the specified Accept-Charset header.
		/// </summary>
		/// <param name="headerValue">Non-null and non-empty header value for Accept-Charset.</param>
		/// <returns>
		/// A (non-sorted) enumeration of CharsetPart elements, which include
		/// a charset name and a quality (preference) value, normalized to 0-1000.
		/// </returns>
		// Token: 0x060015AD RID: 5549 RVA: 0x0004FB98 File Offset: 0x0004DD98
		private static IEnumerable<HttpUtils.CharsetPart> AcceptCharsetParts(string headerValue)
		{
			bool commaRequired = false;
			int headerIndex = 0;
			while (headerIndex < headerValue.Length && !HttpUtils.SkipWhitespace(headerValue, ref headerIndex))
			{
				if (headerValue[headerIndex] == ',')
				{
					commaRequired = false;
					headerIndex++;
				}
				else
				{
					if (commaRequired)
					{
						throw new ODataContentTypeException(Strings.HttpUtils_MissingSeparatorBetweenCharsets(headerValue));
					}
					int headerStart = headerIndex;
					int headerNameEnd = headerStart;
					bool endReached = HttpUtils.ReadToken(headerValue, ref headerNameEnd);
					if (headerNameEnd == headerIndex)
					{
						throw new ODataContentTypeException(Strings.HttpUtils_InvalidCharsetName(headerValue));
					}
					int qualityValue;
					int headerEnd;
					if (endReached)
					{
						qualityValue = 1000;
						headerEnd = headerNameEnd;
					}
					else
					{
						char c = headerValue[headerNameEnd];
						if (!HttpUtils.IsHttpSeparator(c))
						{
							throw new ODataContentTypeException(Strings.HttpUtils_InvalidSeparatorBetweenCharsets(headerValue));
						}
						if (c == ';')
						{
							if (HttpUtils.ReadLiteral(headerValue, headerNameEnd, ";q="))
							{
								throw new ODataContentTypeException(Strings.HttpUtils_UnexpectedEndOfQValue(headerValue));
							}
							headerEnd = headerNameEnd + 3;
							HttpUtils.ReadQualityValue(headerValue, ref headerEnd, out qualityValue);
						}
						else
						{
							qualityValue = 1000;
							headerEnd = headerNameEnd;
						}
					}
					yield return new HttpUtils.CharsetPart(headerValue.Substring(headerStart, headerNameEnd - headerStart), qualityValue);
					commaRequired = true;
					headerIndex = headerEnd;
				}
			}
			yield break;
		}

		/// <summary>Reads a media type definition as used in a Content-Type header.</summary>
		/// <param name="text">Text to read.</param>
		/// <returns>A list of key/value pairs representing the <see cref="T:Microsoft.Data.OData.MediaType" />s and their (optional) 'charset' parameters
		/// parsed from the specified <paramref name="text" /></returns>
		// Token: 0x060015AE RID: 5550 RVA: 0x0004FBB8 File Offset: 0x0004DDB8
		private static IList<KeyValuePair<MediaType, string>> ReadMediaTypes(string text)
		{
			List<KeyValuePair<string, string>> list = null;
			List<KeyValuePair<MediaType, string>> list2 = new List<KeyValuePair<MediaType, string>>();
			int num = 0;
			while (!HttpUtils.SkipWhitespace(text, ref num))
			{
				string text2;
				string text3;
				HttpUtils.ReadMediaTypeAndSubtype(text, ref num, out text2, out text3);
				string text4 = null;
				while (!HttpUtils.SkipWhitespace(text, ref num))
				{
					if (text[num] == ',')
					{
						num++;
						break;
					}
					if (text[num] != ';')
					{
						throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeRequiresSemicolonBeforeParameter(text));
					}
					num++;
					if (HttpUtils.SkipWhitespace(text, ref num))
					{
						break;
					}
					HttpUtils.ReadMediaTypeParameter(text, ref num, ref list, ref text4);
				}
				list2.Add(new KeyValuePair<MediaType, string>(new MediaType(text2, text3, (list == null) ? null : list.ToArray()), text4));
				list = null;
			}
			return list2;
		}

		/// <summary>Read a parameter for a media type/range.</summary>
		/// <param name="text">Text to read from.</param>
		/// <param name="textIndex">Pointer in text.</param>
		/// <param name="parameters">Array with parameters to grow as necessary.</param>
		/// <param name="charset">The (optional) charset parameter value.</param>
		// Token: 0x060015AF RID: 5551 RVA: 0x0004FC6C File Offset: 0x0004DE6C
		private static void ReadMediaTypeParameter(string text, ref int textIndex, ref List<KeyValuePair<string, string>> parameters, ref string charset)
		{
			int num = textIndex;
			bool flag = HttpUtils.ReadToken(text, ref textIndex);
			string text2 = text.Substring(num, textIndex - num);
			if (text2.Length == 0)
			{
				throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeMissingParameterName);
			}
			if (flag)
			{
				throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeMissingParameterValue(text2));
			}
			if (text[textIndex] != '=')
			{
				throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeMissingParameterValue(text2));
			}
			textIndex++;
			bool flag2;
			string text3 = HttpUtils.ReadTokenOrQuotedStringValue("Content-Type", text, ref textIndex, out flag2, (string message) => new ODataContentTypeException(message));
			if (HttpUtils.CompareMediaTypeParameterNames("charset", text2))
			{
				charset = text3;
				return;
			}
			if (parameters == null)
			{
				parameters = new List<KeyValuePair<string, string>>(1);
			}
			parameters.Add(new KeyValuePair<string, string>(text2, text3));
		}

		/// <summary>Reads the type and subtype specifications for a media type name.</summary>
		/// <param name="mediaTypeName">Text in which specification exists.</param>
		/// <param name="textIndex">Pointer into text.</param>
		/// <param name="type">Type of media found.</param>
		/// <param name="subType">Subtype of media found.</param>
		// Token: 0x060015B0 RID: 5552 RVA: 0x0004FD2C File Offset: 0x0004DF2C
		private static void ReadMediaTypeAndSubtype(string mediaTypeName, ref int textIndex, out string type, out string subType)
		{
			int num = textIndex;
			if (HttpUtils.ReadToken(mediaTypeName, ref textIndex))
			{
				throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeUnspecified(mediaTypeName));
			}
			if (mediaTypeName[textIndex] != '/')
			{
				throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeRequiresSlash(mediaTypeName));
			}
			type = mediaTypeName.Substring(num, textIndex - num);
			textIndex++;
			int num2 = textIndex;
			HttpUtils.ReadToken(mediaTypeName, ref textIndex);
			if (textIndex == num2)
			{
				throw new ODataContentTypeException(Strings.HttpUtils_MediaTypeRequiresSubType(mediaTypeName));
			}
			subType = mediaTypeName.Substring(num2, textIndex - num2);
		}

		/// <summary>
		/// Determines whether the specified character is a valid HTTP header token character.
		/// </summary>
		/// <param name="c">Character to verify.</param>
		/// <returns>true if c is a valid HTTP header token character; false otherwise.</returns>
		// Token: 0x060015B1 RID: 5553 RVA: 0x0004FDA5 File Offset: 0x0004DFA5
		private static bool IsHttpToken(char c)
		{
			return c < '\u007f' && c > '\u001f' && !HttpUtils.IsHttpSeparator(c);
		}

		/// <summary>
		/// Determines whether the specified character is valid in the quoted header values.
		/// </summary>
		/// <param name="c">Character to verify.</param>
		/// <returns>true if c is a valid in a quoted HTTP header value; false otherwise.</returns>
		// Token: 0x060015B2 RID: 5554 RVA: 0x0004FDBC File Offset: 0x0004DFBC
		private static bool IsValidInQuotedHeaderValue(char c)
		{
			return (c >= ' ' || c == ' ' || c == '\t') && c != '\u007f';
		}

		/// <summary>
		/// Determines whether the specified character is a valid HTTP separator.
		/// </summary>
		/// <param name="c">Character to verify.</param>
		/// <returns>true if c is a separator; false otherwise.</returns>
		/// <remarks>
		/// See RFC 2616 2.2 for further information.
		/// </remarks>
		// Token: 0x060015B3 RID: 5555 RVA: 0x0004FDE4 File Offset: 0x0004DFE4
		private static bool IsHttpSeparator(char c)
		{
			return c == '(' || c == ')' || c == '<' || c == '>' || c == '@' || c == ',' || c == ';' || c == ':' || c == '\\' || c == '"' || c == '/' || c == '[' || c == ']' || c == '?' || c == '=' || c == '{' || c == '}' || c == ' ' || c == '\t';
		}

		/// <summary>
		/// Reads a token on the specified text by advancing an index on it.
		/// </summary>
		/// <param name="text">Text to read token from.</param>
		/// <param name="textIndex">Index for the position being scanned on text.</param>
		/// <returns>true if the end of the text was reached; false otherwise.</returns>
		// Token: 0x060015B4 RID: 5556 RVA: 0x0004FE52 File Offset: 0x0004E052
		private static bool ReadToken(string text, ref int textIndex)
		{
			while (textIndex < text.Length && HttpUtils.IsHttpToken(text[textIndex]))
			{
				textIndex++;
			}
			return textIndex == text.Length;
		}

		/// <summary>
		/// Converts the specified character from the ASCII range to a digit.
		/// </summary>
		/// <param name="c">Character to convert.</param>
		/// <returns>
		/// The Int32 value for c, or -1 if it is an element separator.
		/// </returns>
		// Token: 0x060015B5 RID: 5557 RVA: 0x0004FE7F File Offset: 0x0004E07F
		private static int DigitToInt32(char c)
		{
			if (c >= '0' && c <= '9')
			{
				return (int)(c - '0');
			}
			if (HttpUtils.IsHttpElementSeparator(c))
			{
				return -1;
			}
			throw new ODataException(Strings.HttpUtils_CannotConvertCharToInt(c));
		}

		/// <summary>
		/// Verfies whether the specified character is a valid separator in
		/// an HTTP header list of element.
		/// </summary>
		/// <param name="c">Character to verify.</param>
		/// <returns>true if c is a valid character for separating elements; false otherwise.</returns>
		// Token: 0x060015B6 RID: 5558 RVA: 0x0004FEAA File Offset: 0x0004E0AA
		private static bool IsHttpElementSeparator(char c)
		{
			return c == ',' || c == ' ' || c == '\t';
		}

		/// <summary>
		/// "Reads" a literal from the specified string by verifying that
		/// the exact text can be found at the specified position.
		/// </summary>
		/// <param name="text">Text within which a literal should be checked.</param>
		/// <param name="textIndex">Index in text where the literal should be found.</param>
		/// <param name="literal">Literal to check at the specified position.</param>
		/// <returns>true if the end of string is found; false otherwise.</returns>
		// Token: 0x060015B7 RID: 5559 RVA: 0x0004FEBD File Offset: 0x0004E0BD
		private static bool ReadLiteral(string text, int textIndex, string literal)
		{
			if (string.Compare(text, textIndex, literal, 0, literal.Length, StringComparison.Ordinal) != 0)
			{
				throw new ODataException(Strings.HttpUtils_ExpectedLiteralNotFoundInString(literal, textIndex, text));
			}
			return textIndex + literal.Length == text.Length;
		}

		/// <summary>
		/// Structure to represent a charset name with a quality value.
		/// </summary>
		// Token: 0x0200028C RID: 652
		private struct CharsetPart
		{
			/// <summary>
			/// Initializes a new CharsetPart with the specified values.
			/// </summary>
			/// <param name="charset">Name of charset.</param>
			/// <param name="quality">Charset quality (desirability), normalized to 0-1000.</param>
			// Token: 0x060015BA RID: 5562 RVA: 0x0004FEF4 File Offset: 0x0004E0F4
			internal CharsetPart(string charset, int quality)
			{
				this.Charset = charset;
				this.Quality = quality;
			}

			/// <summary>Name of the charset.</summary>
			// Token: 0x04000854 RID: 2132
			internal readonly string Charset;

			/// <summary>Charset quality (desirability), normalized to 0-1000.</summary>
			// Token: 0x04000855 RID: 2133
			internal readonly int Quality;
		}
	}
}
