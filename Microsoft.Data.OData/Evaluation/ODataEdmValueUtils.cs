using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Class with utility methods to deal with EDM values over OData OM instances.
	/// </summary>
	// Token: 0x0200017F RID: 383
	internal static class ODataEdmValueUtils
	{
		/// <summary>
		/// Converts an <see cref="T:Microsoft.Data.OData.ODataProperty" /> into the corresponding <see cref="T:Microsoft.Data.Edm.Values.IEdmPropertyValue" />.
		/// </summary>
		/// <param name="property">The non-null <see cref="T:Microsoft.Data.OData.ODataProperty" /> to convert.</param>
		/// <param name="declaringType">The declaring type of the property.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.Values.IEdmPropertyValue" /> implementation of the <paramref name="property" /> value.</returns>
		// Token: 0x06000AC6 RID: 2758 RVA: 0x00023FE8 File Offset: 0x000221E8
		internal static IEdmPropertyValue GetEdmPropertyValue(this ODataProperty property, IEdmStructuredTypeReference declaringType)
		{
			IEdmTypeReference edmTypeReference = null;
			if (declaringType != null)
			{
				IEdmProperty edmProperty = declaringType.FindProperty(property.Name);
				if (edmProperty == null && !declaringType.IsOpen())
				{
					throw new ODataException(Strings.ODataEdmStructuredValue_UndeclaredProperty(property.Name, declaringType.FullName()));
				}
				edmTypeReference = ((edmProperty == null) ? null : edmProperty.Type);
			}
			return new EdmPropertyValue(property.Name, ODataEdmValueUtils.ConvertValue(property.Value, edmTypeReference).Value);
		}

		/// <summary>
		/// Converts an OData value into the corresponding <see cref="T:Microsoft.Data.Edm.Values.IEdmDelayedValue" />.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <param name="type">The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> of the value or null if no type reference is available.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.Values.IEdmDelayedValue" /> implementation of the <paramref name="value" />.</returns>
		// Token: 0x06000AC7 RID: 2759 RVA: 0x00024054 File Offset: 0x00022254
		internal static IEdmDelayedValue ConvertValue(object value, IEdmTypeReference type)
		{
			if (value == null)
			{
				if (type != null)
				{
					return new ODataEdmNullValue(type);
				}
				return ODataEdmNullValue.UntypedInstance;
			}
			else
			{
				ODataComplexValue odataComplexValue = value as ODataComplexValue;
				if (odataComplexValue != null)
				{
					return new ODataEdmStructuredValue(odataComplexValue);
				}
				ODataCollectionValue odataCollectionValue = value as ODataCollectionValue;
				if (odataCollectionValue != null)
				{
					return new ODataEdmCollectionValue(odataCollectionValue);
				}
				return EdmValueUtils.ConvertPrimitiveValue(value, (type == null) ? null : type.AsPrimitive());
			}
		}
	}
}
