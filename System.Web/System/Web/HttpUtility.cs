using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Provides methods for encoding and decoding URLs when processing Web requests. This class cannot be inherited. </summary>
	// Token: 0x020000B9 RID: 185
	public sealed class HttpUtility
	{
		/// <summary>Converts a string that has been HTML-encoded for HTTP transmission into a decoded string.</summary>
		/// <param name="s">The string to decode. </param>
		/// <returns>A decoded string.</returns>
		// Token: 0x06000CDC RID: 3292 RVA: 0x00024014 File Offset: 0x00022214
		public static string HtmlDecode(string s)
		{
			return HttpEncoder.Current.HtmlDecode(s);
		}

		/// <summary>Converts a string that has been HTML-encoded into a decoded string, and sends the decoded string to a <see cref="T:System.IO.TextWriter" /> output stream.</summary>
		/// <param name="s">The string to decode. </param>
		/// <param name="output">A <see cref="T:System.IO.TextWriter" /> stream of output. </param>
		// Token: 0x06000CDD RID: 3293 RVA: 0x00024021 File Offset: 0x00022221
		public static void HtmlDecode(string s, TextWriter output)
		{
			HttpEncoder.Current.HtmlDecode(s, output);
		}

		/// <summary>Converts a string to an HTML-encoded string.</summary>
		/// <param name="s">The string to encode. </param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000CDE RID: 3294 RVA: 0x0002402F File Offset: 0x0002222F
		public static string HtmlEncode(string s)
		{
			return HttpEncoder.Current.HtmlEncode(s);
		}

		/// <summary>Converts an object's string representation into an HTML-encoded string, and returns the encoded string.</summary>
		/// <param name="value">An object.</param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000CDF RID: 3295 RVA: 0x0002403C File Offset: 0x0002223C
		public static string HtmlEncode(object value)
		{
			if (value == null)
			{
				return null;
			}
			IHtmlString htmlString = value as IHtmlString;
			if (htmlString != null)
			{
				return htmlString.ToHtmlString();
			}
			return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture));
		}

		/// <summary>Converts a string into an HTML-encoded string, and returns the output as a <see cref="T:System.IO.TextWriter" /> stream of output.</summary>
		/// <param name="s">The string to encode </param>
		/// <param name="output">A <see cref="T:System.IO.TextWriter" /> output stream. </param>
		// Token: 0x06000CE0 RID: 3296 RVA: 0x0002406F File Offset: 0x0002226F
		public static void HtmlEncode(string s, TextWriter output)
		{
			HttpEncoder.Current.HtmlEncode(s, output);
		}

		/// <summary>Minimally converts a string to an HTML-encoded string.</summary>
		/// <param name="s">The string to encode. </param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000CE1 RID: 3297 RVA: 0x0002407D File Offset: 0x0002227D
		public static string HtmlAttributeEncode(string s)
		{
			return HttpEncoder.Current.HtmlAttributeEncode(s);
		}

		/// <summary>Minimally converts a string into an HTML-encoded string and sends the encoded string to a <see cref="T:System.IO.TextWriter" /> output stream.</summary>
		/// <param name="s">The string to encode </param>
		/// <param name="output">A <see cref="T:System.IO.TextWriter" /> output stream. </param>
		// Token: 0x06000CE2 RID: 3298 RVA: 0x0002408A File Offset: 0x0002228A
		public static void HtmlAttributeEncode(string s, TextWriter output)
		{
			HttpEncoder.Current.HtmlAttributeEncode(s, output);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00024098 File Offset: 0x00022298
		internal static string FormatPlainTextSpacesAsHtml(string s)
		{
			if (s == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder);
			int length = s.Length;
			for (int i = 0; i < length; i++)
			{
				char c = s[i];
				if (c == ' ')
				{
					stringWriter.Write("&nbsp;");
				}
				else
				{
					stringWriter.Write(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x000240F4 File Offset: 0x000222F4
		internal static string FormatPlainTextAsHtml(string s)
		{
			if (s == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder);
			HttpUtility.FormatPlainTextAsHtml(s, stringWriter);
			return stringBuilder.ToString();
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00024120 File Offset: 0x00022320
		internal static void FormatPlainTextAsHtml(string s, TextWriter output)
		{
			if (s == null)
			{
				return;
			}
			int length = s.Length;
			char c = '\0';
			int i = 0;
			while (i < length)
			{
				char c2 = s[i];
				if (c2 <= ' ')
				{
					if (c2 != '\n')
					{
						if (c2 != '\r')
						{
							if (c2 != ' ')
							{
								goto IL_00B7;
							}
							if (c == ' ')
							{
								output.Write("&nbsp;");
							}
							else
							{
								output.Write(c2);
							}
						}
					}
					else
					{
						output.Write("<br>");
					}
				}
				else if (c2 <= '&')
				{
					if (c2 != '"')
					{
						if (c2 != '&')
						{
							goto IL_00B7;
						}
						output.Write("&amp;");
					}
					else
					{
						output.Write("&quot;");
					}
				}
				else if (c2 != '<')
				{
					if (c2 != '>')
					{
						goto IL_00B7;
					}
					output.Write("&gt;");
				}
				else
				{
					output.Write("&lt;");
				}
				IL_00F8:
				c = c2;
				i++;
				continue;
				IL_00B7:
				if (c2 >= '\u00a0' && c2 < 'Ā')
				{
					output.Write("&#");
					int num = (int)c2;
					output.Write(num.ToString(NumberFormatInfo.InvariantInfo));
					output.Write(';');
					goto IL_00F8;
				}
				output.Write(c2);
				goto IL_00F8;
			}
		}

		/// <summary>Parses a query string into a <see cref="T:System.Collections.Specialized.NameValueCollection" /> using <see cref="P:System.Text.Encoding.UTF8" /> encoding.</summary>
		/// <param name="query">The query string to parse.</param>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of query parameters and values.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="query" /> is <see langword="null" />. </exception>
		// Token: 0x06000CE6 RID: 3302 RVA: 0x00024232 File Offset: 0x00022432
		public static NameValueCollection ParseQueryString(string query)
		{
			return HttpUtility.ParseQueryString(query, Encoding.UTF8);
		}

		/// <summary>Parses a query string into a <see cref="T:System.Collections.Specialized.NameValueCollection" /> using the specified <see cref="T:System.Text.Encoding" />. </summary>
		/// <param name="query">The query string to parse.</param>
		/// <param name="encoding">The <see cref="T:System.Text.Encoding" /> to use.</param>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of query parameters and values.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="query" /> is <see langword="null" />.- or -
		///         <paramref name="encoding" /> is <see langword="null" />.</exception>
		// Token: 0x06000CE7 RID: 3303 RVA: 0x00024240 File Offset: 0x00022440
		public static NameValueCollection ParseQueryString(string query, Encoding encoding)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			if (query.Length > 0 && query[0] == '?')
			{
				query = query.Substring(1);
			}
			return new HttpValueCollection(query, false, true, encoding);
		}

		/// <summary>Encodes a URL string.</summary>
		/// <param name="str">The text to encode. </param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000CE8 RID: 3304 RVA: 0x0002428F File Offset: 0x0002248F
		public static string UrlEncode(string str)
		{
			if (str == null)
			{
				return null;
			}
			return HttpUtility.UrlEncode(str, Encoding.UTF8);
		}

		/// <summary>Do not use; intended only for browser compatibility. Use <see cref="M:System.Web.HttpUtility.UrlEncode(System.String)" />.</summary>
		/// <param name="str">The text to encode. </param>
		/// <returns>The encoded text.</returns>
		// Token: 0x06000CE9 RID: 3305 RVA: 0x000242A1 File Offset: 0x000224A1
		public static string UrlPathEncode(string str)
		{
			return HttpEncoder.Current.UrlPathEncode(str);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x000242B0 File Offset: 0x000224B0
		internal static string AspCompatUrlEncode(string s)
		{
			s = HttpUtility.UrlEncode(s);
			s = s.Replace("!", "%21");
			s = s.Replace("*", "%2A");
			s = s.Replace("(", "%28");
			s = s.Replace(")", "%29");
			s = s.Replace("-", "%2D");
			s = s.Replace(".", "%2E");
			s = s.Replace("_", "%5F");
			s = s.Replace("\\", "%5C");
			return s;
		}

		/// <summary>Encodes a URL string using the specified encoding object.</summary>
		/// <param name="str">The text to encode. </param>
		/// <param name="e">The <see cref="T:System.Text.Encoding" /> object that specifies the encoding scheme. </param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000CEB RID: 3307 RVA: 0x00024356 File Offset: 0x00022556
		public static string UrlEncode(string str, Encoding e)
		{
			if (str == null)
			{
				return null;
			}
			return Encoding.ASCII.GetString(HttpUtility.UrlEncodeToBytes(str, e));
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0002436E File Offset: 0x0002256E
		internal static string UrlEncodeNonAscii(string str, Encoding e)
		{
			return HttpEncoder.Current.UrlEncodeNonAscii(str, e);
		}

		/// <summary>Converts a byte array into an encoded URL string.</summary>
		/// <param name="bytes">The array of bytes to encode. </param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000CED RID: 3309 RVA: 0x0002437C File Offset: 0x0002257C
		public static string UrlEncode(byte[] bytes)
		{
			if (bytes == null)
			{
				return null;
			}
			return Encoding.ASCII.GetString(HttpUtility.UrlEncodeToBytes(bytes));
		}

		/// <summary>Converts a byte array into a URL-encoded string, starting at the specified position in the array and continuing for the specified number of bytes.</summary>
		/// <param name="bytes">The array of bytes to encode. </param>
		/// <param name="offset">The position in the byte array at which to begin encoding. </param>
		/// <param name="count">The number of bytes to encode. </param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000CEE RID: 3310 RVA: 0x00024393 File Offset: 0x00022593
		public static string UrlEncode(byte[] bytes, int offset, int count)
		{
			if (bytes == null)
			{
				return null;
			}
			return Encoding.ASCII.GetString(HttpUtility.UrlEncodeToBytes(bytes, offset, count));
		}

		/// <summary>Converts a string into a URL-encoded array of bytes.</summary>
		/// <param name="str">The string to encode. </param>
		/// <returns>An encoded array of bytes.</returns>
		// Token: 0x06000CEF RID: 3311 RVA: 0x000243AC File Offset: 0x000225AC
		public static byte[] UrlEncodeToBytes(string str)
		{
			if (str == null)
			{
				return null;
			}
			return HttpUtility.UrlEncodeToBytes(str, Encoding.UTF8);
		}

		/// <summary>Converts a string into a URL-encoded array of bytes using the specified encoding object.</summary>
		/// <param name="str">The string to encode </param>
		/// <param name="e">The <see cref="T:System.Text.Encoding" /> that specifies the encoding scheme. </param>
		/// <returns>An encoded array of bytes.</returns>
		// Token: 0x06000CF0 RID: 3312 RVA: 0x000243C0 File Offset: 0x000225C0
		public static byte[] UrlEncodeToBytes(string str, Encoding e)
		{
			if (str == null)
			{
				return null;
			}
			byte[] bytes = e.GetBytes(str);
			return HttpEncoder.Current.UrlEncode(bytes, 0, bytes.Length, false);
		}

		/// <summary>Converts an array of bytes into a URL-encoded array of bytes.</summary>
		/// <param name="bytes">The array of bytes to encode. </param>
		/// <returns>An encoded array of bytes.</returns>
		// Token: 0x06000CF1 RID: 3313 RVA: 0x000243EA File Offset: 0x000225EA
		public static byte[] UrlEncodeToBytes(byte[] bytes)
		{
			if (bytes == null)
			{
				return null;
			}
			return HttpUtility.UrlEncodeToBytes(bytes, 0, bytes.Length);
		}

		/// <summary>Converts an array of bytes into a URL-encoded array of bytes, starting at the specified position in the array and continuing for the specified number of bytes.</summary>
		/// <param name="bytes">The array of bytes to encode. </param>
		/// <param name="offset">The position in the byte array at which to begin encoding. </param>
		/// <param name="count">The number of bytes to encode. </param>
		/// <returns>An encoded array of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="bytes" /> is <see langword="null" />, but <paramref name="count" /> does not equal <see langword="0" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="offset" /> is less than <see langword="0" /> or greater than the length of the <paramref name="bytes" /> array.- or -
		///         <paramref name="count" /> is less than <see langword="0" />, or <paramref name="count" /> + <paramref name="offset" /> is greater than the length of the <paramref name="bytes" /> array.</exception>
		// Token: 0x06000CF2 RID: 3314 RVA: 0x000243FB File Offset: 0x000225FB
		public static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
		{
			return HttpEncoder.Current.UrlEncode(bytes, offset, count, true);
		}

		/// <summary>Converts a string into a Unicode string.</summary>
		/// <param name="str">The string to convert. </param>
		/// <returns>A Unicode string in %<paramref name="UnicodeValue" /> notation.</returns>
		// Token: 0x06000CF3 RID: 3315 RVA: 0x0002440B File Offset: 0x0002260B
		[Obsolete("This method produces non-standards-compliant output and has interoperability issues. The preferred alternative is UrlEncode(String).")]
		public static string UrlEncodeUnicode(string str)
		{
			return HttpEncoder.Current.UrlEncodeUnicode(str, false);
		}

		/// <summary>Converts a Unicode string into an array of bytes.</summary>
		/// <param name="str">The string to convert. </param>
		/// <returns>A byte array.</returns>
		// Token: 0x06000CF4 RID: 3316 RVA: 0x00024419 File Offset: 0x00022619
		[Obsolete("This method produces non-standards-compliant output and has interoperability issues. The preferred alternative is UrlEncodeToBytes(String).")]
		public static byte[] UrlEncodeUnicodeToBytes(string str)
		{
			if (str == null)
			{
				return null;
			}
			return Encoding.ASCII.GetBytes(HttpUtility.UrlEncodeUnicode(str));
		}

		/// <summary>Converts a string that has been encoded for transmission in a URL into a decoded string.</summary>
		/// <param name="str">The string to decode. </param>
		/// <returns>A decoded string.</returns>
		// Token: 0x06000CF5 RID: 3317 RVA: 0x00024430 File Offset: 0x00022630
		public static string UrlDecode(string str)
		{
			if (str == null)
			{
				return null;
			}
			return HttpUtility.UrlDecode(str, Encoding.UTF8);
		}

		/// <summary>Converts a URL-encoded string into a decoded string, using the specified encoding object.</summary>
		/// <param name="str">The string to decode. </param>
		/// <param name="e">The <see cref="T:System.Text.Encoding" /> that specifies the decoding scheme. </param>
		/// <returns>A decoded string.</returns>
		// Token: 0x06000CF6 RID: 3318 RVA: 0x00024442 File Offset: 0x00022642
		public static string UrlDecode(string str, Encoding e)
		{
			return HttpEncoder.Current.UrlDecode(str, e);
		}

		/// <summary>Converts a URL-encoded byte array into a decoded string using the specified decoding object.</summary>
		/// <param name="bytes">The array of bytes to decode. </param>
		/// <param name="e">The <see cref="T:System.Text.Encoding" /> that specifies the decoding scheme. </param>
		/// <returns>A decoded string.</returns>
		// Token: 0x06000CF7 RID: 3319 RVA: 0x00024450 File Offset: 0x00022650
		public static string UrlDecode(byte[] bytes, Encoding e)
		{
			if (bytes == null)
			{
				return null;
			}
			return HttpUtility.UrlDecode(bytes, 0, bytes.Length, e);
		}

		/// <summary>Converts a URL-encoded byte array into a decoded string using the specified encoding object, starting at the specified position in the array, and continuing for the specified number of bytes.</summary>
		/// <param name="bytes">The array of bytes to decode. </param>
		/// <param name="offset">The position in the byte to begin decoding. </param>
		/// <param name="count">The number of bytes to decode. </param>
		/// <param name="e">The <see cref="T:System.Text.Encoding" /> object that specifies the decoding scheme. </param>
		/// <returns>A decoded string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="bytes" /> is <see langword="null" />, but <paramref name="count" /> does not equal <see langword="0" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="offset" /> is less than <see langword="0" /> or greater than the length of the <paramref name="bytes" /> array.- or -
		///         <paramref name="count" /> is less than <see langword="0" />, or <paramref name="count" /> + <paramref name="offset" /> is greater than the length of the <paramref name="bytes" /> array.</exception>
		// Token: 0x06000CF8 RID: 3320 RVA: 0x00024462 File Offset: 0x00022662
		public static string UrlDecode(byte[] bytes, int offset, int count, Encoding e)
		{
			return HttpEncoder.Current.UrlDecode(bytes, offset, count, e);
		}

		/// <summary>Converts a URL-encoded string into a decoded array of bytes.</summary>
		/// <param name="str">The string to decode. </param>
		/// <returns>A decoded array of bytes.</returns>
		// Token: 0x06000CF9 RID: 3321 RVA: 0x00024472 File Offset: 0x00022672
		public static byte[] UrlDecodeToBytes(string str)
		{
			if (str == null)
			{
				return null;
			}
			return HttpUtility.UrlDecodeToBytes(str, Encoding.UTF8);
		}

		/// <summary>Converts a URL-encoded string into a decoded array of bytes using the specified decoding object.</summary>
		/// <param name="str">The string to decode. </param>
		/// <param name="e">The <see cref="T:System.Text.Encoding" /> object that specifies the decoding scheme. </param>
		/// <returns>A decoded array of bytes.</returns>
		// Token: 0x06000CFA RID: 3322 RVA: 0x00024484 File Offset: 0x00022684
		public static byte[] UrlDecodeToBytes(string str, Encoding e)
		{
			if (str == null)
			{
				return null;
			}
			return HttpUtility.UrlDecodeToBytes(e.GetBytes(str));
		}

		/// <summary>Converts a URL-encoded array of bytes into a decoded array of bytes.</summary>
		/// <param name="bytes">The array of bytes to decode. </param>
		/// <returns>A decoded array of bytes.</returns>
		// Token: 0x06000CFB RID: 3323 RVA: 0x00024497 File Offset: 0x00022697
		public static byte[] UrlDecodeToBytes(byte[] bytes)
		{
			if (bytes == null)
			{
				return null;
			}
			return HttpUtility.UrlDecodeToBytes(bytes, 0, (bytes != null) ? bytes.Length : 0);
		}

		/// <summary>Converts a URL-encoded array of bytes into a decoded array of bytes, starting at the specified position in the array and continuing for the specified number of bytes.</summary>
		/// <param name="bytes">The array of bytes to decode. </param>
		/// <param name="offset">The position in the byte array at which to begin decoding. </param>
		/// <param name="count">The number of bytes to decode. </param>
		/// <returns>A decoded array of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="bytes" /> is <see langword="null" />, but <paramref name="count" /> does not equal <see langword="0" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="offset" /> is less than <see langword="0" /> or greater than the length of the <paramref name="bytes" /> array.- or -
		///         <paramref name="count" /> is less than <see langword="0" />, or <paramref name="count" /> + <paramref name="offset" /> is greater than the length of the <paramref name="bytes" /> array.</exception>
		// Token: 0x06000CFC RID: 3324 RVA: 0x000244AE File Offset: 0x000226AE
		public static byte[] UrlDecodeToBytes(byte[] bytes, int offset, int count)
		{
			return HttpEncoder.Current.UrlDecode(bytes, offset, count);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x000244C0 File Offset: 0x000226C0
		internal static string FormatHttpDateTime(DateTime dt)
		{
			if (dt < DateTime.MaxValue.AddDays(-1.0) && dt > DateTime.MinValue.AddDays(1.0))
			{
				dt = dt.ToUniversalTime();
			}
			return dt.ToString("R", DateTimeFormatInfo.InvariantInfo);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00024523 File Offset: 0x00022723
		internal static string FormatHttpDateTimeUtc(DateTime dt)
		{
			return dt.ToString("R", DateTimeFormatInfo.InvariantInfo);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00024538 File Offset: 0x00022738
		internal static string FormatHttpCookieDateTime(DateTime dt)
		{
			if (dt < DateTime.MaxValue.AddDays(-1.0) && dt > DateTime.MinValue.AddDays(1.0))
			{
				dt = dt.ToUniversalTime();
			}
			return dt.ToString("ddd, dd-MMM-yyyy HH':'mm':'ss 'GMT'", DateTimeFormatInfo.InvariantInfo);
		}

		/// <summary>Encodes a string.</summary>
		/// <param name="value">A string to encode.</param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000D00 RID: 3328 RVA: 0x0002459B File Offset: 0x0002279B
		public static string JavaScriptStringEncode(string value)
		{
			return HttpUtility.JavaScriptStringEncode(value, false);
		}

		/// <summary>Encodes a string.</summary>
		/// <param name="value">A string to encode.</param>
		/// <param name="addDoubleQuotes">A value that indicates whether double quotation marks will be included around the encoded string.</param>
		/// <returns>An encoded string.</returns>
		// Token: 0x06000D01 RID: 3329 RVA: 0x000245A4 File Offset: 0x000227A4
		public static string JavaScriptStringEncode(string value, bool addDoubleQuotes)
		{
			string text = HttpEncoder.Current.JavaScriptStringEncode(value);
			if (!addDoubleQuotes)
			{
				return text;
			}
			return "\"" + text + "\"";
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x000245D4 File Offset: 0x000227D4
		internal static bool TryParseCoordinates(string value, out double doubleValue)
		{
			NumberStyles numberStyles = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
			return double.TryParse(value, numberStyles, CultureInfo.InvariantCulture, out doubleValue);
		}
	}
}
