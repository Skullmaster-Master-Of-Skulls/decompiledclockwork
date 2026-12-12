using System;
using System.Globalization;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Helper methods used by the OData reader for the Verbose JSON format.
	/// </summary>
	// Token: 0x02000207 RID: 519
	internal static class ODataVerboseJsonReaderUtils
	{
		/// <summary>
		/// Compares the <paramref name="propertyName" /> against the list of supported feed-level properties and
		/// returns the kind of property.
		/// </summary>
		/// <param name="propertyName">The name of the property to check.</param>
		/// <returns>The kind of feed-level property of the property with name <paramref name="propertyName" />.</returns>
		// Token: 0x06000FE6 RID: 4070 RVA: 0x0003A087 File Offset: 0x00038287
		internal static ODataVerboseJsonReaderUtils.FeedPropertyKind DetermineFeedPropertyKind(string propertyName)
		{
			if (string.CompareOrdinal("__count", propertyName) == 0)
			{
				return ODataVerboseJsonReaderUtils.FeedPropertyKind.Count;
			}
			if (string.CompareOrdinal("__next", propertyName) == 0)
			{
				return ODataVerboseJsonReaderUtils.FeedPropertyKind.NextPageLink;
			}
			if (string.CompareOrdinal("results", propertyName) == 0)
			{
				return ODataVerboseJsonReaderUtils.FeedPropertyKind.Results;
			}
			return ODataVerboseJsonReaderUtils.FeedPropertyKind.Unsupported;
		}

		/// <summary>
		/// Converts the given JSON value to the expected type as per OData conversion rules for JSON values.
		/// </summary>
		/// <param name="value">Value to the converted.</param>
		/// <param name="primitiveTypeReference">Type reference to which the value needs to be converted.</param>
		/// <param name="messageReaderSettings">The message reader settings used for reading.</param>
		/// <param name="version">The version of the OData protocol used for reading.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>Object which is in sync with the property type (modulo the V1 exception of converting numbers to non-compatible target types).</returns>
		// Token: 0x06000FE7 RID: 4071 RVA: 0x0003A0B8 File Offset: 0x000382B8
		internal static object ConvertValue(object value, IEdmPrimitiveTypeReference primitiveTypeReference, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool validateNullValue, string propertyName)
		{
			if (value == null)
			{
				ReaderValidationUtils.ValidateNullValue(EdmCoreModel.Instance, primitiveTypeReference, messageReaderSettings, validateNullValue, version, propertyName);
				return null;
			}
			try
			{
				Type primitiveClrType = EdmLibraryExtensions.GetPrimitiveClrType(primitiveTypeReference.PrimitiveDefinition(), false);
				ODataReaderBehavior readerBehavior = messageReaderSettings.ReaderBehavior;
				string text = value as string;
				if (text != null)
				{
					return ODataVerboseJsonReaderUtils.ConvertStringValue(text, primitiveClrType, version);
				}
				if (value is int)
				{
					return ODataVerboseJsonReaderUtils.ConvertInt32Value((int)value, primitiveClrType, primitiveTypeReference, readerBehavior != null && readerBehavior.UseV1ProviderBehavior);
				}
				if (value is double)
				{
					double num = (double)value;
					if (primitiveClrType == typeof(float))
					{
						return Convert.ToSingle(num);
					}
					if (!ODataVerboseJsonReaderUtils.IsV1PrimitiveType(primitiveClrType) || (primitiveClrType != typeof(double) && (readerBehavior == null || !readerBehavior.UseV1ProviderBehavior)))
					{
						throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDouble(primitiveTypeReference.ODataFullName()));
					}
				}
				else if (value is bool)
				{
					if (primitiveClrType != typeof(bool) && (readerBehavior == null || readerBehavior.FormatBehaviorKind != ODataBehaviorKind.WcfDataServicesServer))
					{
						throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertBoolean(primitiveTypeReference.ODataFullName()));
					}
				}
				else
				{
					if (value is DateTime)
					{
						return ODataVerboseJsonReaderUtils.ConvertDateTimeValue((DateTime)value, primitiveClrType, primitiveTypeReference, readerBehavior);
					}
					if (value is DateTimeOffset && primitiveClrType != typeof(DateTimeOffset))
					{
						throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDateTimeOffset(primitiveTypeReference.ODataFullName()));
					}
				}
			}
			catch (Exception ex)
			{
				if (!ExceptionUtils.IsCatchableExceptionType(ex))
				{
					throw;
				}
				throw ReaderValidationUtils.GetPrimitiveTypeConversionException(primitiveTypeReference, ex);
			}
			return value;
		}

		/// <summary>
		/// Ensure that the <paramref name="instance" /> is not null; if so create a new instance.
		/// </summary>
		/// <typeparam name="T">The type of the instance to check.</typeparam>
		/// <param name="instance">The instance to check for null.</param>
		// Token: 0x06000FE8 RID: 4072 RVA: 0x0003A254 File Offset: 0x00038454
		internal static void EnsureInstance<T>(ref T instance) where T : class, new()
		{
			if (instance == null)
			{
				instance = new T();
			}
		}

		/// <summary>
		/// Checks whether the specified property has already been found before.
		/// </summary>
		/// <param name="propertiesFoundBitField">
		/// The bit field which stores which properties of an error or inner error were found so far.
		/// </param>
		/// <param name="propertyFoundBitMask">The bit mask for the property to check.</param>
		/// <returns>true if the property has not been read before; otherwise false.</returns>
		// Token: 0x06000FE9 RID: 4073 RVA: 0x0003A26E File Offset: 0x0003846E
		internal static bool ErrorPropertyNotFound(ref ODataVerboseJsonReaderUtils.ErrorPropertyBitMask propertiesFoundBitField, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask propertyFoundBitMask)
		{
			if ((propertiesFoundBitField & propertyFoundBitMask) == propertyFoundBitMask)
			{
				return false;
			}
			propertiesFoundBitField |= propertyFoundBitMask;
			return true;
		}

		/// <summary>
		/// Validates that the string property in __metadata is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		/// <param name="propertyName">The name of the property (used for error reporting).</param>
		// Token: 0x06000FEA RID: 4074 RVA: 0x0003A280 File Offset: 0x00038480
		internal static void ValidateMetadataStringProperty(string propertyValue, string propertyName)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_MetadataPropertyWithNullValue(propertyName));
			}
		}

		/// <summary>
		/// Verifies that the specified property was not yet found.
		/// </summary>
		/// <param name="propertiesFoundBitField">The bit field which stores which metadata properties were found so far.</param>
		/// <param name="propertyFoundBitMask">The bit mask for the property to check.</param>
		/// <param name="propertyName">The name of the property to check (used for error reporting).</param>
		// Token: 0x06000FEB RID: 4075 RVA: 0x0003A291 File Offset: 0x00038491
		internal static void VerifyMetadataPropertyNotFound(ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask propertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask propertyFoundBitMask, string propertyName)
		{
			if ((propertiesFoundBitField & propertyFoundBitMask) != ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.None)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_MultipleMetadataPropertiesWithSameName(propertyName));
			}
			propertiesFoundBitField |= propertyFoundBitMask;
		}

		/// <summary>
		/// Validates that the string property in an entity reference links collection is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		/// <param name="propertyName">The name of the property (used for error reporting).</param>
		// Token: 0x06000FEC RID: 4076 RVA: 0x0003A2AB File Offset: 0x000384AB
		internal static void ValidateEntityReferenceLinksStringProperty(string propertyValue, string propertyName)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_EntityReferenceLinksPropertyWithNullValue(propertyName));
			}
		}

		/// <summary>
		/// Validates that the count property in an OData-owned object wrapper is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		// Token: 0x06000FED RID: 4077 RVA: 0x0003A2BC File Offset: 0x000384BC
		internal static void ValidateCountPropertyInEntityReferenceLinks(long? propertyValue)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_EntityReferenceLinksInlineCountWithNullValue("__count"));
			}
		}

		/// <summary>
		/// Verifies that the specified property was not yet found.
		/// </summary>
		/// <param name="propertiesFoundBitField">
		/// The bit field which stores which properties of an entity reference link collection were found so far.
		/// </param>
		/// <param name="propertyFoundBitMask">The bit mask for the property to check.</param>
		/// <param name="propertyName">The name of the property to check (used for error reporting).</param>
		// Token: 0x06000FEE RID: 4078 RVA: 0x0003A2D7 File Offset: 0x000384D7
		internal static void VerifyEntityReferenceLinksWrapperPropertyNotFound(ref ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask propertiesFoundBitField, ODataVerboseJsonReaderUtils.EntityReferenceLinksWrapperPropertyBitMask propertyFoundBitMask, string propertyName)
		{
			if ((propertiesFoundBitField & propertyFoundBitMask) == propertyFoundBitMask)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_MultipleEntityReferenceLinksWrapperPropertiesWithSameName(propertyName));
			}
			propertiesFoundBitField |= propertyFoundBitMask;
		}

		/// <summary>
		/// Verifies that the specified property was not yet found.
		/// </summary>
		/// <param name="propertiesFoundBitField">
		/// The bit field which stores which properties of an error or inner error were found so far.
		/// </param>
		/// <param name="propertyFoundBitMask">The bit mask for the property to check.</param>
		/// <param name="propertyName">The name of the property to check (used for error reporting).</param>
		// Token: 0x06000FEF RID: 4079 RVA: 0x0003A2F2 File Offset: 0x000384F2
		internal static void VerifyErrorPropertyNotFound(ref ODataVerboseJsonReaderUtils.ErrorPropertyBitMask propertiesFoundBitField, ODataVerboseJsonReaderUtils.ErrorPropertyBitMask propertyFoundBitMask, string propertyName)
		{
			if (!ODataVerboseJsonReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, propertyFoundBitMask))
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_MultipleErrorPropertiesWithSameName(propertyName));
			}
		}

		/// <summary>
		/// Validates that the string property in __mediaresource is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		/// <param name="propertyName">The name of the property (used for error reporting).</param>
		// Token: 0x06000FF0 RID: 4080 RVA: 0x0003A309 File Offset: 0x00038509
		internal static void ValidateMediaResourceStringProperty(string propertyValue, string propertyName)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_MediaResourcePropertyWithNullValue(propertyName));
			}
		}

		/// <summary>
		/// Validates that the property in feed wrapper is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		/// <param name="propertyName">The name of the property (used for error reporting).</param>
		// Token: 0x06000FF1 RID: 4081 RVA: 0x0003A31A File Offset: 0x0003851A
		internal static void ValidateFeedProperty(object propertyValue, string propertyName)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_FeedPropertyWithNullValue(propertyName));
			}
		}

		/// <summary>
		/// Gets the payload type name for an OData OM instance for JSON.
		/// </summary>
		/// <param name="payloadItem">The payload item to get the type name for.</param>
		/// <returns>The type name as read from the payload item (or constructed for primitive items).</returns>
		// Token: 0x06000FF2 RID: 4082 RVA: 0x0003A32C File Offset: 0x0003852C
		internal static string GetPayloadTypeName(object payloadItem)
		{
			if (payloadItem == null)
			{
				return null;
			}
			TypeCode typeCode = PlatformHelper.GetTypeCode(payloadItem.GetType());
			TypeCode typeCode2 = typeCode;
			if (typeCode2 == TypeCode.Boolean)
			{
				return "Edm.Boolean";
			}
			if (typeCode2 == TypeCode.Int32)
			{
				return "Edm.Int32";
			}
			switch (typeCode2)
			{
			case TypeCode.Double:
				return "Edm.Double";
			case TypeCode.DateTime:
				return "Edm.DateTime";
			case TypeCode.String:
				return "Edm.String";
			}
			ODataComplexValue odataComplexValue = payloadItem as ODataComplexValue;
			if (odataComplexValue != null)
			{
				return odataComplexValue.TypeName;
			}
			ODataCollectionValue odataCollectionValue = payloadItem as ODataCollectionValue;
			if (odataCollectionValue != null)
			{
				return odataCollectionValue.TypeName;
			}
			ODataEntry odataEntry = payloadItem as ODataEntry;
			if (odataEntry != null)
			{
				return odataEntry.TypeName;
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataVerboseJsonReader_ReadEntryStart));
		}

		/// <summary>
		/// Converts the given JSON string value to the expected type as per OData conversion rules for JSON values.
		/// </summary>
		/// <param name="stringValue">String value to the converted.</param>
		/// <param name="targetType">Target type to which the string value needs to be converted.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <returns>Object which is in sync with the target type.</returns>
		// Token: 0x06000FF3 RID: 4083 RVA: 0x0003A3DC File Offset: 0x000385DC
		private static object ConvertStringValue(string stringValue, Type targetType, ODataVersion version)
		{
			if (targetType == typeof(byte[]))
			{
				return Convert.FromBase64String(stringValue);
			}
			if (targetType == typeof(Guid))
			{
				return new Guid(stringValue);
			}
			if (targetType == typeof(TimeSpan))
			{
				return XmlConvert.ToTimeSpan(stringValue);
			}
			if (targetType == typeof(DateTimeOffset))
			{
				return PlatformHelper.ConvertStringToDateTimeOffset(stringValue);
			}
			if (targetType == typeof(DateTime) && version >= ODataVersion.V3)
			{
				try
				{
					return PlatformHelper.ConvertStringToDateTime(stringValue);
				}
				catch (FormatException)
				{
				}
			}
			return Convert.ChangeType(stringValue, targetType, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the given JSON int value to the expected type as per OData conversion rules for JSON values.
		/// </summary>
		/// <param name="intValue">Int32 value to the converted.</param>
		/// <param name="targetType">Target type to which the int value needs to be converted.</param>
		/// <param name="primitiveTypeReference">Type reference to which the value needs to be converted.</param>
		/// <param name="usesV1ProviderBehavior">true if the conversion should use the V1 provider behavior, false if the default behavior should be used.</param>
		/// <returns>Object which is in sync with the property type (modulo the V1 exception of converting numbers to non-compatible target types).</returns>
		// Token: 0x06000FF4 RID: 4084 RVA: 0x0003A4A4 File Offset: 0x000386A4
		private static object ConvertInt32Value(int intValue, Type targetType, IEdmPrimitiveTypeReference primitiveTypeReference, bool usesV1ProviderBehavior)
		{
			if (targetType == typeof(short))
			{
				return Convert.ToInt16(intValue);
			}
			if (targetType == typeof(byte))
			{
				return Convert.ToByte(intValue);
			}
			if (targetType == typeof(sbyte))
			{
				return Convert.ToSByte(intValue);
			}
			if (targetType == typeof(float))
			{
				return Convert.ToSingle(intValue);
			}
			if (targetType == typeof(double))
			{
				return Convert.ToDouble(intValue);
			}
			if (targetType == typeof(decimal) || targetType == typeof(long))
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertInt64OrDecimal);
			}
			if (!ODataVerboseJsonReaderUtils.IsV1PrimitiveType(targetType) || (targetType != typeof(int) && !usesV1ProviderBehavior))
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertInt32(primitiveTypeReference.ODataFullName()));
			}
			return intValue;
		}

		/// <summary>
		/// Converts the given datetime value into the allowed target types.
		/// </summary>
		/// <param name="datetimeValue">DateTime value as read by the JsonReader.</param>
		/// <param name="targetType">Target type to which the datetime value needs to be converted.</param>
		/// <param name="primitiveTypeReference">Type reference to which the value needs to be converted.</param>
		/// <param name="readerBehavior">ODataReaderBehavior instance.</param>
		/// <returns>Object which is in sync with the target type.</returns>
		// Token: 0x06000FF5 RID: 4085 RVA: 0x0003A5AC File Offset: 0x000387AC
		private static object ConvertDateTimeValue(DateTime datetimeValue, Type targetType, IEdmPrimitiveTypeReference primitiveTypeReference, ODataReaderBehavior readerBehavior)
		{
			if (targetType == typeof(DateTimeOffset) && (datetimeValue.Kind == DateTimeKind.Local || datetimeValue.Kind == DateTimeKind.Utc))
			{
				return new DateTimeOffset(datetimeValue);
			}
			if (targetType != typeof(DateTime) && (readerBehavior == null || readerBehavior.FormatBehaviorKind != ODataBehaviorKind.WcfDataServicesServer))
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDateTime(primitiveTypeReference.ODataFullName()));
			}
			return datetimeValue;
		}

		/// <summary>
		/// Checks if the given type is a V1 primitive type or not.
		/// </summary>
		/// <param name="targetType">Type instance.</param>
		/// <returns>True if the given target type is a V1 primitive type otherwise returns false.</returns>
		// Token: 0x06000FF6 RID: 4086 RVA: 0x0003A620 File Offset: 0x00038820
		private static bool IsV1PrimitiveType(Type targetType)
		{
			return !(targetType == typeof(DateTimeOffset)) && !(targetType == typeof(TimeSpan));
		}

		/// <summary>
		/// An enumeration of the various kinds of properties on a feed wrapper object.
		/// </summary>
		// Token: 0x02000208 RID: 520
		internal enum FeedPropertyKind
		{
			/// <summary>An unsupported property at the feed level.</summary>
			// Token: 0x040005C5 RID: 1477
			Unsupported,
			/// <summary>The inline count property of a feed.</summary>
			// Token: 0x040005C6 RID: 1478
			Count,
			/// <summary>The results property of a feed.</summary>
			// Token: 0x040005C7 RID: 1479
			Results,
			/// <summary>The next page link property of a feed.</summary>
			// Token: 0x040005C8 RID: 1480
			NextPageLink
		}

		/// <summary>
		/// An enumeration of the various kinds of properties on an entity reference link collection.
		/// </summary>
		// Token: 0x02000209 RID: 521
		[Flags]
		internal enum EntityReferenceLinksWrapperPropertyBitMask
		{
			/// <summary>An unsupported property at the wrapper level.</summary>
			// Token: 0x040005CA RID: 1482
			None = 0,
			/// <summary>The inline count property of an entity reference links wrapper.</summary>
			// Token: 0x040005CB RID: 1483
			Count = 1,
			/// <summary>The results property of an entity reference links wrapper.</summary>
			// Token: 0x040005CC RID: 1484
			Results = 2,
			/// <summary>The next page link property of an entity reference links wrapper.</summary>
			// Token: 0x040005CD RID: 1485
			NextPageLink = 4
		}

		/// <summary>
		/// Enumeration of all properties in error payloads, the value of the enum is the bitmask which identifies
		/// a bit per property.
		/// </summary>
		/// <remarks>
		/// We only use a single enumeration for both top-level as well as inner errors. 
		/// This means that some bits are never set for top-level (or inner errors).
		/// </remarks>
		// Token: 0x0200020A RID: 522
		[Flags]
		internal enum ErrorPropertyBitMask
		{
			/// <summary>No property found yet.</summary>
			// Token: 0x040005CF RID: 1487
			None = 0,
			/// <summary>The "error" of the top-level object.</summary>
			// Token: 0x040005D0 RID: 1488
			Error = 1,
			/// <summary>The "code" property.</summary>
			// Token: 0x040005D1 RID: 1489
			Code = 2,
			/// <summary>The "message" property of either the error object or the inner error object.</summary>
			// Token: 0x040005D2 RID: 1490
			Message = 4,
			/// <summary>The "lang" property of the message object.</summary>
			// Token: 0x040005D3 RID: 1491
			MessageLanguage = 8,
			/// <summary>The "value" property of the message object.</summary>
			// Token: 0x040005D4 RID: 1492
			MessageValue = 16,
			/// <summary>The "innererror" or "internalexception" property of the error object or an inner error object.</summary>
			// Token: 0x040005D5 RID: 1493
			InnerError = 32,
			/// <summary>The "type" property of an inner error object.</summary>
			// Token: 0x040005D6 RID: 1494
			TypeName = 64,
			/// <summary>The "stacktrace" property of an inner error object.</summary>
			// Token: 0x040005D7 RID: 1495
			StackTrace = 128
		}

		/// <summary>
		/// Enumeration of all properties in __metadata, the value of the enum is the bitmask which identifies
		/// a bit per property.
		/// </summary>
		// Token: 0x0200020B RID: 523
		[Flags]
		internal enum MetadataPropertyBitMask
		{
			/// <summary>No property found yet.</summary>
			// Token: 0x040005D9 RID: 1497
			None = 0,
			/// <summary>The "uri" property.</summary>
			// Token: 0x040005DA RID: 1498
			Uri = 1,
			/// <summary>The "type" property.</summary>
			// Token: 0x040005DB RID: 1499
			Type = 2,
			/// <summary>The "etag" property.</summary>
			// Token: 0x040005DC RID: 1500
			ETag = 4,
			/// <summary>The "media_src" property.</summary>
			// Token: 0x040005DD RID: 1501
			MediaUri = 8,
			/// <summary>The "edit_media" property.</summary>
			// Token: 0x040005DE RID: 1502
			EditMedia = 16,
			/// <summary>The "content_type" property.</summary>
			// Token: 0x040005DF RID: 1503
			ContentType = 32,
			/// <summary>The "media_etag" property.</summary>
			// Token: 0x040005E0 RID: 1504
			MediaETag = 64,
			/// <summary>The "properties" property.</summary>
			// Token: 0x040005E1 RID: 1505
			Properties = 128,
			/// <summary>The "id" property.</summary>
			// Token: 0x040005E2 RID: 1506
			Id = 256,
			/// <summary>The "actions" property.</summary>
			// Token: 0x040005E3 RID: 1507
			Actions = 512,
			/// <summary>The "functions" property.</summary>
			// Token: 0x040005E4 RID: 1508
			Functions = 1024
		}
	}
}
