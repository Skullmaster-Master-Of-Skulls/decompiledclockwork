using System;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Class with utility methods to deal with EDM values
	/// </summary>
	// Token: 0x02000163 RID: 355
	internal static class EdmValueUtils
	{
		/// <summary>
		/// Converts a primitive OData value to the corresponding <see cref="T:Microsoft.Data.Edm.Values.IEdmDelayedValue" />.
		/// </summary>
		/// <param name="primitiveValue">The primitive OData value to convert.</param>
		/// <param name="type">The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> for the primitive value (if available).</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.Values.IEdmDelayedValue" /> for the <paramref name="primitiveValue" />.</returns>
		// Token: 0x060009B8 RID: 2488 RVA: 0x0001EAD0 File Offset: 0x0001CCD0
		internal static IEdmDelayedValue ConvertPrimitiveValue(object primitiveValue, IEdmPrimitiveTypeReference type)
		{
			switch (PlatformHelper.GetTypeCode(primitiveValue.GetType()))
			{
			case TypeCode.Boolean:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Boolean);
				return new EdmBooleanConstant(type, (bool)primitiveValue);
			case TypeCode.SByte:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.SByte);
				return new EdmIntegerConstant(type, (long)((sbyte)primitiveValue));
			case TypeCode.Byte:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Byte);
				return new EdmIntegerConstant(type, (long)((ulong)((byte)primitiveValue)));
			case TypeCode.Int16:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Int16);
				return new EdmIntegerConstant(type, (long)((short)primitiveValue));
			case TypeCode.Int32:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Int32);
				return new EdmIntegerConstant(type, (long)((int)primitiveValue));
			case TypeCode.Int64:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Int64);
				return new EdmIntegerConstant(type, (long)primitiveValue);
			case TypeCode.Single:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Single);
				return new EdmFloatingConstant(type, (double)((float)primitiveValue));
			case TypeCode.Double:
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Double);
				return new EdmFloatingConstant(type, (double)primitiveValue);
			case TypeCode.Decimal:
			{
				IEdmDecimalTypeReference edmDecimalTypeReference = (IEdmDecimalTypeReference)EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Decimal);
				return new EdmDecimalConstant(edmDecimalTypeReference, (decimal)primitiveValue);
			}
			case TypeCode.DateTime:
			{
				IEdmTemporalTypeReference edmTemporalTypeReference = (IEdmTemporalTypeReference)EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.DateTime);
				return new EdmDateTimeConstant(edmTemporalTypeReference, (DateTime)primitiveValue);
			}
			case TypeCode.String:
			{
				IEdmStringTypeReference edmStringTypeReference = (IEdmStringTypeReference)EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.String);
				return new EdmStringConstant(edmStringTypeReference, (string)primitiveValue);
			}
			}
			return EdmValueUtils.ConvertPrimitiveValueWithoutTypeCode(primitiveValue, type);
		}

		/// <summary>
		/// Gets the clr value of the edm value based on its type.
		/// </summary>
		/// <param name="edmValue">The edm value.</param>
		/// <returns>The clr value</returns>
		// Token: 0x060009B9 RID: 2489 RVA: 0x0001EC4C File Offset: 0x0001CE4C
		internal static object ToClrValue(this IEdmPrimitiveValue edmValue)
		{
			EdmPrimitiveTypeKind edmPrimitiveTypeKind = edmValue.Type.PrimitiveKind();
			switch (edmValue.ValueKind)
			{
			case EdmValueKind.Binary:
				return ((IEdmBinaryValue)edmValue).Value;
			case EdmValueKind.Boolean:
				return ((IEdmBooleanValue)edmValue).Value;
			case EdmValueKind.DateTimeOffset:
				return ((IEdmDateTimeOffsetValue)edmValue).Value;
			case EdmValueKind.DateTime:
				return ((IEdmDateTimeValue)edmValue).Value;
			case EdmValueKind.Decimal:
				return ((IEdmDecimalValue)edmValue).Value;
			case EdmValueKind.Floating:
				return EdmValueUtils.ConvertFloatingValue((IEdmFloatingValue)edmValue, edmPrimitiveTypeKind);
			case EdmValueKind.Guid:
				return ((IEdmGuidValue)edmValue).Value;
			case EdmValueKind.Integer:
				return EdmValueUtils.ConvertIntegerValue((IEdmIntegerValue)edmValue, edmPrimitiveTypeKind);
			case EdmValueKind.String:
				return ((IEdmStringValue)edmValue).Value;
			case EdmValueKind.Time:
				return ((IEdmTimeValue)edmValue).Value;
			}
			throw new ODataException(Strings.EdmValueUtils_CannotConvertTypeToClrValue(edmValue.ValueKind));
		}

		/// <summary>
		/// Tries to get a stream property of the specified name.
		/// </summary>
		/// <param name="entityInstance">The instance of the entity to get the stream property for.</param>
		/// <param name="streamPropertyName">The stream property name to find.</param>
		/// <param name="streamProperty">The stream property found.</param>
		/// <returns>true if the stream property was found or if the stream property name was null (default stream).
		/// false if the stream property doesn't exist.</returns>
		// Token: 0x060009BA RID: 2490 RVA: 0x0001ED5C File Offset: 0x0001CF5C
		internal static bool TryGetStreamProperty(IEdmStructuredValue entityInstance, string streamPropertyName, out IEdmProperty streamProperty)
		{
			streamProperty = null;
			if (streamPropertyName != null)
			{
				streamProperty = entityInstance.Type.AsEntity().FindProperty(streamPropertyName);
				if (streamProperty == null)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Gets the the CLR value for a primitive property.
		/// </summary>
		/// <param name="structuredValue">The structured value.</param>
		/// <param name="propertyName">Name of the property.</param>
		/// <returns>The clr value of the property.</returns>
		// Token: 0x060009BB RID: 2491 RVA: 0x0001ED80 File Offset: 0x0001CF80
		internal static object GetPrimitivePropertyClrValue(this IEdmStructuredValue structuredValue, string propertyName)
		{
			IEdmStructuredTypeReference edmStructuredTypeReference = structuredValue.Type.AsStructured();
			IEdmPropertyValue edmPropertyValue = structuredValue.FindPropertyValue(propertyName);
			if (edmPropertyValue == null)
			{
				throw new ODataException(Strings.EdmValueUtils_PropertyDoesntExist(edmStructuredTypeReference.FullName(), propertyName));
			}
			if (edmPropertyValue.Value.ValueKind == EdmValueKind.Null)
			{
				return null;
			}
			IEdmPrimitiveValue edmPrimitiveValue = edmPropertyValue.Value as IEdmPrimitiveValue;
			if (edmPrimitiveValue == null)
			{
				throw new ODataException(Strings.EdmValueUtils_NonPrimitiveValue(edmPropertyValue.Name, edmStructuredTypeReference.FullName()));
			}
			return edmPrimitiveValue.ToClrValue();
		}

		/// <summary>
		/// Converts a floating-point edm value to a clr value
		/// </summary>
		/// <param name="floatingValue">The edm floating-point value.</param>
		/// <param name="primitiveKind">Kind of the primitive.</param>
		/// <returns>The converted value</returns>
		// Token: 0x060009BC RID: 2492 RVA: 0x0001EDF4 File Offset: 0x0001CFF4
		private static object ConvertFloatingValue(IEdmFloatingValue floatingValue, EdmPrimitiveTypeKind primitiveKind)
		{
			double value = floatingValue.Value;
			if (primitiveKind == EdmPrimitiveTypeKind.Single)
			{
				return Convert.ToSingle(value);
			}
			return value;
		}

		/// <summary>
		/// Converts an integer edm value to a clr value.
		/// </summary>
		/// <param name="integerValue">The integer value.</param>
		/// <param name="primitiveKind">Kind of the primitive.</param>
		/// <returns>The converted value</returns>
		// Token: 0x060009BD RID: 2493 RVA: 0x0001EE20 File Offset: 0x0001D020
		private static object ConvertIntegerValue(IEdmIntegerValue integerValue, EdmPrimitiveTypeKind primitiveKind)
		{
			long value = integerValue.Value;
			if (primitiveKind != EdmPrimitiveTypeKind.Byte)
			{
				switch (primitiveKind)
				{
				case EdmPrimitiveTypeKind.Int16:
					return Convert.ToInt16(value);
				case EdmPrimitiveTypeKind.Int32:
					return Convert.ToInt32(value);
				case EdmPrimitiveTypeKind.SByte:
					return Convert.ToSByte(value);
				}
				return value;
			}
			return Convert.ToByte(value);
		}

		/// <summary>
		/// Convert a primitive value which didn't match any of the known values of the <see cref="T:System.TypeCode" /> enumeration.
		/// </summary>
		/// <param name="primitiveValue">The value to convert.</param>
		/// <param name="type">The expected primitive type or null.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060009BE RID: 2494 RVA: 0x0001EE8C File Offset: 0x0001D08C
		private static IEdmDelayedValue ConvertPrimitiveValueWithoutTypeCode(object primitiveValue, IEdmPrimitiveTypeReference type)
		{
			byte[] array = primitiveValue as byte[];
			if (array != null)
			{
				IEdmBinaryTypeReference edmBinaryTypeReference = (IEdmBinaryTypeReference)EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Binary);
				return new EdmBinaryConstant(edmBinaryTypeReference, array);
			}
			if (primitiveValue is DateTimeOffset)
			{
				IEdmTemporalTypeReference edmTemporalTypeReference = (IEdmTemporalTypeReference)EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.DateTimeOffset);
				return new EdmDateTimeOffsetConstant(edmTemporalTypeReference, (DateTimeOffset)primitiveValue);
			}
			if (primitiveValue is Guid)
			{
				type = EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Guid);
				return new EdmGuidConstant(type, (Guid)primitiveValue);
			}
			if (primitiveValue is TimeSpan)
			{
				IEdmTemporalTypeReference edmTemporalTypeReference2 = (IEdmTemporalTypeReference)EdmValueUtils.EnsurePrimitiveType(type, EdmPrimitiveTypeKind.Time);
				return new EdmTimeConstant(edmTemporalTypeReference2, (TimeSpan)primitiveValue);
			}
			if (primitiveValue is ISpatial)
			{
				throw new NotImplementedException();
			}
			throw new ODataException(Strings.EdmValueUtils_UnsupportedPrimitiveType(primitiveValue.GetType().FullName));
		}

		/// <summary>
		/// Ensures a primitive type reference for a given primitive type kind.
		/// </summary>
		/// <param name="type">The possibly null type reference.</param>
		/// <param name="primitiveKindFromValue">The primitive type kind to ensure.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmPrimitiveTypeReference" /> instance created for the <paramref name="primitiveKindFromValue" /> 
		/// if <paramref name="type" /> is null; if <paramref name="type" /> is not null, validates it and then returns it.</returns>
		// Token: 0x060009BF RID: 2495 RVA: 0x0001EF40 File Offset: 0x0001D140
		private static IEdmPrimitiveTypeReference EnsurePrimitiveType(IEdmPrimitiveTypeReference type, EdmPrimitiveTypeKind primitiveKindFromValue)
		{
			if (type == null)
			{
				type = EdmCoreModel.Instance.GetPrimitive(primitiveKindFromValue, true);
			}
			else
			{
				EdmPrimitiveTypeKind primitiveKind = type.PrimitiveDefinition().PrimitiveKind;
				if (primitiveKind != primitiveKindFromValue)
				{
					string text = type.FullName();
					if (text == null)
					{
						throw new ODataException(Strings.EdmValueUtils_IncorrectPrimitiveTypeKindNoTypeName(primitiveKind.ToString(), primitiveKindFromValue.ToString()));
					}
					throw new ODataException(Strings.EdmValueUtils_IncorrectPrimitiveTypeKind(text, primitiveKindFromValue.ToString(), primitiveKind.ToString()));
				}
			}
			return type;
		}
	}
}
