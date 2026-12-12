using System;
using System.IO;
using System.Text;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Security.AntiXss
{
	/// <summary>Encodes a string for use in HTML, XML, CSS, and URL strings.</summary>
	// Token: 0x0200061C RID: 1564
	public class AntiXssEncoder : HttpEncoder
	{
		/// <summary>Encodes and outputs the specified string for use in an HTML attribute.</summary>
		/// <param name="value">The string to encode.</param>
		/// <param name="output">The text writer to use to output the string.</param>
		/// <exception cref="T:Microsoft.Security.Application.InvalidUnicodeValueException">
		///         <paramref name="input" /> contains a character that has an invalid Unicode value.</exception>
		/// <exception cref="T:Microsoft.Security.Application.InvalidSurrogatePairException">
		///         <paramref name="input" /> contained a high surrogate code point that was not followed by a low surrogate code point.-or-
		///         <paramref name="input" /> contained a low surrogate code point that was not preceded by a high surrogate code point.</exception>
		// Token: 0x06004E0F RID: 19983 RVA: 0x00110A8D File Offset: 0x0010EC8D
		protected internal override void HtmlAttributeEncode(string value, TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Write(UnicodeCharacterEncoder.HtmlAttributeEncode(value));
		}

		/// <summary>Encodes the specified string for use as text in HTML markup and outputs the string by using the specified text writer.</summary>
		/// <param name="value">The string to encode.</param>
		/// <param name="output">The text writer to use to output the string.</param>
		/// <exception cref="T:Microsoft.Security.Application.InvalidUnicodeValueException">
		///         <paramref name="input" /> contains a character that has an invalid Unicode value.</exception>
		/// <exception cref="T:Microsoft.Security.Application.InvalidSurrogatePairException">
		///         <paramref name="input" /> contained a high surrogate code point that was not followed by a low surrogate code point.-or-
		///         <paramref name="input" /> contained a low surrogate code point that was not preceded by a high surrogate code point.</exception>
		// Token: 0x06004E10 RID: 19984 RVA: 0x00110AA9 File Offset: 0x0010ECA9
		protected internal override void HtmlEncode(string value, TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Write(AntiXssEncoder.HtmlEncode(value, false));
		}

		/// <summary>Encodes the specified byte array for use in a URL, starting at the specified offset in the byte array and encoding the specified number of bytes.</summary>
		/// <param name="bytes">The byte array to encode.</param>
		/// <param name="offset">The index of the first byte to encode.</param>
		/// <param name="count">The number of bytes to encode.</param>
		/// <returns>The encoded byte array.</returns>
		// Token: 0x06004E11 RID: 19985 RVA: 0x00110AC8 File Offset: 0x0010ECC8
		protected internal override byte[] UrlEncode(byte[] bytes, int offset, int count)
		{
			if (!HttpEncoder.ValidateUrlEncodingParameters(bytes, offset, count))
			{
				return null;
			}
			string @string = Encoding.UTF8.GetString(bytes, offset, count);
			string text = AntiXssEncoder.UrlEncode(@string, Encoding.UTF8);
			return Encoding.UTF8.GetBytes(text);
		}

		/// <summary>Encodes path strings for use in a URL.</summary>
		/// <param name="value">The string to encode.</param>
		/// <returns>The URL that contains the encoded path.</returns>
		// Token: 0x06004E12 RID: 19986 RVA: 0x00110B08 File Offset: 0x0010ED08
		protected internal override string UrlPathEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			string text;
			string text2;
			string text3;
			if (!UriUtil.TrySplitUriForPathEncode(value, out text, out text2, out text3, false))
			{
				text = null;
				UriUtil.ExtractQueryAndFragment(value, out text2, out text3);
			}
			return text + HtmlParameterEncoder.UrlPathEncode(text2, Encoding.UTF8) + text3;
		}

		/// <summary>Marks characters from the specified Unicode code charts as safe.</summary>
		/// <param name="lowerCodeCharts">The combination of lower code charts to mark as safe.</param>
		/// <param name="lowerMidCodeCharts">The combination of lower-middle code charts to mark as safe.</param>
		/// <param name="midCodeCharts">The combination of middle code charts to mark as safe.</param>
		/// <param name="upperMidCodeCharts">The combination of upper-middle code charts to mark as safe.</param>
		/// <param name="upperCodeCharts">The combination of upper code charts to mark as safe.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.AntiXss.AntiXssEncoder.MarkAsSafe(System.Web.Security.AntiXss.LowerCodeCharts,System.Web.Security.AntiXss.LowerMidCodeCharts,System.Web.Security.AntiXss.MidCodeCharts,System.Web.Security.AntiXss.UpperMidCodeCharts,System.Web.Security.AntiXss.UpperCodeCharts)" /> method was called outside the <see langword="Application_Start" /> method in the Global.asax file.</exception>
		// Token: 0x06004E13 RID: 19987 RVA: 0x00110B4E File Offset: 0x0010ED4E
		public static void MarkAsSafe(LowerCodeCharts lowerCodeCharts, LowerMidCodeCharts lowerMidCodeCharts, MidCodeCharts midCodeCharts, UpperMidCodeCharts upperMidCodeCharts, UpperCodeCharts upperCodeCharts)
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpApplicationFactory.ThrowIfApplicationOnStartCalled();
			}
			UnicodeCharacterEncoder.MarkAsSafe(lowerCodeCharts, lowerMidCodeCharts, midCodeCharts, upperMidCodeCharts, upperCodeCharts);
		}

		/// <summary>Encodes the specified string for use in cascading style sheets (CSS).</summary>
		/// <param name="input">The string to encode.</param>
		/// <returns>The encoded string.</returns>
		/// <exception cref="T:Microsoft.Security.Application.InvalidUnicodeValueException">
		///         <paramref name="input" /> contains a character that has an invalid Unicode value.</exception>
		/// <exception cref="T:Microsoft.Security.Application.InvalidSurrogatePairException">
		///         <paramref name="input" /> contained a high surrogate code point that was not followed by a low surrogate code point.-or-
		///         <paramref name="input" /> contained a low surrogate code point that was not preceded by a high surrogate code point.</exception>
		// Token: 0x06004E14 RID: 19988 RVA: 0x00110B67 File Offset: 0x0010ED67
		public static string CssEncode(string input)
		{
			return CssEncoder.Encode(input);
		}

		/// <summary>Encodes the specified string for use as text in HTML markup and optionally specifies whether to use HTML 4.0 named entities.</summary>
		/// <param name="input">The string to encode.</param>
		/// <param name="useNamedEntities">
		///       <see langword="true" /> to use HTML 4.0 named entities for certain character encodings; <see langword="false" /> to encode by using only &amp;#DECIMAL; notation.</param>
		/// <returns>The encoded string.</returns>
		/// <exception cref="T:Microsoft.Security.Application.InvalidUnicodeValueException">
		///         <paramref name="input" /> contains a character that has an invalid Unicode value.</exception>
		/// <exception cref="T:Microsoft.Security.Application.InvalidSurrogatePairException">
		///         <paramref name="input" /> contained a high surrogate code point that was not followed by a low surrogate code point.-or-
		///         <paramref name="input" /> contained a low surrogate code point that was not preceded by a high surrogate code point.</exception>
		// Token: 0x06004E15 RID: 19989 RVA: 0x00110B6F File Offset: 0x0010ED6F
		public static string HtmlEncode(string input, bool useNamedEntities)
		{
			return UnicodeCharacterEncoder.HtmlEncode(input, useNamedEntities);
		}

		/// <summary>Encodes the specified string for use in a URL.</summary>
		/// <param name="input">The string to encode.</param>
		/// <returns>The encoded string.</returns>
		// Token: 0x06004E16 RID: 19990 RVA: 0x00110B78 File Offset: 0x0010ED78
		public static string UrlEncode(string input)
		{
			return AntiXssEncoder.UrlEncode(input, Encoding.UTF8);
		}

		/// <summary>Encodes the specified string for use in form submissions whose MIME type is "application/x-www-form-urlencoded".</summary>
		/// <param name="input">The string to encode.</param>
		/// <returns>The encoded string.</returns>
		// Token: 0x06004E17 RID: 19991 RVA: 0x00110B85 File Offset: 0x0010ED85
		public static string HtmlFormUrlEncode(string input)
		{
			return AntiXssEncoder.HtmlFormUrlEncode(input, Encoding.UTF8);
		}

		/// <summary>Encodes the specified string for use in a URL by using the specified code page.</summary>
		/// <param name="input">The string to encode.</param>
		/// <param name="codePage">The code page to use to encode the <paramref name="input" /> string.</param>
		/// <returns>The encoded string.</returns>
		// Token: 0x06004E18 RID: 19992 RVA: 0x00110B92 File Offset: 0x0010ED92
		public static string UrlEncode(string input, int codePage)
		{
			return AntiXssEncoder.UrlEncode(input, Encoding.GetEncoding(codePage));
		}

		/// <summary>Encodes the specified string for use in form submissions whose MIME type is "application/x-www-form-urlencoded" by using the specified code page.</summary>
		/// <param name="input">The string to encode.</param>
		/// <param name="codePage">The code page to use to encode the <paramref name="input" /> string.</param>
		/// <returns>The encoded string.</returns>
		// Token: 0x06004E19 RID: 19993 RVA: 0x00110BA0 File Offset: 0x0010EDA0
		public static string HtmlFormUrlEncode(string input, int codePage)
		{
			return AntiXssEncoder.HtmlFormUrlEncode(input, Encoding.GetEncoding(codePage));
		}

		/// <summary>Encodes the specified string for use in a URL by using the specified character encoding type.</summary>
		/// <param name="input">The string to encode.</param>
		/// <param name="inputEncoding">The input encoding type.</param>
		/// <returns>The encoded string.</returns>
		// Token: 0x06004E1A RID: 19994 RVA: 0x00110BAE File Offset: 0x0010EDAE
		public static string UrlEncode(string input, Encoding inputEncoding)
		{
			if (inputEncoding == null)
			{
				inputEncoding = Encoding.UTF8;
			}
			return HtmlParameterEncoder.QueryStringParameterEncode(input, inputEncoding);
		}

		/// <summary>Encodes the specified string for form submissions whose MIME type is "application/x-www-form-urlencoded" by using the specified character encoding type.</summary>
		/// <param name="input">The string to encode.</param>
		/// <param name="inputEncoding">The input encoding type.</param>
		/// <returns>The encoded string.</returns>
		// Token: 0x06004E1B RID: 19995 RVA: 0x00110BC1 File Offset: 0x0010EDC1
		public static string HtmlFormUrlEncode(string input, Encoding inputEncoding)
		{
			if (inputEncoding == null)
			{
				inputEncoding = Encoding.UTF8;
			}
			return HtmlParameterEncoder.FormStringParameterEncode(input, inputEncoding);
		}

		/// <summary>Encodes the specified string for use in XML attributes.</summary>
		/// <param name="input">The string to encode.</param>
		/// <returns>The encoded string.</returns>
		/// <exception cref="T:Microsoft.Security.Application.InvalidUnicodeValueException">
		///         <paramref name="input" /> contains a character that has an invalid Unicode value.</exception>
		/// <exception cref="T:Microsoft.Security.Application.InvalidSurrogatePairException">
		///         <paramref name="input" /> contained a high surrogate code point that was not followed by a low surrogate code point.-or-
		///         <paramref name="input" /> contained a low surrogate code point that was not preceded by a high surrogate code point.</exception>
		// Token: 0x06004E1C RID: 19996 RVA: 0x00110BD4 File Offset: 0x0010EDD4
		public static string XmlEncode(string input)
		{
			return UnicodeCharacterEncoder.XmlEncode(input);
		}

		/// <summary>Encodes the specified string for use in XML attributes.</summary>
		/// <param name="input">The string to encode.</param>
		/// <returns>The encoded string.</returns>
		/// <exception cref="T:Microsoft.Security.Application.InvalidUnicodeValueException">
		///         <paramref name="input" /> contains a character that has an invalid Unicode value.</exception>
		/// <exception cref="T:Microsoft.Security.Application.InvalidSurrogatePairException">
		///         <paramref name="input" /> contained a high surrogate code point that was not followed by a low surrogate code point.-or-
		///         <paramref name="input" /> contained a low surrogate code point that was not preceded by a high surrogate code point.</exception>
		// Token: 0x06004E1D RID: 19997 RVA: 0x00110BDC File Offset: 0x0010EDDC
		public static string XmlAttributeEncode(string input)
		{
			return UnicodeCharacterEncoder.XmlAttributeEncode(input);
		}
	}
}
