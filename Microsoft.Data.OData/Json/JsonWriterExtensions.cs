using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Extension methods for the JSON writer.
	/// </summary>
	// Token: 0x020001C2 RID: 450
	internal static class JsonWriterExtensions
	{
		/// <summary>
		/// Writes the json object value to the <paramref name="jsonWriter" />.
		/// </summary>
		/// <param name="jsonWriter">The <see cref="T:Microsoft.Data.OData.Json.JsonWriter" /> to write to.</param>
		/// <param name="jsonObjectValue">Writes the given json object value to the underlying json writer.</param>
		/// <param name="injectPropertyAction">Called when the top-level object is started to possibly inject first property into the object.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000DE9 RID: 3561 RVA: 0x00030D90 File Offset: 0x0002EF90
		internal static void WriteJsonObjectValue(this IJsonWriter jsonWriter, IDictionary<string, object> jsonObjectValue, Action<IJsonWriter> injectPropertyAction, ODataVersion odataVersion)
		{
			jsonWriter.StartObjectScope();
			if (injectPropertyAction != null)
			{
				injectPropertyAction(jsonWriter);
			}
			foreach (KeyValuePair<string, object> keyValuePair in jsonObjectValue)
			{
				jsonWriter.WriteName(keyValuePair.Key);
				jsonWriter.WriteJsonValue(keyValuePair.Value, odataVersion);
			}
			jsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Writes a primitive value.
		/// </summary>
		/// <param name="jsonWriter">The <see cref="T:Microsoft.Data.OData.Json.JsonWriter" /> to write to.</param>
		/// <param name="value">The value to write.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000DEA RID: 3562 RVA: 0x00030E04 File Offset: 0x0002F004
		internal static void WritePrimitiveValue(this IJsonWriter jsonWriter, object value, ODataVersion odataVersion)
		{
			switch (PlatformHelper.GetTypeCode(value.GetType()))
			{
			case TypeCode.Boolean:
				jsonWriter.WriteValue((bool)value);
				return;
			case TypeCode.SByte:
				jsonWriter.WriteValue((sbyte)value);
				return;
			case TypeCode.Byte:
				jsonWriter.WriteValue((byte)value);
				return;
			case TypeCode.Int16:
				jsonWriter.WriteValue((short)value);
				return;
			case TypeCode.Int32:
				jsonWriter.WriteValue((int)value);
				return;
			case TypeCode.Int64:
				jsonWriter.WriteValue((long)value);
				return;
			case TypeCode.Single:
				jsonWriter.WriteValue((float)value);
				return;
			case TypeCode.Double:
				jsonWriter.WriteValue((double)value);
				return;
			case TypeCode.Decimal:
				jsonWriter.WriteValue((decimal)value);
				return;
			case TypeCode.DateTime:
				jsonWriter.WriteValue((DateTime)value, odataVersion);
				return;
			case TypeCode.String:
				jsonWriter.WriteValue((string)value);
				return;
			}
			byte[] array = value as byte[];
			if (array != null)
			{
				jsonWriter.WriteValue(Convert.ToBase64String(array));
				return;
			}
			if (value is DateTimeOffset)
			{
				jsonWriter.WriteValue((DateTimeOffset)value, odataVersion);
				return;
			}
			if (value is Guid)
			{
				jsonWriter.WriteValue((Guid)value);
				return;
			}
			if (value is TimeSpan)
			{
				jsonWriter.WriteValue((TimeSpan)value);
				return;
			}
			throw new ODataException(Strings.ODataJsonWriter_UnsupportedValueType(value.GetType().FullName));
		}

		/// <summary>
		/// Writes the json array value.
		/// </summary>
		/// <param name="jsonWriter">The <see cref="T:Microsoft.Data.OData.Json.JsonWriter" /> to write to.</param>
		/// <param name="arrayValue">Writes the json array value to the underlying json writer.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000DEB RID: 3563 RVA: 0x00030F68 File Offset: 0x0002F168
		private static void WriteJsonArrayValue(this IJsonWriter jsonWriter, IEnumerable arrayValue, ODataVersion odataVersion)
		{
			jsonWriter.StartArrayScope();
			foreach (object obj in arrayValue)
			{
				jsonWriter.WriteJsonValue(obj, odataVersion);
			}
			jsonWriter.EndArrayScope();
		}

		/// <summary>
		/// Writes the json value (primitive, IDictionary or IEnumerable) to the underlying json writer.
		/// </summary>
		/// <param name="jsonWriter">The <see cref="T:Microsoft.Data.OData.Json.JsonWriter" /> to write to.</param>
		/// <param name="propertyValue">value to write.</param>
		/// <param name="odataVersion">The OData protocol version to be used for writing payloads.</param>
		// Token: 0x06000DEC RID: 3564 RVA: 0x00030FC4 File Offset: 0x0002F1C4
		private static void WriteJsonValue(this IJsonWriter jsonWriter, object propertyValue, ODataVersion odataVersion)
		{
			if (propertyValue == null)
			{
				jsonWriter.WriteValue(null);
				return;
			}
			if (EdmLibraryExtensions.IsPrimitiveType(propertyValue.GetType()))
			{
				jsonWriter.WritePrimitiveValue(propertyValue, odataVersion);
				return;
			}
			IDictionary<string, object> dictionary = propertyValue as IDictionary<string, object>;
			if (dictionary != null)
			{
				jsonWriter.WriteJsonObjectValue(dictionary, null, odataVersion);
				return;
			}
			IEnumerable enumerable = propertyValue as IEnumerable;
			jsonWriter.WriteJsonArrayValue(enumerable, odataVersion);
		}
	}
}
