using System;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	/// <summary>
	/// Converts an <see cref="T:System.Enum" /> to and from its name string value.
	/// </summary>
	// Token: 0x020000DE RID: 222
	public class StringEnumConverter : JsonConverter
	{
		/// <summary>
		/// Gets or sets a value indicating whether the written enum text should be camel case.
		/// </summary>
		/// <value><c>true</c> if the written enum text will be camel case; otherwise, <c>false</c>.</value>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x0003165F File Offset: 0x0002F85F
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x00031667 File Offset: 0x0002F867
		public bool CamelCaseText { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether integer values are allowed when deserializing.
		/// </summary>
		/// <value><c>true</c> if integers are allowed when deserializing; otherwise, <c>false</c>.</value>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x00031670 File Offset: 0x0002F870
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x00031678 File Offset: 0x0002F878
		public bool AllowIntegerValues { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Converters.StringEnumConverter" /> class.
		/// </summary>
		// Token: 0x06000C30 RID: 3120 RVA: 0x00031681 File Offset: 0x0002F881
		public StringEnumConverter()
		{
			this.AllowIntegerValues = true;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Converters.StringEnumConverter" /> class.
		/// </summary>
		/// <param name="camelCaseText"><c>true</c> if the written enum text will be camel case; otherwise, <c>false</c>.</param>
		// Token: 0x06000C31 RID: 3121 RVA: 0x00031690 File Offset: 0x0002F890
		public StringEnumConverter(bool camelCaseText)
			: this()
		{
			this.CamelCaseText = camelCaseText;
		}

		/// <summary>
		/// Writes the JSON representation of the object.
		/// </summary>
		/// <param name="writer">The <see cref="T:Newtonsoft.Json.JsonWriter" /> to write to.</param>
		/// <param name="value">The value.</param>
		/// <param name="serializer">The calling serializer.</param>
		// Token: 0x06000C32 RID: 3122 RVA: 0x000316A0 File Offset: 0x0002F8A0
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			if (value == null)
			{
				writer.WriteNull();
				return;
			}
			Enum @enum = (Enum)value;
			string text = @enum.ToString("G");
			if (!char.IsNumber(text[0]) && text[0] != '-')
			{
				string text2 = EnumUtils.ToEnumName(@enum.GetType(), text, this.CamelCaseText);
				writer.WriteValue(text2);
				return;
			}
			if (!this.AllowIntegerValues)
			{
				throw JsonSerializationException.Create(null, writer.ContainerPath, "Integer value {0} is not allowed.".FormatWith(CultureInfo.InvariantCulture, text), null);
			}
			writer.WriteValue(value);
		}

		/// <summary>
		/// Reads the JSON representation of the object.
		/// </summary>
		/// <param name="reader">The <see cref="T:Newtonsoft.Json.JsonReader" /> to read from.</param>
		/// <param name="objectType">Type of the object.</param>
		/// <param name="existingValue">The existing value of object being read.</param>
		/// <param name="serializer">The calling serializer.</param>
		/// <returns>The object value.</returns>
		// Token: 0x06000C33 RID: 3123 RVA: 0x0003172C File Offset: 0x0002F92C
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType != JsonToken.Null)
			{
				bool flag = ReflectionUtils.IsNullableType(objectType);
				Type type = (flag ? Nullable.GetUnderlyingType(objectType) : objectType);
				try
				{
					if (reader.TokenType == JsonToken.String)
					{
						return EnumUtils.ParseEnumName(reader.Value.ToString(), flag, !this.AllowIntegerValues, type);
					}
					if (reader.TokenType == JsonToken.Integer)
					{
						if (!this.AllowIntegerValues)
						{
							throw JsonSerializationException.Create(reader, "Integer value {0} is not allowed.".FormatWith(CultureInfo.InvariantCulture, reader.Value));
						}
						return ConvertUtils.ConvertOrCast(reader.Value, CultureInfo.InvariantCulture, type);
					}
				}
				catch (Exception ex)
				{
					throw JsonSerializationException.Create(reader, "Error converting value {0} to type '{1}'.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.FormatValueForPrint(reader.Value), objectType), ex);
				}
				throw JsonSerializationException.Create(reader, "Unexpected token {0} when parsing enum.".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			if (!ReflectionUtils.IsNullableType(objectType))
			{
				throw JsonSerializationException.Create(reader, "Cannot convert null value to {0}.".FormatWith(CultureInfo.InvariantCulture, objectType));
			}
			return null;
		}

		/// <summary>
		/// Determines whether this instance can convert the specified object type.
		/// </summary>
		/// <param name="objectType">Type of the object.</param>
		/// <returns>
		/// <c>true</c> if this instance can convert the specified object type; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000C34 RID: 3124 RVA: 0x0003183C File Offset: 0x0002FA3C
		public override bool CanConvert(Type objectType)
		{
			return (ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType).IsEnum();
		}
	}
}
