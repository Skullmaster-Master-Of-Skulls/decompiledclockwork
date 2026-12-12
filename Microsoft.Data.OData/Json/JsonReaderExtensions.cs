using System;
using System.Diagnostics;
using System.Text;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Extension methods for the JSON reader.
	/// </summary>
	// Token: 0x0200024A RID: 586
	internal static class JsonReaderExtensions
	{
		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is a StartObject node.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		// Token: 0x060012C9 RID: 4809 RVA: 0x00046D8A File Offset: 0x00044F8A
		internal static void ReadStartObject(this JsonReader jsonReader)
		{
			jsonReader.ReadNext(JsonNodeType.StartObject);
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is an EndObject node.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		// Token: 0x060012CA RID: 4810 RVA: 0x00046D93 File Offset: 0x00044F93
		internal static void ReadEndObject(this JsonReader jsonReader)
		{
			jsonReader.ReadNext(JsonNodeType.EndObject);
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is an StartArray node.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		// Token: 0x060012CB RID: 4811 RVA: 0x00046D9C File Offset: 0x00044F9C
		internal static void ReadStartArray(this JsonReader jsonReader)
		{
			jsonReader.ReadNext(JsonNodeType.StartArray);
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is an EndArray node.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		// Token: 0x060012CC RID: 4812 RVA: 0x00046DA5 File Offset: 0x00044FA5
		internal static void ReadEndArray(this JsonReader jsonReader)
		{
			jsonReader.ReadNext(JsonNodeType.EndArray);
		}

		/// <summary>
		/// Verifies that the current node is a property node and returns the property name.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <returns>The property name of the current property node.</returns>
		// Token: 0x060012CD RID: 4813 RVA: 0x00046DAE File Offset: 0x00044FAE
		internal static string GetPropertyName(this JsonReader jsonReader)
		{
			return (string)jsonReader.Value;
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" />, verifies that it is a Property node and returns the property name.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <returns>The property name of the property node read.</returns>
		// Token: 0x060012CE RID: 4814 RVA: 0x00046DBC File Offset: 0x00044FBC
		internal static string ReadPropertyName(this JsonReader jsonReader)
		{
			jsonReader.ValidateNodeType(JsonNodeType.Property);
			string propertyName = jsonReader.GetPropertyName();
			jsonReader.ReadNext();
			return propertyName;
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is a PrimitiveValue node.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <returns>The primitive value read from the reader.</returns>
		// Token: 0x060012CF RID: 4815 RVA: 0x00046DE0 File Offset: 0x00044FE0
		internal static object ReadPrimitiveValue(this JsonReader jsonReader)
		{
			object value = jsonReader.Value;
			jsonReader.ReadNext(JsonNodeType.PrimitiveValue);
			return value;
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is a PrimitiveValue node of type string.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <returns>The string value read from the reader; throws an exception if no string value could be read.</returns>
		// Token: 0x060012D0 RID: 4816 RVA: 0x00046DFC File Offset: 0x00044FFC
		internal static string ReadStringValue(this JsonReader jsonReader)
		{
			object obj = jsonReader.ReadPrimitiveValue();
			string text = obj as string;
			if (obj == null || text != null)
			{
				return text;
			}
			throw JsonReaderExtensions.CreateException(Strings.JsonReaderExtensions_CannotReadValueAsString(obj));
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is a PrimitiveValue node of type string.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <param name="propertyName">The name of the property for which to read the string; used in error messages only.</param>
		/// <returns>The string value read from the reader; throws an exception if no string value could be read.</returns>
		// Token: 0x060012D1 RID: 4817 RVA: 0x00046E2C File Offset: 0x0004502C
		internal static string ReadStringValue(this JsonReader jsonReader, string propertyName)
		{
			object obj = jsonReader.ReadPrimitiveValue();
			string text = obj as string;
			if (obj == null || text != null)
			{
				return text;
			}
			throw JsonReaderExtensions.CreateException(Strings.JsonReaderExtensions_CannotReadPropertyValueAsString(obj, propertyName));
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is a PrimitiveValue node of type double.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <returns>The double value read from the reader; throws an exception if no double value could be read.</returns>
		// Token: 0x060012D2 RID: 4818 RVA: 0x00046E5C File Offset: 0x0004505C
		internal static double? ReadDoubleValue(this JsonReader jsonReader)
		{
			object obj = jsonReader.ReadPrimitiveValue();
			double? num = obj as double?;
			if (obj == null || num != null)
			{
				return num;
			}
			int? num2 = obj as int?;
			if (num2 != null)
			{
				return new double?((double)num2.Value);
			}
			throw JsonReaderExtensions.CreateException(Strings.JsonReaderExtensions_CannotReadValueAsDouble(obj));
		}

		/// <summary>
		/// Skips over a JSON value (primitive, object or array).
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.PrimitiveValue, JsonNodeType.StartArray or JsonNodeType.StartObject
		/// Post-Condition: JsonNodeType.PrimitiveValue, JsonNodeType.EndArray or JsonNodeType.EndObject
		/// </remarks>
		// Token: 0x060012D3 RID: 4819 RVA: 0x00046EB8 File Offset: 0x000450B8
		internal static void SkipValue(this JsonReader jsonReader)
		{
			jsonReader.SkipValue(null);
		}

		/// <summary>
		/// Skips over a JSON value (primitive, object or array), and append raw string to StringBuilder.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <param name="jsonRawValueStringBuilder">The StringBuilder to receive JSON raw string.</param>
		// Token: 0x060012D4 RID: 4820 RVA: 0x00046EC4 File Offset: 0x000450C4
		internal static void SkipValue(this JsonReader jsonReader, StringBuilder jsonRawValueStringBuilder)
		{
			int num = 0;
			do
			{
				switch (jsonReader.NodeType)
				{
				case JsonNodeType.StartObject:
				case JsonNodeType.StartArray:
					num++;
					break;
				case JsonNodeType.EndObject:
				case JsonNodeType.EndArray:
					num--;
					break;
				}
				if (jsonRawValueStringBuilder != null)
				{
					jsonRawValueStringBuilder.Append(jsonReader.RawValue);
				}
				jsonReader.ReadNext();
			}
			while (num > 0);
		}

		/// <summary>
		/// Reads the next node. Use this instead of the direct call to Read since this asserts that there actually is a next node.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <returns>The node type of the node that reader is positioned on after reading.</returns>
		// Token: 0x060012D5 RID: 4821 RVA: 0x00046F21 File Offset: 0x00045121
		internal static JsonNodeType ReadNext(this JsonReader jsonReader)
		{
			jsonReader.Read();
			return jsonReader.NodeType;
		}

		/// <summary>
		/// Determines if the reader is on a value node.
		/// </summary>
		/// <param name="jsonReader">The reader to inspect.</param>
		/// <returns>true if the reader is on PrimitiveValue, StartObject or StartArray node, false otherwise.</returns>
		// Token: 0x060012D6 RID: 4822 RVA: 0x00046F30 File Offset: 0x00045130
		internal static bool IsOnValueNode(this JsonReader jsonReader)
		{
			JsonNodeType nodeType = jsonReader.NodeType;
			return nodeType == JsonNodeType.PrimitiveValue || nodeType == JsonNodeType.StartObject || nodeType == JsonNodeType.StartArray;
		}

		/// <summary>
		/// Asserts that the reader is not buffer.
		/// </summary>
		/// <param name="bufferedJsonReader">The <see cref="T:Microsoft.Data.OData.Json.BufferingJsonReader" /> to read from.</param>
		// Token: 0x060012D7 RID: 4823 RVA: 0x00046F52 File Offset: 0x00045152
		[Conditional("DEBUG")]
		internal static void AssertNotBuffering(this BufferingJsonReader bufferedJsonReader)
		{
		}

		/// <summary>
		/// Asserts that the reader is buffer.
		/// </summary>
		/// <param name="bufferedJsonReader">The <see cref="T:Microsoft.Data.OData.Json.BufferingJsonReader" /> to read from.</param>
		// Token: 0x060012D8 RID: 4824 RVA: 0x00046F54 File Offset: 0x00045154
		[Conditional("DEBUG")]
		internal static void AssertBuffering(this BufferingJsonReader bufferedJsonReader)
		{
		}

		/// <summary>
		/// Creates an exception instance that is appropriate for the current library being built.
		/// Allows the code in this class to be shared between ODataLib and the common spatial library.
		/// </summary>
		/// <param name="exceptionMessage">String to use for the exception messag.</param>
		/// <returns>Exception to be thrown.</returns>
		// Token: 0x060012D9 RID: 4825 RVA: 0x00046F56 File Offset: 0x00045156
		internal static ODataException CreateException(string exceptionMessage)
		{
			return new ODataException(exceptionMessage);
		}

		/// <summary>
		/// Reads the next node from the <paramref name="jsonReader" /> and verifies that it is of the expected node type.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to read from.</param>
		/// <param name="expectedNodeType">The expected <see cref="T:Microsoft.Data.OData.Json.JsonNodeType" /> of the read node.</param>
		// Token: 0x060012DA RID: 4826 RVA: 0x00046F5E File Offset: 0x0004515E
		private static void ReadNext(this JsonReader jsonReader, JsonNodeType expectedNodeType)
		{
			jsonReader.ValidateNodeType(expectedNodeType);
			jsonReader.Read();
		}

		/// <summary>
		/// Validates that the reader is positioned on the specified node type.
		/// </summary>
		/// <param name="jsonReader">The <see cref="T:Microsoft.Data.OData.Json.JsonReader" /> to use.</param>
		/// <param name="expectedNodeType">The expected node type.</param>
		// Token: 0x060012DB RID: 4827 RVA: 0x00046F6E File Offset: 0x0004516E
		private static void ValidateNodeType(this JsonReader jsonReader, JsonNodeType expectedNodeType)
		{
			if (jsonReader.NodeType != expectedNodeType)
			{
				throw JsonReaderExtensions.CreateException(Strings.JsonReaderExtensions_UnexpectedNodeDetected(expectedNodeType, jsonReader.NodeType));
			}
		}
	}
}
