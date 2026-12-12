using System;
using System.Collections.Generic;
using System.Linq;
using System.Spatial;
using System.Text;
using System.Xml;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Component for formatting literals for use in URIs, ETags, and skip-tokens.
	/// </summary>
	// Token: 0x02000002 RID: 2
	internal abstract class LiteralFormatter
	{
		/// <summary>
		/// Gets the literal formatter for URL constants.
		/// </summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		internal static LiteralFormatter ForConstants
		{
			get
			{
				return LiteralFormatter.DefaultInstance;
			}
		}

		/// <summary>
		/// Gets the literal formatter for URL constants which does not URL-encode the string.
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020D7 File Offset: 0x000002D7
		internal static LiteralFormatter ForConstantsWithoutEncoding
		{
			get
			{
				return LiteralFormatter.DefaultInstanceWithoutEncoding;
			}
		}

		/// <summary>
		/// Gets the literal formatter for keys.
		/// </summary>
		/// <param name="keysAsSegment">if set to <c>true</c> then the key is going to be written as a segment, rather than in parentheses.</param>
		/// <returns>The literal formatter for keys.</returns>
		// Token: 0x06000003 RID: 3 RVA: 0x000020DE File Offset: 0x000002DE
		internal static LiteralFormatter ForKeys(bool keysAsSegment)
		{
			if (!keysAsSegment)
			{
				return LiteralFormatter.DefaultInstance;
			}
			return LiteralFormatter.KeyAsSegmentInstance;
		}

		/// <summary>Converts the specified value to an encoded, serializable string for URI key.</summary>
		/// <param name="value">Non-null value to convert.</param>
		/// <returns>value converted to a serializable string for URI key.</returns>
		// Token: 0x06000004 RID: 4
		internal abstract string Format(object value);

		/// <summary>
		/// Escapes the result accoridng to URI escaping rules.
		/// </summary>
		/// <param name="result">The result to escape.</param>
		/// <returns>The escaped string.</returns>
		// Token: 0x06000005 RID: 5 RVA: 0x000020EE File Offset: 0x000002EE
		protected virtual string EscapeResultForUri(string result)
		{
			return Uri.EscapeDataString(result);
		}

		/// <summary>Converts the given byte[] into string.</summary>
		/// <param name="byteArray">byte[] that needs to be converted.</param>
		/// <returns>String containing hex values representing the byte[].</returns>
		// Token: 0x06000006 RID: 6 RVA: 0x000020F8 File Offset: 0x000002F8
		private static string ConvertByteArrayToKeyString(byte[] byteArray)
		{
			StringBuilder stringBuilder = new StringBuilder(3 + byteArray.Length * 2);
			foreach (byte b in byteArray)
			{
				stringBuilder.Append("0123456789ABCDEF"[b >> 4]);
				stringBuilder.Append("0123456789ABCDEF"[(int)(b & 15)]);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Formats the literal without a type prefix, quotes, or escaping.
		/// </summary>
		/// <param name="value">The non-null value to format.</param>
		/// <returns>The formatted literal, without type marker or quotes.</returns>
		// Token: 0x06000007 RID: 7 RVA: 0x00002158 File Offset: 0x00000358
		private static string FormatRawLiteral(object value)
		{
			string text = value as string;
			if (text != null)
			{
				return text;
			}
			if (value is bool)
			{
				return XmlConvert.ToString((bool)value);
			}
			if (value is byte)
			{
				return XmlConvert.ToString((byte)value);
			}
			if (value is DateTime)
			{
				return XmlConvert.ToString((DateTime)value, XmlDateTimeSerializationMode.RoundtripKind);
			}
			if (value is decimal)
			{
				return XmlConvert.ToString((decimal)value);
			}
			if (value is double)
			{
				string text2 = XmlConvert.ToString((double)value);
				return LiteralFormatter.SharedUtils.AppendDecimalMarkerToDouble(text2);
			}
			if (value is Guid)
			{
				return value.ToString();
			}
			if (value is short)
			{
				return XmlConvert.ToString((short)value);
			}
			if (value is int)
			{
				return XmlConvert.ToString((int)value);
			}
			if (value is long)
			{
				return XmlConvert.ToString((long)value);
			}
			if (value is sbyte)
			{
				return XmlConvert.ToString((sbyte)value);
			}
			if (value is float)
			{
				return XmlConvert.ToString((float)value);
			}
			byte[] array = value as byte[];
			if (array != null)
			{
				return LiteralFormatter.ConvertByteArrayToKeyString(array);
			}
			if (value is DateTimeOffset)
			{
				return XmlConvert.ToString((DateTimeOffset)value);
			}
			if (value is TimeSpan)
			{
				return XmlConvert.ToString((TimeSpan)value);
			}
			Geography geography = value as Geography;
			if (geography != null)
			{
				return WellKnownTextSqlFormatter.Create(true).Write(geography);
			}
			Geometry geometry = value as Geometry;
			if (geometry != null)
			{
				return WellKnownTextSqlFormatter.Create(true).Write(geometry);
			}
			throw LiteralFormatter.SharedUtils.CreateExceptionForUnconvertableType(value);
		}

		/// <summary>
		/// Formats the literal without a type prefix or quotes, but does escape it.
		/// </summary>
		/// <param name="value">The non-null value to format.</param>
		/// <returns>The formatted literal, without type marker or quotes.</returns>
		// Token: 0x06000008 RID: 8 RVA: 0x000022C4 File Offset: 0x000004C4
		private string FormatAndEscapeLiteral(object value)
		{
			string text = LiteralFormatter.FormatRawLiteral(value);
			if (value is string)
			{
				text = text.Replace("'", "''");
			}
			return this.EscapeResultForUri(text);
		}

		/// <summary>Constant table of nibble-to-hex convertion values.</summary>
		// Token: 0x04000001 RID: 1
		private const string HexValues = "0123456789ABCDEF";

		/// <summary>Default singleton instance for parenthetical keys, etags, or skiptokens.</summary>
		// Token: 0x04000002 RID: 2
		private static readonly LiteralFormatter DefaultInstance = new LiteralFormatter.DefaultLiteralFormatter();

		/// <summary>Default singleton instance which does not URL-encode the resulting string.</summary>
		// Token: 0x04000003 RID: 3
		private static readonly LiteralFormatter DefaultInstanceWithoutEncoding = new LiteralFormatter.DefaultLiteralFormatter(true);

		/// <summary>Default singleton instance for keys formatted as segments.</summary>
		// Token: 0x04000004 RID: 4
		private static readonly LiteralFormatter KeyAsSegmentInstance = new LiteralFormatter.KeysAsSegmentsLiteralFormatter();

		/// <summary>
		/// Helper utilities that capture any deltas between ODL, the WCF DS Client, and the WCF DS Server.
		/// </summary>
		// Token: 0x02000003 RID: 3
		private static class SharedUtils
		{
			/// <summary>
			/// Creates a new exception instance to be thrown if the value is not a type that can be formatted as a literal.
			/// DEVNOTE: Will return a different exception depending on whether this is ODataLib, the WCF DS Server, or the WCF DS client.
			/// </summary>
			/// <param name="value">The literal value that could not be converted.</param>
			/// <returns>The exception that should be thrown.</returns>
			// Token: 0x0600000B RID: 11 RVA: 0x00002321 File Offset: 0x00000521
			internal static InvalidOperationException CreateExceptionForUnconvertableType(object value)
			{
				return new ODataException(Strings.ODataUriUtils_ConvertToUriLiteralUnsupportedType(value.GetType().ToString()));
			}

			/// <summary>
			/// Tries to convert the given value to one of the standard recognized types. Used specifically for handling XML and binary types.
			/// </summary>
			/// <param name="value">The original value.</param>
			/// <param name="converted">The value converted to one of the standard types.</param>
			/// <returns>Whether or not the value was converted.</returns>
			// Token: 0x0600000C RID: 12 RVA: 0x00002338 File Offset: 0x00000538
			internal static bool TryConvertToStandardType(object value, out object converted)
			{
				byte[] array;
				if (LiteralFormatter.SharedUtils.TryGetByteArrayFromBinary(value, out array))
				{
					converted = array;
					return true;
				}
				converted = null;
				return false;
			}

			/// <summary>
			/// Appends the decimal marker to string form of double value if necessary.
			/// DEVNOTE: Only used by the client and ODL, for legacy/back-compat reasons.
			/// </summary>
			/// <param name="input">Input string.</param>
			/// <returns>String with decimal marker optionally added.</returns>
			// Token: 0x0600000D RID: 13 RVA: 0x00002358 File Offset: 0x00000558
			internal static string AppendDecimalMarkerToDouble(string input)
			{
				IEnumerable<char> enumerable = input.ToCharArray();
				if (input[0] == '-')
				{
					enumerable = enumerable.Skip<char>(1);
				}
				if (enumerable.All<char>(new Func<char, bool>(char.IsDigit)))
				{
					return input + ".0";
				}
				return input;
			}

			/// <summary>
			/// Returns whether a 'd' literal suffix to a double value based on its value.
			/// DEVNOTE: The WCF DS client never added the 'd', but WCF DS Server and ODL do.
			/// </summary>
			/// <param name="value">The value itself.</param>
			/// <returns>Whether or not to append the 'd' suffix.</returns>
			// Token: 0x0600000E RID: 14 RVA: 0x000023A0 File Offset: 0x000005A0
			internal static bool ShouldAppendLiteralSuffixToDouble(double value)
			{
				return !double.IsInfinity(value) && !double.IsNaN(value);
			}

			/// <summary>
			/// Tries to convert an instance of System.Data.Linq.Binary to a byte array.
			/// </summary>
			/// <param name="value">The original value which might be an instance of System.Data.Linq.Binary.</param>
			/// <param name="array">The converted byte array, if it was converted.</param>
			/// <returns>Whether or not the value was converted.</returns>
			// Token: 0x0600000F RID: 15 RVA: 0x000023B5 File Offset: 0x000005B5
			private static bool TryGetByteArrayFromBinary(object value, out byte[] array)
			{
				array = null;
				return false;
			}
		}

		/// <summary>
		/// Default literal formatter implementation.
		/// </summary>
		// Token: 0x02000004 RID: 4
		private sealed class DefaultLiteralFormatter : LiteralFormatter
		{
			/// <summary>
			/// Creates a new instance of <see cref="T:Microsoft.Data.OData.Evaluation.LiteralFormatter.DefaultLiteralFormatter" />.
			/// </summary>
			// Token: 0x06000010 RID: 16 RVA: 0x000023BB File Offset: 0x000005BB
			internal DefaultLiteralFormatter()
				: this(false)
			{
			}

			/// <summary>
			/// Creates a new instance of <see cref="T:Microsoft.Data.OData.Evaluation.LiteralFormatter.DefaultLiteralFormatter" />.
			/// </summary>
			/// <param name="disableUrlEncoding">If true, literals will not be URL encoded.</param>
			// Token: 0x06000011 RID: 17 RVA: 0x000023C4 File Offset: 0x000005C4
			internal DefaultLiteralFormatter(bool disableUrlEncoding)
			{
				this.disableUrlEncoding = disableUrlEncoding;
			}

			/// <summary>Converts the specified value to an encoded, serializable string for URI key.</summary>
			/// <param name="value">Non-null value to convert.</param>
			/// <returns>value converted to a serializable string for URI key.</returns>
			// Token: 0x06000012 RID: 18 RVA: 0x000023D4 File Offset: 0x000005D4
			internal override string Format(object value)
			{
				object obj;
				if (LiteralFormatter.SharedUtils.TryConvertToStandardType(value, out obj))
				{
					value = obj;
				}
				return this.FormatLiteralWithTypePrefix(value);
			}

			/// <summary>
			/// Escapes the result accoridng to URI escaping rules.
			/// </summary>
			/// <param name="result">The result to escape.</param>
			/// <returns>The escaped string.</returns>
			// Token: 0x06000013 RID: 19 RVA: 0x000023F5 File Offset: 0x000005F5
			protected override string EscapeResultForUri(string result)
			{
				if (!this.disableUrlEncoding)
				{
					result = base.EscapeResultForUri(result);
				}
				return result;
			}

			/// <summary>
			/// Formats the literal with a type prefix and quotes (if the type requires it).
			/// </summary>
			/// <param name="value">The value to format.</param>
			/// <returns>The formatted literal, with type marker if needed.</returns>
			// Token: 0x06000014 RID: 20 RVA: 0x0000240C File Offset: 0x0000060C
			private string FormatLiteralWithTypePrefix(object value)
			{
				string text = base.FormatAndEscapeLiteral(value);
				if (value is byte[])
				{
					return "X'" + text + "'";
				}
				if (value is DateTime)
				{
					return "datetime'" + text + "'";
				}
				if (value is DateTimeOffset)
				{
					return "datetimeoffset'" + text + "'";
				}
				if (value is decimal)
				{
					return text + "M";
				}
				if (value is Guid)
				{
					return "guid'" + text + "'";
				}
				if (value is long)
				{
					return text + "L";
				}
				if (value is float)
				{
					return text + "f";
				}
				if (value is double)
				{
					if (LiteralFormatter.SharedUtils.ShouldAppendLiteralSuffixToDouble((double)value))
					{
						return text + "D";
					}
					return text;
				}
				else
				{
					if (value is Geography)
					{
						return "geography'" + text + "'";
					}
					if (value is Geometry)
					{
						return "geometry'" + text + "'";
					}
					if (value is TimeSpan)
					{
						return "time'" + text + "'";
					}
					if (value is string)
					{
						return "'" + text + "'";
					}
					return text;
				}
			}

			/// <summary>If true, literals will not be URL encoded.</summary>
			// Token: 0x04000005 RID: 5
			private readonly bool disableUrlEncoding;
		}

		/// <summary>
		/// Literal formatter for keys which are written as URI segments. 
		/// Very similar to the default, but it never puts the type markers or single quotes around the value.
		/// </summary>
		// Token: 0x02000005 RID: 5
		private sealed class KeysAsSegmentsLiteralFormatter : LiteralFormatter
		{
			/// <summary>
			/// Creates a new instance of <see cref="T:Microsoft.Data.OData.Evaluation.LiteralFormatter.KeysAsSegmentsLiteralFormatter" />.
			/// </summary>
			// Token: 0x06000015 RID: 21 RVA: 0x00002549 File Offset: 0x00000749
			internal KeysAsSegmentsLiteralFormatter()
			{
			}

			/// <summary>Converts the specified value to an encoded, serializable string for URI key.</summary>
			/// <param name="value">Non-null value to convert.</param>
			/// <returns>value converted to a serializable string for URI key.</returns>
			// Token: 0x06000016 RID: 22 RVA: 0x00002554 File Offset: 0x00000754
			internal override string Format(object value)
			{
				object obj;
				if (LiteralFormatter.SharedUtils.TryConvertToStandardType(value, out obj))
				{
					value = obj;
				}
				string text = value as string;
				if (text != null)
				{
					value = LiteralFormatter.KeysAsSegmentsLiteralFormatter.EscapeLeadingDollarSign(text);
				}
				return base.FormatAndEscapeLiteral(value);
			}

			/// <summary>
			/// If the string starts with a '$', prepends another '$' to escape it.
			/// </summary>
			/// <param name="stringValue">The string value.</param>
			/// <returns>The string value with a leading '$' escaped, if one was present.</returns>
			// Token: 0x06000017 RID: 23 RVA: 0x00002587 File Offset: 0x00000787
			private static string EscapeLeadingDollarSign(string stringValue)
			{
				if (stringValue.Length > 0 && stringValue[0] == '$')
				{
					stringValue = '$' + stringValue;
				}
				return stringValue;
			}
		}
	}
}
