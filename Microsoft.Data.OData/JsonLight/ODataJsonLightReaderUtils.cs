using System;
using System.Globalization;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Helper methods used by the OData reader for the JsonLight format.
	/// </summary>
	// Token: 0x020001A1 RID: 417
	internal static class ODataJsonLightReaderUtils
	{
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
		// Token: 0x06000CB3 RID: 3251 RVA: 0x0002BDE0 File Offset: 0x00029FE0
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
				string text = value as string;
				if (text != null)
				{
					return ODataJsonLightReaderUtils.ConvertStringValue(text, primitiveClrType);
				}
				if (value is int)
				{
					return ODataJsonLightReaderUtils.ConvertInt32Value((int)value, primitiveClrType, primitiveTypeReference);
				}
				if (value is double)
				{
					double num = (double)value;
					if (primitiveClrType == typeof(float))
					{
						return Convert.ToSingle(num);
					}
					if (primitiveClrType != typeof(double))
					{
						throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDouble(primitiveTypeReference.ODataFullName()));
					}
				}
				else if (value is bool)
				{
					if (primitiveClrType != typeof(bool))
					{
						throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertBoolean(primitiveTypeReference.ODataFullName()));
					}
				}
				else if (value is DateTime)
				{
					if (primitiveClrType != typeof(DateTime))
					{
						throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDateTime(primitiveTypeReference.ODataFullName()));
					}
				}
				else if (value is DateTimeOffset && primitiveClrType != typeof(DateTimeOffset))
				{
					throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertDateTimeOffset(primitiveTypeReference.ODataFullName()));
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
		// Token: 0x06000CB4 RID: 3252 RVA: 0x0002BF54 File Offset: 0x0002A154
		internal static void EnsureInstance<T>(ref T instance) where T : class, new()
		{
			if (instance == null)
			{
				instance = new T();
			}
		}

		/// <summary>
		/// Determines if the specified <paramref name="propertyName" /> is an OData annotation property name.
		/// </summary>
		/// <param name="propertyName">The property name to test.</param>
		/// <returns>true if the property name is an OData annotation property name, false otherwise.</returns>
		// Token: 0x06000CB5 RID: 3253 RVA: 0x0002BF6E File Offset: 0x0002A16E
		internal static bool IsODataAnnotationName(string propertyName)
		{
			return propertyName.StartsWith("odata.", StringComparison.Ordinal);
		}

		/// <summary>
		/// Determines if the specified property name is a name of an annotation property.
		/// </summary>
		/// <param name="propertyName">The name of the property.</param>
		/// <returns>true if <paramref name="propertyName" /> is a name of an annotation property, false otherwise.</returns>
		/// <remarks>
		/// This method returns true both for normal annotation as well as property annotations.
		/// </remarks>
		// Token: 0x06000CB6 RID: 3254 RVA: 0x0002BF7C File Offset: 0x0002A17C
		internal static bool IsAnnotationProperty(string propertyName)
		{
			return propertyName.IndexOf('.') >= 0;
		}

		/// <summary>
		/// Validates that the annotation string value is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the annotation.</param>
		/// <param name="annotationName">The name of the (instance or property) annotation (used for error reporting).</param>
		// Token: 0x06000CB7 RID: 3255 RVA: 0x0002BF8C File Offset: 0x0002A18C
		internal static void ValidateAnnotationStringValue(string propertyValue, string annotationName)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonLightReaderUtils_AnnotationWithNullValue(annotationName));
			}
		}

		/// <summary>
		/// Gets the payload type name for an OData OM instance for JsonLight.
		/// </summary>
		/// <param name="payloadItem">The payload item to get the type name for.</param>
		/// <returns>The type name as read from the payload item (or constructed for primitive items).</returns>
		// Token: 0x06000CB8 RID: 3256 RVA: 0x0002BFA0 File Offset: 0x0002A1A0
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
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightReader_ReadEntryStart));
		}

		/// <summary>
		/// Converts the given JSON string value to the expected type as per OData conversion rules for JSON values.
		/// </summary>
		/// <param name="stringValue">String value to the converted.</param>
		/// <param name="targetType">Target type to which the string value needs to be converted.</param>
		/// <returns>Object which is in sync with the target type.</returns>
		// Token: 0x06000CB9 RID: 3257 RVA: 0x0002C050 File Offset: 0x0002A250
		private static object ConvertStringValue(string stringValue, Type targetType)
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
			if (targetType == typeof(DateTime))
			{
				return PlatformHelper.ConvertStringToDateTime(stringValue);
			}
			if (targetType == typeof(DateTimeOffset))
			{
				return PlatformHelper.ConvertStringToDateTimeOffset(stringValue);
			}
			return Convert.ChangeType(stringValue, targetType, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the given JSON int value to the expected type as per OData conversion rules for JSON values.
		/// </summary>
		/// <param name="intValue">Int32 value to the converted.</param>
		/// <param name="targetType">Target type to which the int value needs to be converted.</param>
		/// <param name="primitiveTypeReference">Type reference to which the value needs to be converted.</param>
		/// <returns>Object which is in sync with the property type.</returns>
		// Token: 0x06000CBA RID: 3258 RVA: 0x0002C0FC File Offset: 0x0002A2FC
		private static object ConvertInt32Value(int intValue, Type targetType, IEdmPrimitiveTypeReference primitiveTypeReference)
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
			if (targetType != typeof(int))
			{
				throw new ODataException(Strings.ODataJsonReaderUtils_CannotConvertInt32(primitiveTypeReference.ODataFullName()));
			}
			return intValue;
		}
	}
}
