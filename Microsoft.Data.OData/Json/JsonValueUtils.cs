using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Provides helper method for converting data values to and from the OData JSON format.
	/// </summary>
	// Token: 0x020002AA RID: 682
	internal static class JsonValueUtils
	{
		/// <summary>
		/// Write a boolean value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">The boolean value to write.</param>
		// Token: 0x060016F6 RID: 5878 RVA: 0x0005376B File Offset: 0x0005196B
		internal static void WriteValue(TextWriter writer, bool value)
		{
			writer.Write(value ? "true" : "false");
		}

		/// <summary>
		/// Write an integer value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Integer value to be written.</param>
		// Token: 0x060016F7 RID: 5879 RVA: 0x00053782 File Offset: 0x00051982
		internal static void WriteValue(TextWriter writer, int value)
		{
			writer.Write(value.ToString(CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Write a float value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Float value to be written.</param>
		// Token: 0x060016F8 RID: 5880 RVA: 0x00053796 File Offset: 0x00051996
		internal static void WriteValue(TextWriter writer, float value)
		{
			if (float.IsInfinity(value) || float.IsNaN(value))
			{
				JsonValueUtils.WriteQuoted(writer, value.ToString(null, CultureInfo.InvariantCulture));
				return;
			}
			writer.Write(XmlConvert.ToString(value));
		}

		/// <summary>
		/// Write a short value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Short value to be written.</param>
		// Token: 0x060016F9 RID: 5881 RVA: 0x000537C8 File Offset: 0x000519C8
		internal static void WriteValue(TextWriter writer, short value)
		{
			writer.Write(value.ToString(CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Write a long value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Long value to be written.</param>
		// Token: 0x060016FA RID: 5882 RVA: 0x000537DC File Offset: 0x000519DC
		internal static void WriteValue(TextWriter writer, long value)
		{
			JsonValueUtils.WriteQuoted(writer, value.ToString(CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Write a double value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Double value to be written.</param>
		/// <param name="mustIncludeDecimalPoint">If true, all double values will be written so that they either have an 'E' for scientific notation or contain a decimal point.</param>
		// Token: 0x060016FB RID: 5883 RVA: 0x000537F0 File Offset: 0x000519F0
		internal static void WriteValue(TextWriter writer, double value, bool mustIncludeDecimalPoint)
		{
			if (JsonSharedUtils.IsDoubleValueSerializedAsString(value))
			{
				JsonValueUtils.WriteQuoted(writer, value.ToString(null, CultureInfo.InvariantCulture));
				return;
			}
			string text = XmlConvert.ToString(value);
			writer.Write(text);
			if (mustIncludeDecimalPoint && text.IndexOfAny(JsonValueUtils.DoubleIndicatingCharacters) < 0)
			{
				writer.Write(".0");
			}
		}

		/// <summary>
		/// Write a Guid value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Guid value to be written.</param>
		// Token: 0x060016FC RID: 5884 RVA: 0x00053843 File Offset: 0x00051A43
		internal static void WriteValue(TextWriter writer, Guid value)
		{
			JsonValueUtils.WriteQuoted(writer, value.ToString());
		}

		/// <summary>
		/// Write a decimal value
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Decimal value to be written.</param>
		// Token: 0x060016FD RID: 5885 RVA: 0x00053858 File Offset: 0x00051A58
		internal static void WriteValue(TextWriter writer, decimal value)
		{
			JsonValueUtils.WriteQuoted(writer, value.ToString(CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Write a DateTime value
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">DateTime value to be written.</param>
		/// <param name="dateTimeFormat">The format to write out the DateTime value in.</param>
		// Token: 0x060016FE RID: 5886 RVA: 0x0005386C File Offset: 0x00051A6C
		internal static void WriteValue(TextWriter writer, DateTime value, ODataJsonDateTimeFormat dateTimeFormat)
		{
			switch (dateTimeFormat)
			{
			case ODataJsonDateTimeFormat.ODataDateTime:
			{
				value = JsonValueUtils.GetUniversalDate(value);
				string text = string.Format(CultureInfo.InvariantCulture, "\\/Date({0})\\/", new object[] { JsonValueUtils.DateTimeTicksToJsonTicks(value.Ticks) });
				JsonValueUtils.WriteQuoted(writer, text);
				return;
			}
			case ODataJsonDateTimeFormat.ISO8601DateTime:
			{
				string text2 = PlatformHelper.ConvertDateTimeToString(value);
				JsonValueUtils.WriteQuoted(writer, text2);
				return;
			}
			default:
				return;
			}
		}

		/// <summary>
		/// Write a DateTimeOffset value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">DateTimeOffset value to be written.</param>
		/// <param name="dateTimeFormat">The format to write out the DateTime value in.</param>
		// Token: 0x060016FF RID: 5887 RVA: 0x000538D4 File Offset: 0x00051AD4
		internal static void WriteValue(TextWriter writer, DateTimeOffset value, ODataJsonDateTimeFormat dateTimeFormat)
		{
			int num = (int)value.Offset.TotalMinutes;
			switch (dateTimeFormat)
			{
			case ODataJsonDateTimeFormat.ODataDateTime:
			{
				string text = string.Format(CultureInfo.InvariantCulture, "\\/Date({0}{1}{2:D4})\\/", new object[]
				{
					JsonValueUtils.DateTimeTicksToJsonTicks(value.Ticks),
					(num >= 0) ? "+" : string.Empty,
					num
				});
				JsonValueUtils.WriteQuoted(writer, text);
				return;
			}
			case ODataJsonDateTimeFormat.ISO8601DateTime:
			{
				string text2 = XmlConvert.ToString(value);
				JsonValueUtils.WriteQuoted(writer, text2);
				return;
			}
			default:
				return;
			}
		}

		/// <summary>
		/// Write a TimeSpan value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">TimeSpan value to be written.</param>
		// Token: 0x06001700 RID: 5888 RVA: 0x00053968 File Offset: 0x00051B68
		internal static void WriteValue(TextWriter writer, TimeSpan value)
		{
			JsonValueUtils.WriteQuoted(writer, XmlConvert.ToString(value));
		}

		/// <summary>
		/// Write a byte value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">Byte value to be written.</param>
		// Token: 0x06001701 RID: 5889 RVA: 0x00053976 File Offset: 0x00051B76
		internal static void WriteValue(TextWriter writer, byte value)
		{
			writer.Write(value.ToString(CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Write an sbyte value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">SByte value to be written.</param>
		// Token: 0x06001702 RID: 5890 RVA: 0x0005398A File Offset: 0x00051B8A
		internal static void WriteValue(TextWriter writer, sbyte value)
		{
			writer.Write(value.ToString(CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Write a string value.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="value">String value to be written.</param>
		// Token: 0x06001703 RID: 5891 RVA: 0x0005399E File Offset: 0x00051B9E
		internal static void WriteValue(TextWriter writer, string value)
		{
			if (value == null)
			{
				writer.Write("null");
				return;
			}
			JsonValueUtils.WriteEscapedJsonString(writer, value);
		}

		/// <summary>
		/// Returns the string value with special characters escaped.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="inputString">Input string value.</param>
		// Token: 0x06001704 RID: 5892 RVA: 0x000539B8 File Offset: 0x00051BB8
		internal static void WriteEscapedJsonString(TextWriter writer, string inputString)
		{
			writer.Write('"');
			int num = 0;
			int length = inputString.Length;
			int i = 0;
			int num2;
			while (i < length)
			{
				char c = inputString[i];
				char c2 = c;
				string text;
				switch (c2)
				{
				case '\b':
					text = "\\b";
					goto IL_00A9;
				case '\t':
					text = "\\t";
					goto IL_00A9;
				case '\n':
					text = "\\n";
					goto IL_00A9;
				case '\v':
					goto IL_0093;
				case '\f':
					text = "\\f";
					goto IL_00A9;
				case '\r':
					text = "\\r";
					goto IL_00A9;
				default:
					if (c2 == '"')
					{
						text = "\\\"";
						goto IL_00A9;
					}
					if (c2 != '\\')
					{
						goto IL_0093;
					}
					text = "\\\\";
					goto IL_00A9;
				}
				IL_00CB:
				i++;
				continue;
				IL_0093:
				if (c >= ' ' && c <= '\u007f')
				{
					goto IL_00CB;
				}
				text = JsonValueUtils.SpecialCharToEscapedStringMap[(int)c];
				IL_00A9:
				num2 = i - num;
				if (num2 > 0)
				{
					writer.Write(inputString.Substring(num, num2));
				}
				writer.Write(text);
				num = i + 1;
				goto IL_00CB;
			}
			num2 = length - num;
			if (num2 > 0)
			{
				writer.Write(inputString.Substring(num, num2));
			}
			writer.Write('"');
		}

		/// <summary>
		/// Converts the number of ticks from the JSON date time format to the one used in .NET DateTime or DateTimeOffset structure.
		/// </summary>
		/// <param name="ticks">The ticks to from the JSON date time format.</param>
		/// <returns>The ticks to use in the .NET DateTime of DateTimeOffset structure.</returns>
		// Token: 0x06001705 RID: 5893 RVA: 0x00053AB9 File Offset: 0x00051CB9
		internal static long JsonTicksToDateTimeTicks(long ticks)
		{
			return ticks * 10000L + JsonValueUtils.JsonDateTimeMinTimeTicks;
		}

		/// <summary>
		/// Write the string value with quotes.
		/// </summary>
		/// <param name="writer">The text writer to write the output to.</param>
		/// <param name="text">String value to be written.</param>
		// Token: 0x06001706 RID: 5894 RVA: 0x00053AC9 File Offset: 0x00051CC9
		private static void WriteQuoted(TextWriter writer, string text)
		{
			writer.Write('"');
			writer.Write(text);
			writer.Write('"');
		}

		/// <summary>
		/// Converts the number of ticks from the .NET DateTime or DateTimeOffset structure to the ticks use in the JSON date time format.
		/// </summary>
		/// <param name="ticks">The ticks from the .NET DateTime of DateTimeOffset structure.</param>
		/// <returns>The ticks to use in the JSON date time format.</returns>
		// Token: 0x06001707 RID: 5895 RVA: 0x00053AE2 File Offset: 0x00051CE2
		private static long DateTimeTicksToJsonTicks(long ticks)
		{
			return (ticks - JsonValueUtils.JsonDateTimeMinTimeTicks) / 10000L;
		}

		/// <summary>
		/// Converts a given date time to its universal date time equivalent.
		/// </summary>
		/// <param name="value">The date time to convert to UTC</param>
		/// <returns>universal date time equivalent of the value.</returns>
		// Token: 0x06001708 RID: 5896 RVA: 0x00053AF4 File Offset: 0x00051CF4
		private static DateTime GetUniversalDate(DateTime value)
		{
			switch (value.Kind)
			{
			case DateTimeKind.Unspecified:
				value = new DateTime(value.Ticks, DateTimeKind.Utc);
				break;
			case DateTimeKind.Local:
				value = value.ToUniversalTime();
				break;
			}
			return value;
		}

		/// <summary>
		/// Creates the special character to escaped string map.
		/// </summary>
		/// <returns>The map of special characters to the corresponding escaped strings.</returns>
		// Token: 0x06001709 RID: 5897 RVA: 0x00053B38 File Offset: 0x00051D38
		private static string[] CreateSpecialCharToEscapedStringMap()
		{
			string[] array = new string[65536];
			for (int i = 0; i <= 65535; i++)
			{
				array[i] = string.Format(CultureInfo.InvariantCulture, "\\u{0:x4}", new object[] { i });
			}
			return array;
		}

		/// <summary>
		/// Const tick value for caculating tick values.
		/// </summary>
		// Token: 0x0400097D RID: 2429
		private static readonly long JsonDateTimeMinTimeTicks = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;

		/// <summary>
		/// Characters which, if found inside a number, indicate that the number is a double when no other type information is available.
		/// </summary>
		// Token: 0x0400097E RID: 2430
		private static readonly char[] DoubleIndicatingCharacters = new char[] { '.', 'e', 'E' };

		/// <summary>
		/// Map of special characters to strings.
		/// </summary>
		// Token: 0x0400097F RID: 2431
		private static readonly string[] SpecialCharToEscapedStringMap = JsonValueUtils.CreateSpecialCharToEscapedStringMap();
	}
}
