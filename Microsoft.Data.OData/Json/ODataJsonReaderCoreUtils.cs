using System;
using System.Collections.Generic;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Helper methods used by the OData reader for the Verbose JSON and JSON Light formats.
	/// </summary>
	// Token: 0x02000178 RID: 376
	internal static class ODataJsonReaderCoreUtils
	{
		/// <summary>
		/// Try and parse spatial type from the json payload.
		/// </summary>
		/// <param name="jsonReader">The JSON reader to read from.</param>
		/// <param name="insideJsonObjectValue">true if the reader is positioned on the first property of the value which is a JSON Object 
		///     (or the second property if the first one was odata.type).</param>
		/// <param name="inputContext">The input context with all the settings.</param>
		/// <param name="expectedValueTypeReference">Expected edm property type.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="recursionDepth">The recursion depth to start with.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>An instance of the spatial type.</returns>
		// Token: 0x06000AAE RID: 2734 RVA: 0x000238BC File Offset: 0x00021ABC
		internal static ISpatial ReadSpatialValue(BufferingJsonReader jsonReader, bool insideJsonObjectValue, ODataInputContext inputContext, IEdmPrimitiveTypeReference expectedValueTypeReference, bool validateNullValue, int recursionDepth, string propertyName)
		{
			ODataVersionChecker.CheckSpatialValue(inputContext.Version);
			if (!insideJsonObjectValue && ODataJsonReaderCoreUtils.TryReadNullValue(jsonReader, inputContext, expectedValueTypeReference, validateNullValue, propertyName))
			{
				return null;
			}
			ISpatial spatial = null;
			if (insideJsonObjectValue || jsonReader.NodeType == JsonNodeType.StartObject)
			{
				IDictionary<string, object> dictionary = ODataJsonReaderCoreUtils.ReadObjectValue(jsonReader, insideJsonObjectValue, inputContext, recursionDepth);
				GeoJsonObjectFormatter geoJsonObjectFormatter = SpatialImplementation.CurrentImplementation.CreateGeoJsonObjectFormatter();
				if (expectedValueTypeReference.IsGeographyType())
				{
					spatial = geoJsonObjectFormatter.Read<Geography>(dictionary);
				}
				else
				{
					spatial = geoJsonObjectFormatter.Read<Geometry>(dictionary);
				}
			}
			if (spatial == null)
			{
				throw new ODataException(Strings.ODataJsonReaderCoreUtils_CannotReadSpatialPropertyValue);
			}
			return spatial;
		}

		/// <summary>
		/// Tries to read a null value from the JSON reader.
		/// </summary>
		/// <param name="jsonReader">The JSON reader to read from.</param>
		/// <param name="inputContext">The input context with all the settings.</param>
		/// <param name="expectedTypeReference">The expected type reference of the value.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>true if a null value could be read from the JSON reader; otherwise false.</returns>
		/// <remarks>If the method detects a null value it will read it (position the reader after the null value); 
		/// otherwise the reader does not move.</remarks>
		// Token: 0x06000AAF RID: 2735 RVA: 0x00023934 File Offset: 0x00021B34
		internal static bool TryReadNullValue(BufferingJsonReader jsonReader, ODataInputContext inputContext, IEdmTypeReference expectedTypeReference, bool validateNullValue, string propertyName)
		{
			if (jsonReader.NodeType == JsonNodeType.PrimitiveValue && jsonReader.Value == null)
			{
				jsonReader.ReadNext();
				ReaderValidationUtils.ValidateNullValue(inputContext.Model, expectedTypeReference, inputContext.MessageReaderSettings, validateNullValue, inputContext.Version, propertyName);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Reads the json object value from the jsonReader
		/// </summary>
		/// <param name="jsonReader">Json reader to read payload from the wire.</param>
		/// <param name="insideJsonObjectValue">true if the reader is positioned on the first property of the value which is a JSON Object
		/// (or the second property if the first one was odata.type).</param>
		/// <param name="inputContext">The input context with all the settings.</param>
		/// <param name="recursionDepth">The recursion depth to start with.</param>
		/// <returns>an instance of IDictionary containing the spatial value.</returns>
		// Token: 0x06000AB0 RID: 2736 RVA: 0x0002396C File Offset: 0x00021B6C
		private static IDictionary<string, object> ReadObjectValue(JsonReader jsonReader, bool insideJsonObjectValue, ODataInputContext inputContext, int recursionDepth)
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
			IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			if (!insideJsonObjectValue)
			{
				jsonReader.ReadNext();
			}
			while (jsonReader.NodeType != JsonNodeType.EndObject)
			{
				string text = jsonReader.ReadPropertyName();
				JsonNodeType nodeType = jsonReader.NodeType;
				object obj;
				switch (nodeType)
				{
				case JsonNodeType.StartObject:
					obj = ODataJsonReaderCoreUtils.ReadObjectValue(jsonReader, false, inputContext, recursionDepth);
					break;
				case JsonNodeType.EndObject:
					goto IL_0076;
				case JsonNodeType.StartArray:
					obj = ODataJsonReaderCoreUtils.ReadArrayValue(jsonReader, inputContext, recursionDepth);
					break;
				default:
					if (nodeType != JsonNodeType.PrimitiveValue)
					{
						goto IL_0076;
					}
					obj = jsonReader.ReadPrimitiveValue();
					break;
				}
				dictionary.Add(text, obj);
				continue;
				IL_0076:
				return null;
			}
			jsonReader.ReadEndObject();
			return dictionary;
		}

		/// <summary>
		/// Read the json array from the reader.
		/// </summary>
		/// <param name="jsonReader">JsonReader instance.</param>
		/// <param name="inputContext">The input context with all the settings.</param>
		/// <param name="recursionDepth">The recursion depth to start with.</param>
		/// <returns>a list of json objects.</returns>
		// Token: 0x06000AB1 RID: 2737 RVA: 0x00023A0C File Offset: 0x00021C0C
		private static IEnumerable<object> ReadArrayValue(JsonReader jsonReader, ODataInputContext inputContext, int recursionDepth)
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
			List<object> list = new List<object>();
			jsonReader.ReadNext();
			while (jsonReader.NodeType != JsonNodeType.EndArray)
			{
				JsonNodeType nodeType = jsonReader.NodeType;
				switch (nodeType)
				{
				case JsonNodeType.StartObject:
					list.Add(ODataJsonReaderCoreUtils.ReadObjectValue(jsonReader, false, inputContext, recursionDepth));
					continue;
				case JsonNodeType.EndObject:
					break;
				case JsonNodeType.StartArray:
					list.Add(ODataJsonReaderCoreUtils.ReadArrayValue(jsonReader, inputContext, recursionDepth));
					continue;
				default:
					if (nodeType == JsonNodeType.PrimitiveValue)
					{
						list.Add(jsonReader.ReadPrimitiveValue());
						continue;
					}
					break;
				}
				return null;
			}
			jsonReader.ReadEndArray();
			return list;
		}
	}
}
