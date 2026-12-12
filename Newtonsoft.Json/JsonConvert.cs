using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Provides methods for converting between .NET types and JSON types.
	/// </summary>
	/// <example>
	///   <code lang="cs" source="..\Src\Newtonsoft.Json.Tests\Documentation\SerializationTests.cs" region="SerializeObject" title="Serializing and Deserializing JSON with JsonConvert" />
	/// </example>
	// Token: 0x0200000F RID: 15
	public static class JsonConvert
	{
		/// <summary>
		/// Gets or sets a function that creates default <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// Default settings are automatically used by serialization methods on <see cref="T:Newtonsoft.Json.JsonConvert" />,
		/// and <see cref="M:Newtonsoft.Json.Linq.JToken.ToObject``1" /> and <see cref="M:Newtonsoft.Json.Linq.JToken.FromObject(System.Object)" /> on <see cref="T:Newtonsoft.Json.Linq.JToken" />.
		/// To serialize without using any default settings create a <see cref="T:Newtonsoft.Json.JsonSerializer" /> with
		/// <see cref="M:Newtonsoft.Json.JsonSerializer.Create" />.
		/// </summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002207 File Offset: 0x00000407
		// (set) Token: 0x06000027 RID: 39 RVA: 0x0000220E File Offset: 0x0000040E
		public static Func<JsonSerializerSettings> DefaultSettings { get; set; }

		/// <summary>
		/// Converts the <see cref="T:System.DateTime" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06000028 RID: 40 RVA: 0x00002216 File Offset: 0x00000416
		public static string ToString(DateTime value)
		{
			return JsonConvert.ToString(value, DateFormatHandling.IsoDateFormat, DateTimeZoneHandling.RoundtripKind);
		}

		/// <summary>
		/// Converts the <see cref="T:System.DateTime" /> to its JSON string representation using the <see cref="T:Newtonsoft.Json.DateFormatHandling" /> specified.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <param name="format">The format the date will be converted to.</param>
		/// <param name="timeZoneHandling">The time zone handling when the date is converted to a string.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06000029 RID: 41 RVA: 0x00002220 File Offset: 0x00000420
		public static string ToString(DateTime value, DateFormatHandling format, DateTimeZoneHandling timeZoneHandling)
		{
			DateTime dateTime = DateTimeUtils.EnsureDateTime(value, timeZoneHandling);
			string text;
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(64))
			{
				stringWriter.Write('"');
				DateTimeUtils.WriteDateTimeString(stringWriter, dateTime, format, null, CultureInfo.InvariantCulture);
				stringWriter.Write('"');
				text = stringWriter.ToString();
			}
			return text;
		}

		/// <summary>
		/// Converts the <see cref="T:System.DateTimeOffset" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.DateTimeOffset" />.</returns>
		// Token: 0x0600002A RID: 42 RVA: 0x00002280 File Offset: 0x00000480
		public static string ToString(DateTimeOffset value)
		{
			return JsonConvert.ToString(value, DateFormatHandling.IsoDateFormat);
		}

		/// <summary>
		/// Converts the <see cref="T:System.DateTimeOffset" /> to its JSON string representation using the <see cref="T:Newtonsoft.Json.DateFormatHandling" /> specified.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <param name="format">The format the date will be converted to.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.DateTimeOffset" />.</returns>
		// Token: 0x0600002B RID: 43 RVA: 0x0000228C File Offset: 0x0000048C
		public static string ToString(DateTimeOffset value, DateFormatHandling format)
		{
			string text;
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(64))
			{
				stringWriter.Write('"');
				DateTimeUtils.WriteDateTimeOffsetString(stringWriter, value, format, null, CultureInfo.InvariantCulture);
				stringWriter.Write('"');
				text = stringWriter.ToString();
			}
			return text;
		}

		/// <summary>
		/// Converts the <see cref="T:System.Boolean" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Boolean" />.</returns>
		// Token: 0x0600002C RID: 44 RVA: 0x000022E4 File Offset: 0x000004E4
		public static string ToString(bool value)
		{
			if (!value)
			{
				return JsonConvert.False;
			}
			return JsonConvert.True;
		}

		/// <summary>
		/// Converts the <see cref="T:System.Char" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Char" />.</returns>
		// Token: 0x0600002D RID: 45 RVA: 0x000022F4 File Offset: 0x000004F4
		public static string ToString(char value)
		{
			return JsonConvert.ToString(char.ToString(value));
		}

		/// <summary>
		/// Converts the <see cref="T:System.Enum" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Enum" />.</returns>
		// Token: 0x0600002E RID: 46 RVA: 0x00002301 File Offset: 0x00000501
		public static string ToString(Enum value)
		{
			return value.ToString("D");
		}

		/// <summary>
		/// Converts the <see cref="T:System.Int32" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Int32" />.</returns>
		// Token: 0x0600002F RID: 47 RVA: 0x0000230E File Offset: 0x0000050E
		public static string ToString(int value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.Int16" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Int16" />.</returns>
		// Token: 0x06000030 RID: 48 RVA: 0x0000231D File Offset: 0x0000051D
		public static string ToString(short value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.UInt16" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.UInt16" />.</returns>
		// Token: 0x06000031 RID: 49 RVA: 0x0000232C File Offset: 0x0000052C
		[CLSCompliant(false)]
		public static string ToString(ushort value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.UInt32" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000032 RID: 50 RVA: 0x0000233B File Offset: 0x0000053B
		[CLSCompliant(false)]
		public static string ToString(uint value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.Int64" />  to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000033 RID: 51 RVA: 0x0000234A File Offset: 0x0000054A
		public static string ToString(long value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002359 File Offset: 0x00000559
		private static string ToStringInternal(BigInteger value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.UInt64" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000035 RID: 53 RVA: 0x00002368 File Offset: 0x00000568
		[CLSCompliant(false)]
		public static string ToString(ulong value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.Single" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Single" />.</returns>
		// Token: 0x06000036 RID: 54 RVA: 0x00002377 File Offset: 0x00000577
		public static string ToString(float value)
		{
			return JsonConvert.EnsureDecimalPlace((double)value, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002391 File Offset: 0x00000591
		internal static string ToString(float value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return JsonConvert.EnsureFloatFormat((double)value, JsonConvert.EnsureDecimalPlace((double)value, value.ToString("R", CultureInfo.InvariantCulture)), floatFormatHandling, quoteChar, nullable);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000023B5 File Offset: 0x000005B5
		private static string EnsureFloatFormat(double value, string text, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			if (floatFormatHandling == FloatFormatHandling.Symbol || (!double.IsInfinity(value) && !double.IsNaN(value)))
			{
				return text;
			}
			if (floatFormatHandling != FloatFormatHandling.DefaultValue)
			{
				return quoteChar.ToString() + text + quoteChar.ToString();
			}
			if (nullable)
			{
				return JsonConvert.Null;
			}
			return "0.0";
		}

		/// <summary>
		/// Converts the <see cref="T:System.Double" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Double" />.</returns>
		// Token: 0x06000039 RID: 57 RVA: 0x000023F5 File Offset: 0x000005F5
		public static string ToString(double value)
		{
			return JsonConvert.EnsureDecimalPlace(value, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000240E File Offset: 0x0000060E
		internal static string ToString(double value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return JsonConvert.EnsureFloatFormat(value, JsonConvert.EnsureDecimalPlace(value, value.ToString("R", CultureInfo.InvariantCulture)), floatFormatHandling, quoteChar, nullable);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002430 File Offset: 0x00000630
		private static string EnsureDecimalPlace(double value, string text)
		{
			if (double.IsNaN(value) || double.IsInfinity(value) || text.IndexOf('.') != -1 || text.IndexOf('E') != -1 || text.IndexOf('e') != -1)
			{
				return text;
			}
			return text + ".0";
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002470 File Offset: 0x00000670
		private static string EnsureDecimalPlace(string text)
		{
			if (text.IndexOf('.') != -1)
			{
				return text;
			}
			return text + ".0";
		}

		/// <summary>
		/// Converts the <see cref="T:System.Byte" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Byte" />.</returns>
		// Token: 0x0600003D RID: 61 RVA: 0x0000248A File Offset: 0x0000068A
		public static string ToString(byte value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.SByte" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.SByte" />.</returns>
		// Token: 0x0600003E RID: 62 RVA: 0x00002499 File Offset: 0x00000699
		[CLSCompliant(false)]
		public static string ToString(sbyte value)
		{
			return value.ToString(null, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the <see cref="T:System.Decimal" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.SByte" />.</returns>
		// Token: 0x0600003F RID: 63 RVA: 0x000024A8 File Offset: 0x000006A8
		public static string ToString(decimal value)
		{
			return JsonConvert.EnsureDecimalPlace(value.ToString(null, CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Converts the <see cref="T:System.Guid" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Guid" />.</returns>
		// Token: 0x06000040 RID: 64 RVA: 0x000024BC File Offset: 0x000006BC
		public static string ToString(Guid value)
		{
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000024C8 File Offset: 0x000006C8
		internal static string ToString(Guid value, char quoteChar)
		{
			string text = value.ToString("D", CultureInfo.InvariantCulture);
			string text2 = quoteChar.ToString(CultureInfo.InvariantCulture);
			return text2 + text + text2;
		}

		/// <summary>
		/// Converts the <see cref="T:System.TimeSpan" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.TimeSpan" />.</returns>
		// Token: 0x06000042 RID: 66 RVA: 0x000024FC File Offset: 0x000006FC
		public static string ToString(TimeSpan value)
		{
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002506 File Offset: 0x00000706
		internal static string ToString(TimeSpan value, char quoteChar)
		{
			return JsonConvert.ToString(value.ToString(), quoteChar);
		}

		/// <summary>
		/// Converts the <see cref="T:System.Uri" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Uri" />.</returns>
		// Token: 0x06000044 RID: 68 RVA: 0x0000251B File Offset: 0x0000071B
		public static string ToString(Uri value)
		{
			if (value == null)
			{
				return JsonConvert.Null;
			}
			return JsonConvert.ToString(value, '"');
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002534 File Offset: 0x00000734
		internal static string ToString(Uri value, char quoteChar)
		{
			return JsonConvert.ToString(value.OriginalString, quoteChar);
		}

		/// <summary>
		/// Converts the <see cref="T:System.String" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.String" />.</returns>
		// Token: 0x06000046 RID: 70 RVA: 0x00002542 File Offset: 0x00000742
		public static string ToString(string value)
		{
			return JsonConvert.ToString(value, '"');
		}

		/// <summary>
		/// Converts the <see cref="T:System.String" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <param name="delimiter">The string delimiter character.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.String" />.</returns>
		// Token: 0x06000047 RID: 71 RVA: 0x0000254C File Offset: 0x0000074C
		public static string ToString(string value, char delimiter)
		{
			return JsonConvert.ToString(value, delimiter, StringEscapeHandling.Default);
		}

		/// <summary>
		/// Converts the <see cref="T:System.String" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <param name="delimiter">The string delimiter character.</param>
		/// <param name="stringEscapeHandling">The string escape handling.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.String" />.</returns>
		// Token: 0x06000048 RID: 72 RVA: 0x00002556 File Offset: 0x00000756
		public static string ToString(string value, char delimiter, StringEscapeHandling stringEscapeHandling)
		{
			if (delimiter != '"' && delimiter != '\'')
			{
				throw new ArgumentException("Delimiter must be a single or double quote.", "delimiter");
			}
			return JavaScriptUtils.ToEscapedJavaScriptString(value, delimiter, true, stringEscapeHandling);
		}

		/// <summary>
		/// Converts the <see cref="T:System.Object" /> to its JSON string representation.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A JSON string representation of the <see cref="T:System.Object" />.</returns>
		// Token: 0x06000049 RID: 73 RVA: 0x0000257C File Offset: 0x0000077C
		public static string ToString(object value)
		{
			if (value == null)
			{
				return JsonConvert.Null;
			}
			switch (ConvertUtils.GetTypeCode(value.GetType()))
			{
			case PrimitiveTypeCode.Char:
				return JsonConvert.ToString((char)value);
			case PrimitiveTypeCode.Boolean:
				return JsonConvert.ToString((bool)value);
			case PrimitiveTypeCode.SByte:
				return JsonConvert.ToString((sbyte)value);
			case PrimitiveTypeCode.Int16:
				return JsonConvert.ToString((short)value);
			case PrimitiveTypeCode.UInt16:
				return JsonConvert.ToString((ushort)value);
			case PrimitiveTypeCode.Int32:
				return JsonConvert.ToString((int)value);
			case PrimitiveTypeCode.Byte:
				return JsonConvert.ToString((byte)value);
			case PrimitiveTypeCode.UInt32:
				return JsonConvert.ToString((uint)value);
			case PrimitiveTypeCode.Int64:
				return JsonConvert.ToString((long)value);
			case PrimitiveTypeCode.UInt64:
				return JsonConvert.ToString((ulong)value);
			case PrimitiveTypeCode.Single:
				return JsonConvert.ToString((float)value);
			case PrimitiveTypeCode.Double:
				return JsonConvert.ToString((double)value);
			case PrimitiveTypeCode.DateTime:
				return JsonConvert.ToString((DateTime)value);
			case PrimitiveTypeCode.DateTimeOffset:
				return JsonConvert.ToString((DateTimeOffset)value);
			case PrimitiveTypeCode.Decimal:
				return JsonConvert.ToString((decimal)value);
			case PrimitiveTypeCode.Guid:
				return JsonConvert.ToString((Guid)value);
			case PrimitiveTypeCode.TimeSpan:
				return JsonConvert.ToString((TimeSpan)value);
			case PrimitiveTypeCode.BigInteger:
				return JsonConvert.ToStringInternal((BigInteger)value);
			case PrimitiveTypeCode.Uri:
				return JsonConvert.ToString((Uri)value);
			case PrimitiveTypeCode.String:
				return JsonConvert.ToString((string)value);
			case PrimitiveTypeCode.DBNull:
				return JsonConvert.Null;
			}
			throw new ArgumentException("Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatWith(CultureInfo.InvariantCulture, value.GetType()));
		}

		/// <summary>
		/// Serializes the specified object to a JSON string.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <returns>A JSON string representation of the object.</returns>
		// Token: 0x0600004A RID: 74 RVA: 0x0000275B File Offset: 0x0000095B
		public static string SerializeObject(object value)
		{
			return JsonConvert.SerializeObject(value, null, null);
		}

		/// <summary>
		/// Serializes the specified object to a JSON string using formatting.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <returns>
		/// A JSON string representation of the object.
		/// </returns>
		// Token: 0x0600004B RID: 75 RVA: 0x00002765 File Offset: 0x00000965
		public static string SerializeObject(object value, Formatting formatting)
		{
			return JsonConvert.SerializeObject(value, formatting, null);
		}

		/// <summary>
		/// Serializes the specified object to a JSON string using a collection of <see cref="T:Newtonsoft.Json.JsonConverter" />.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <param name="converters">A collection of converters used while serializing.</param>
		/// <returns>A JSON string representation of the object.</returns>
		// Token: 0x0600004C RID: 76 RVA: 0x00002770 File Offset: 0x00000970
		public static string SerializeObject(object value, params JsonConverter[] converters)
		{
			object obj;
			if (converters == null || converters.Length == 0)
			{
				obj = null;
			}
			else
			{
				(obj = new JsonSerializerSettings()).Converters = converters;
			}
			JsonSerializerSettings jsonSerializerSettings = obj;
			return JsonConvert.SerializeObject(value, null, jsonSerializerSettings);
		}

		/// <summary>
		/// Serializes the specified object to a JSON string using formatting and a collection of <see cref="T:Newtonsoft.Json.JsonConverter" />.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <param name="converters">A collection of converters used while serializing.</param>
		/// <returns>A JSON string representation of the object.</returns>
		// Token: 0x0600004D RID: 77 RVA: 0x0000279C File Offset: 0x0000099C
		public static string SerializeObject(object value, Formatting formatting, params JsonConverter[] converters)
		{
			object obj;
			if (converters == null || converters.Length == 0)
			{
				obj = null;
			}
			else
			{
				(obj = new JsonSerializerSettings()).Converters = converters;
			}
			JsonSerializerSettings jsonSerializerSettings = obj;
			return JsonConvert.SerializeObject(value, null, formatting, jsonSerializerSettings);
		}

		/// <summary>
		/// Serializes the specified object to a JSON string using <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <param name="settings">The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to serialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.</param>
		/// <returns>
		/// A JSON string representation of the object.
		/// </returns>
		// Token: 0x0600004E RID: 78 RVA: 0x000027C9 File Offset: 0x000009C9
		public static string SerializeObject(object value, JsonSerializerSettings settings)
		{
			return JsonConvert.SerializeObject(value, null, settings);
		}

		/// <summary>
		/// Serializes the specified object to a JSON string using a type, formatting and <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <param name="settings">The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to serialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.</param>
		/// <param name="type">
		/// The type of the value being serialized.
		/// This parameter is used when <see cref="P:Newtonsoft.Json.JsonSerializer.TypeNameHandling" /> is <see cref="F:Newtonsoft.Json.TypeNameHandling.Auto" /> to write out the type name if the type of the value does not match.
		/// Specifying the type is optional.
		/// </param>
		/// <returns>
		/// A JSON string representation of the object.
		/// </returns>
		// Token: 0x0600004F RID: 79 RVA: 0x000027D4 File Offset: 0x000009D4
		public static string SerializeObject(object value, Type type, JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = JsonSerializer.CreateDefault(settings);
			return JsonConvert.SerializeObjectInternal(value, type, jsonSerializer);
		}

		/// <summary>
		/// Serializes the specified object to a JSON string using formatting and <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <param name="settings">The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to serialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.</param>
		/// <returns>
		/// A JSON string representation of the object.
		/// </returns>
		// Token: 0x06000050 RID: 80 RVA: 0x000027F0 File Offset: 0x000009F0
		public static string SerializeObject(object value, Formatting formatting, JsonSerializerSettings settings)
		{
			return JsonConvert.SerializeObject(value, null, formatting, settings);
		}

		/// <summary>
		/// Serializes the specified object to a JSON string using a type, formatting and <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="value">The object to serialize.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <param name="settings">The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to serialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.</param>
		/// <param name="type">
		/// The type of the value being serialized.
		/// This parameter is used when <see cref="P:Newtonsoft.Json.JsonSerializer.TypeNameHandling" /> is <see cref="F:Newtonsoft.Json.TypeNameHandling.Auto" /> to write out the type name if the type of the value does not match.
		/// Specifying the type is optional.
		/// </param>
		/// <returns>
		/// A JSON string representation of the object.
		/// </returns>
		// Token: 0x06000051 RID: 81 RVA: 0x000027FC File Offset: 0x000009FC
		public static string SerializeObject(object value, Type type, Formatting formatting, JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = JsonSerializer.CreateDefault(settings);
			jsonSerializer.Formatting = formatting;
			return JsonConvert.SerializeObjectInternal(value, type, jsonSerializer);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002820 File Offset: 0x00000A20
		private static string SerializeObjectInternal(object value, Type type, JsonSerializer jsonSerializer)
		{
			StringWriter stringWriter = new StringWriter(new StringBuilder(256), CultureInfo.InvariantCulture);
			using (JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter))
			{
				jsonTextWriter.Formatting = jsonSerializer.Formatting;
				jsonSerializer.Serialize(jsonTextWriter, value, type);
			}
			return stringWriter.ToString();
		}

		/// <summary>
		/// Deserializes the JSON to a .NET object.
		/// </summary>
		/// <param name="value">The JSON to deserialize.</param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x06000053 RID: 83 RVA: 0x00002880 File Offset: 0x00000A80
		public static object DeserializeObject(string value)
		{
			return JsonConvert.DeserializeObject(value, null, null);
		}

		/// <summary>
		/// Deserializes the JSON to a .NET object using <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="value">The JSON to deserialize.</param>
		/// <param name="settings">
		/// The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to deserialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.
		/// </param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x06000054 RID: 84 RVA: 0x0000288A File Offset: 0x00000A8A
		public static object DeserializeObject(string value, JsonSerializerSettings settings)
		{
			return JsonConvert.DeserializeObject(value, null, settings);
		}

		/// <summary>
		/// Deserializes the JSON to the specified .NET type.
		/// </summary>
		/// <param name="value">The JSON to deserialize.</param>
		/// <param name="type">The <see cref="T:System.Type" /> of object being deserialized.</param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x06000055 RID: 85 RVA: 0x00002894 File Offset: 0x00000A94
		public static object DeserializeObject(string value, Type type)
		{
			return JsonConvert.DeserializeObject(value, type, null);
		}

		/// <summary>
		/// Deserializes the JSON to the specified .NET type.
		/// </summary>
		/// <typeparam name="T">The type of the object to deserialize to.</typeparam>
		/// <param name="value">The JSON to deserialize.</param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x06000056 RID: 86 RVA: 0x0000289E File Offset: 0x00000A9E
		public static T DeserializeObject<T>(string value)
		{
			return JsonConvert.DeserializeObject<T>(value, null);
		}

		/// <summary>
		/// Deserializes the JSON to the given anonymous type.
		/// </summary>
		/// <typeparam name="T">
		/// The anonymous type to deserialize to. This can't be specified
		/// traditionally and must be inferred from the anonymous type passed
		/// as a parameter.
		/// </typeparam>
		/// <param name="value">The JSON to deserialize.</param>
		/// <param name="anonymousTypeObject">The anonymous type object.</param>
		/// <returns>The deserialized anonymous type from the JSON string.</returns>
		// Token: 0x06000057 RID: 87 RVA: 0x000028A7 File Offset: 0x00000AA7
		public static T DeserializeAnonymousType<T>(string value, T anonymousTypeObject)
		{
			return JsonConvert.DeserializeObject<T>(value);
		}

		/// <summary>
		/// Deserializes the JSON to the given anonymous type using <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <typeparam name="T">
		/// The anonymous type to deserialize to. This can't be specified
		/// traditionally and must be inferred from the anonymous type passed
		/// as a parameter.
		/// </typeparam>
		/// <param name="value">The JSON to deserialize.</param>
		/// <param name="anonymousTypeObject">The anonymous type object.</param>
		/// <param name="settings">
		/// The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to deserialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.
		/// </param>
		/// <returns>The deserialized anonymous type from the JSON string.</returns>
		// Token: 0x06000058 RID: 88 RVA: 0x000028AF File Offset: 0x00000AAF
		public static T DeserializeAnonymousType<T>(string value, T anonymousTypeObject, JsonSerializerSettings settings)
		{
			return JsonConvert.DeserializeObject<T>(value, settings);
		}

		/// <summary>
		/// Deserializes the JSON to the specified .NET type using a collection of <see cref="T:Newtonsoft.Json.JsonConverter" />.
		/// </summary>
		/// <typeparam name="T">The type of the object to deserialize to.</typeparam>
		/// <param name="value">The JSON to deserialize.</param>
		/// <param name="converters">Converters to use while deserializing.</param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x06000059 RID: 89 RVA: 0x000028B8 File Offset: 0x00000AB8
		public static T DeserializeObject<T>(string value, params JsonConverter[] converters)
		{
			return (T)((object)JsonConvert.DeserializeObject(value, typeof(T), converters));
		}

		/// <summary>
		/// Deserializes the JSON to the specified .NET type using <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <typeparam name="T">The type of the object to deserialize to.</typeparam>
		/// <param name="value">The object to deserialize.</param>
		/// <param name="settings">
		/// The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to deserialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.
		/// </param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x0600005A RID: 90 RVA: 0x000028D0 File Offset: 0x00000AD0
		public static T DeserializeObject<T>(string value, JsonSerializerSettings settings)
		{
			return (T)((object)JsonConvert.DeserializeObject(value, typeof(T), settings));
		}

		/// <summary>
		/// Deserializes the JSON to the specified .NET type using a collection of <see cref="T:Newtonsoft.Json.JsonConverter" />.
		/// </summary>
		/// <param name="value">The JSON to deserialize.</param>
		/// <param name="type">The type of the object to deserialize.</param>
		/// <param name="converters">Converters to use while deserializing.</param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x0600005B RID: 91 RVA: 0x000028E8 File Offset: 0x00000AE8
		public static object DeserializeObject(string value, Type type, params JsonConverter[] converters)
		{
			object obj;
			if (converters == null || converters.Length == 0)
			{
				obj = null;
			}
			else
			{
				(obj = new JsonSerializerSettings()).Converters = converters;
			}
			JsonSerializerSettings jsonSerializerSettings = obj;
			return JsonConvert.DeserializeObject(value, type, jsonSerializerSettings);
		}

		/// <summary>
		/// Deserializes the JSON to the specified .NET type using <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="value">The JSON to deserialize.</param>
		/// <param name="type">The type of the object to deserialize to.</param>
		/// <param name="settings">
		/// The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to deserialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.
		/// </param>
		/// <returns>The deserialized object from the JSON string.</returns>
		// Token: 0x0600005C RID: 92 RVA: 0x00002914 File Offset: 0x00000B14
		public static object DeserializeObject(string value, Type type, JsonSerializerSettings settings)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			JsonSerializer jsonSerializer = JsonSerializer.CreateDefault(settings);
			if (!jsonSerializer.IsCheckAdditionalContentSet())
			{
				jsonSerializer.CheckAdditionalContent = true;
			}
			object obj;
			using (JsonTextReader jsonTextReader = new JsonTextReader(new StringReader(value)))
			{
				obj = jsonSerializer.Deserialize(jsonTextReader, type);
			}
			return obj;
		}

		/// <summary>
		/// Populates the object with values from the JSON string.
		/// </summary>
		/// <param name="value">The JSON to populate values from.</param>
		/// <param name="target">The target object to populate values onto.</param>
		// Token: 0x0600005D RID: 93 RVA: 0x00002974 File Offset: 0x00000B74
		public static void PopulateObject(string value, object target)
		{
			JsonConvert.PopulateObject(value, target, null);
		}

		/// <summary>
		/// Populates the object with values from the JSON string using <see cref="T:Newtonsoft.Json.JsonSerializerSettings" />.
		/// </summary>
		/// <param name="value">The JSON to populate values from.</param>
		/// <param name="target">The target object to populate values onto.</param>
		/// <param name="settings">
		/// The <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> used to deserialize the object.
		/// If this is <c>null</c>, default serialization settings will be used.
		/// </param>
		// Token: 0x0600005E RID: 94 RVA: 0x00002980 File Offset: 0x00000B80
		public static void PopulateObject(string value, object target, JsonSerializerSettings settings)
		{
			JsonSerializer jsonSerializer = JsonSerializer.CreateDefault(settings);
			using (JsonReader jsonReader = new JsonTextReader(new StringReader(value)))
			{
				jsonSerializer.Populate(jsonReader, target);
				if (settings != null && settings.CheckAdditionalContent)
				{
					while (jsonReader.Read())
					{
						if (jsonReader.TokenType != JsonToken.Comment)
						{
							throw JsonSerializationException.Create(jsonReader, "Additional text found in JSON string after finishing deserializing object.");
						}
					}
				}
			}
		}

		/// <summary>
		/// Serializes the <see cref="T:System.Xml.XmlNode" /> to a JSON string.
		/// </summary>
		/// <param name="node">The node to serialize.</param>
		/// <returns>A JSON string of the <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x0600005F RID: 95 RVA: 0x000029F0 File Offset: 0x00000BF0
		public static string SerializeXmlNode(XmlNode node)
		{
			return JsonConvert.SerializeXmlNode(node, Formatting.None);
		}

		/// <summary>
		/// Serializes the <see cref="T:System.Xml.XmlNode" /> to a JSON string using formatting.
		/// </summary>
		/// <param name="node">The node to serialize.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <returns>A JSON string of the <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x06000060 RID: 96 RVA: 0x000029FC File Offset: 0x00000BFC
		public static string SerializeXmlNode(XmlNode node, Formatting formatting)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			return JsonConvert.SerializeObject(node, formatting, new JsonConverter[] { xmlNodeConverter });
		}

		/// <summary>
		/// Serializes the <see cref="T:System.Xml.XmlNode" /> to a JSON string using formatting and omits the root object if <paramref name="omitRootObject" /> is <c>true</c>.
		/// </summary>
		/// <param name="node">The node to serialize.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <param name="omitRootObject">Omits writing the root object.</param>
		/// <returns>A JSON string of the <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x06000061 RID: 97 RVA: 0x00002A20 File Offset: 0x00000C20
		public static string SerializeXmlNode(XmlNode node, Formatting formatting, bool omitRootObject)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter
			{
				OmitRootObject = omitRootObject
			};
			return JsonConvert.SerializeObject(node, formatting, new JsonConverter[] { xmlNodeConverter });
		}

		/// <summary>
		/// Deserializes the <see cref="T:System.Xml.XmlNode" /> from a JSON string.
		/// </summary>
		/// <param name="value">The JSON string.</param>
		/// <returns>The deserialized <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x06000062 RID: 98 RVA: 0x00002A4B File Offset: 0x00000C4B
		public static XmlDocument DeserializeXmlNode(string value)
		{
			return JsonConvert.DeserializeXmlNode(value, null);
		}

		/// <summary>
		/// Deserializes the <see cref="T:System.Xml.XmlNode" /> from a JSON string nested in a root element specified by <paramref name="deserializeRootElementName" />.
		/// </summary>
		/// <param name="value">The JSON string.</param>
		/// <param name="deserializeRootElementName">The name of the root element to append when deserializing.</param>
		/// <returns>The deserialized <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x06000063 RID: 99 RVA: 0x00002A54 File Offset: 0x00000C54
		public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName)
		{
			return JsonConvert.DeserializeXmlNode(value, deserializeRootElementName, false);
		}

		/// <summary>
		/// Deserializes the <see cref="T:System.Xml.XmlNode" /> from a JSON string nested in a root element specified by <paramref name="deserializeRootElementName" />
		/// and writes a Json.NET array attribute for collections.
		/// </summary>
		/// <param name="value">The JSON string.</param>
		/// <param name="deserializeRootElementName">The name of the root element to append when deserializing.</param>
		/// <param name="writeArrayAttribute">
		/// A flag to indicate whether to write the Json.NET array attribute.
		/// This attribute helps preserve arrays when converting the written XML back to JSON.
		/// </param>
		/// <returns>The deserialized <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x06000064 RID: 100 RVA: 0x00002A60 File Offset: 0x00000C60
		public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName, bool writeArrayAttribute)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			xmlNodeConverter.DeserializeRootElementName = deserializeRootElementName;
			xmlNodeConverter.WriteArrayAttribute = writeArrayAttribute;
			return (XmlDocument)JsonConvert.DeserializeObject(value, typeof(XmlDocument), new JsonConverter[] { xmlNodeConverter });
		}

		/// <summary>
		/// Serializes the <see cref="T:System.Xml.Linq.XNode" /> to a JSON string.
		/// </summary>
		/// <param name="node">The node to convert to JSON.</param>
		/// <returns>A JSON string of the <see cref="T:System.Xml.Linq.XNode" />.</returns>
		// Token: 0x06000065 RID: 101 RVA: 0x00002AA0 File Offset: 0x00000CA0
		public static string SerializeXNode(XObject node)
		{
			return JsonConvert.SerializeXNode(node, Formatting.None);
		}

		/// <summary>
		/// Serializes the <see cref="T:System.Xml.Linq.XNode" /> to a JSON string using formatting.
		/// </summary>
		/// <param name="node">The node to convert to JSON.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <returns>A JSON string of the <see cref="T:System.Xml.Linq.XNode" />.</returns>
		// Token: 0x06000066 RID: 102 RVA: 0x00002AA9 File Offset: 0x00000CA9
		public static string SerializeXNode(XObject node, Formatting formatting)
		{
			return JsonConvert.SerializeXNode(node, formatting, false);
		}

		/// <summary>
		/// Serializes the <see cref="T:System.Xml.Linq.XNode" /> to a JSON string using formatting and omits the root object if <paramref name="omitRootObject" /> is <c>true</c>.
		/// </summary>
		/// <param name="node">The node to serialize.</param>
		/// <param name="formatting">Indicates how the output should be formatted.</param>
		/// <param name="omitRootObject">Omits writing the root object.</param>
		/// <returns>A JSON string of the <see cref="T:System.Xml.Linq.XNode" />.</returns>
		// Token: 0x06000067 RID: 103 RVA: 0x00002AB4 File Offset: 0x00000CB4
		public static string SerializeXNode(XObject node, Formatting formatting, bool omitRootObject)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter
			{
				OmitRootObject = omitRootObject
			};
			return JsonConvert.SerializeObject(node, formatting, new JsonConverter[] { xmlNodeConverter });
		}

		/// <summary>
		/// Deserializes the <see cref="T:System.Xml.Linq.XNode" /> from a JSON string.
		/// </summary>
		/// <param name="value">The JSON string.</param>
		/// <returns>The deserialized <see cref="T:System.Xml.Linq.XNode" />.</returns>
		// Token: 0x06000068 RID: 104 RVA: 0x00002ADF File Offset: 0x00000CDF
		public static XDocument DeserializeXNode(string value)
		{
			return JsonConvert.DeserializeXNode(value, null);
		}

		/// <summary>
		/// Deserializes the <see cref="T:System.Xml.Linq.XNode" /> from a JSON string nested in a root element specified by <paramref name="deserializeRootElementName" />.
		/// </summary>
		/// <param name="value">The JSON string.</param>
		/// <param name="deserializeRootElementName">The name of the root element to append when deserializing.</param>
		/// <returns>The deserialized <see cref="T:System.Xml.Linq.XNode" />.</returns>
		// Token: 0x06000069 RID: 105 RVA: 0x00002AE8 File Offset: 0x00000CE8
		public static XDocument DeserializeXNode(string value, string deserializeRootElementName)
		{
			return JsonConvert.DeserializeXNode(value, deserializeRootElementName, false);
		}

		/// <summary>
		/// Deserializes the <see cref="T:System.Xml.Linq.XNode" /> from a JSON string nested in a root element specified by <paramref name="deserializeRootElementName" />
		/// and writes a Json.NET array attribute for collections.
		/// </summary>
		/// <param name="value">The JSON string.</param>
		/// <param name="deserializeRootElementName">The name of the root element to append when deserializing.</param>
		/// <param name="writeArrayAttribute">
		/// A flag to indicate whether to write the Json.NET array attribute.
		/// This attribute helps preserve arrays when converting the written XML back to JSON.
		/// </param>
		/// <returns>The deserialized <see cref="T:System.Xml.Linq.XNode" />.</returns>
		// Token: 0x0600006A RID: 106 RVA: 0x00002AF4 File Offset: 0x00000CF4
		public static XDocument DeserializeXNode(string value, string deserializeRootElementName, bool writeArrayAttribute)
		{
			XmlNodeConverter xmlNodeConverter = new XmlNodeConverter();
			xmlNodeConverter.DeserializeRootElementName = deserializeRootElementName;
			xmlNodeConverter.WriteArrayAttribute = writeArrayAttribute;
			return (XDocument)JsonConvert.DeserializeObject(value, typeof(XDocument), new JsonConverter[] { xmlNodeConverter });
		}

		/// <summary>
		/// Represents JavaScript's boolean value <c>true</c> as a string. This field is read-only.
		/// </summary>
		// Token: 0x0400002D RID: 45
		public static readonly string True = "true";

		/// <summary>
		/// Represents JavaScript's boolean value <c>false</c> as a string. This field is read-only.
		/// </summary>
		// Token: 0x0400002E RID: 46
		public static readonly string False = "false";

		/// <summary>
		/// Represents JavaScript's <c>null</c> as a string. This field is read-only.
		/// </summary>
		// Token: 0x0400002F RID: 47
		public static readonly string Null = "null";

		/// <summary>
		/// Represents JavaScript's <c>undefined</c> as a string. This field is read-only.
		/// </summary>
		// Token: 0x04000030 RID: 48
		public static readonly string Undefined = "undefined";

		/// <summary>
		/// Represents JavaScript's positive infinity as a string. This field is read-only.
		/// </summary>
		// Token: 0x04000031 RID: 49
		public static readonly string PositiveInfinity = "Infinity";

		/// <summary>
		/// Represents JavaScript's negative infinity as a string. This field is read-only.
		/// </summary>
		// Token: 0x04000032 RID: 50
		public static readonly string NegativeInfinity = "-Infinity";

		/// <summary>
		/// Represents JavaScript's <c>NaN</c> as a string. This field is read-only.
		/// </summary>
		// Token: 0x04000033 RID: 51
		public static readonly string NaN = "NaN";
	}
}
