using System;
using System.Globalization;
using System.Reflection;

namespace System.Data.Services.Client
{
	/// <summary>
	/// static utility functions for conversions
	/// </summary>
	// Token: 0x02000105 RID: 261
	internal static class ClientConvert
	{
		/// <summary>
		/// convert from string to the appropriate type
		/// </summary>
		/// <param name="propertyValue">incoming string value</param>
		/// <param name="propertyType">type to convert to</param>
		/// <returns>converted value</returns>
		// Token: 0x06000882 RID: 2178 RVA: 0x0002372C File Offset: 0x0002192C
		internal static object ChangeType(string propertyValue, Type propertyType)
		{
			PrimitiveType primitiveType;
			if (PrimitiveType.TryGetPrimitiveType(propertyType, out primitiveType) && primitiveType.TypeConverter != null)
			{
				try
				{
					return primitiveType.TypeConverter.Parse(propertyValue);
				}
				catch (FormatException ex)
				{
					propertyValue = ((propertyValue.Length == 0) ? "String.Empty" : "String");
					throw Error.InvalidOperation(Strings.Deserialize_Current(propertyType.ToString(), propertyValue), ex);
				}
				catch (OverflowException ex2)
				{
					propertyValue = ((propertyValue.Length == 0) ? "String.Empty" : "String");
					throw Error.InvalidOperation(Strings.Deserialize_Current(propertyType.ToString(), propertyValue), ex2);
				}
				return propertyValue;
			}
			return propertyValue;
		}

		/// <summary>
		/// Tries to converts a binary value to a byte array.
		/// </summary>
		/// <param name="binaryValue">The binary value to convert.</param>
		/// <param name="converted">The equivalent value converted to a byte array.</param>
		/// <returns>Whether the value was binary.</returns>
		// Token: 0x06000883 RID: 2179 RVA: 0x000237D0 File Offset: 0x000219D0
		internal static bool TryConvertBinaryToByteArray(object binaryValue, out byte[] converted)
		{
			Type type = binaryValue.GetType();
			PrimitiveType primitiveType;
			if (PrimitiveType.TryGetPrimitiveType(type, out primitiveType) && type == BinaryTypeConverter.BinaryType)
			{
				converted = (byte[])type.InvokeMember("ToArray", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, binaryValue, null, CultureInfo.InvariantCulture);
				return true;
			}
			converted = null;
			return false;
		}

		/// <summary>
		/// change primtive typeName into non-nullable type
		/// </summary>
		/// <param name="typeName">like Edm.String or Edm.Binary</param>
		/// <param name="type">the mapped output type</param>
		/// <returns>true if named</returns>
		// Token: 0x06000884 RID: 2180 RVA: 0x00023820 File Offset: 0x00021A20
		internal static bool ToNamedType(string typeName, out Type type)
		{
			type = typeof(string);
			if (string.IsNullOrEmpty(typeName))
			{
				return true;
			}
			PrimitiveType primitiveType;
			if (PrimitiveType.TryGetPrimitiveType(typeName, out primitiveType))
			{
				type = primitiveType.ClrType;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Convert from primitive value to an xml payload string. 
		/// NOTE: We need to pay special attention to DateTimes - if the converted value is going to be used as a content of 
		/// atom:updated or atom:published element we have to ensure it contains information about time zone. At the same time we 
		/// must not touch datetime values that in content or are mapped to custom elements. 
		/// </summary>
		/// <param name="propertyValue">incoming object value</param>
		/// <returns>converted value</returns>
		// Token: 0x06000885 RID: 2181 RVA: 0x00023858 File Offset: 0x00021A58
		internal static string ToString(object propertyValue)
		{
			PrimitiveType primitiveType;
			if (PrimitiveType.TryGetPrimitiveType(propertyValue.GetType(), out primitiveType) && primitiveType.TypeConverter != null)
			{
				return primitiveType.TypeConverter.ToString(propertyValue);
			}
			return propertyValue.ToString();
		}

		/// <summary>type edm type string for content</summary>
		/// <param name="propertyType">type to analyze</param>
		/// <returns>edm type string for payload, null for unknown</returns>
		// Token: 0x06000886 RID: 2182 RVA: 0x00023890 File Offset: 0x00021A90
		internal static string GetEdmType(Type propertyType)
		{
			PrimitiveType primitiveType;
			if (!PrimitiveType.TryGetPrimitiveType(propertyType, out primitiveType))
			{
				return null;
			}
			if (primitiveType.EdmTypeName != null)
			{
				return primitiveType.EdmTypeName;
			}
			throw new NotSupportedException(Strings.ALinq_CantCastToUnsupportedPrimitive(propertyType.Name));
		}
	}
}
