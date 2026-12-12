using System;
using System.Collections.Generic;
using System.Data.Services.Common;
using System.Linq;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Helper methods for EPM writers.
	/// </summary>
	// Token: 0x0200026F RID: 623
	internal static class EpmWriterUtils
	{
		/// <summary>
		/// Given a property value returns the text value to be used in EPM.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		/// <returns>The text representation of the value, or the method throws if the text representation was not possible to obtain.</returns>
		// Token: 0x06001483 RID: 5251 RVA: 0x0004CA6C File Offset: 0x0004AC6C
		internal static string GetPropertyValueAsText(object propertyValue)
		{
			if (propertyValue == null)
			{
				return null;
			}
			return AtomValueUtils.ConvertPrimitiveToString(propertyValue);
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> for the specified <paramref name="propertyName" />
		/// from the <paramref name="epmParentSourcePathSegment" />.
		/// </summary>
		/// <param name="epmParentSourcePathSegment">The EPM source path segment for the parent of the property being written.</param>
		/// <param name="propertyName">The name of the property to get the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> for.</param>
		/// <returns>The <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> for the specified <paramref name="propertyName" /> or null if none exists.</returns>
		// Token: 0x06001484 RID: 5252 RVA: 0x0004CA7C File Offset: 0x0004AC7C
		internal static EntityPropertyMappingAttribute GetEntityPropertyMapping(EpmSourcePathSegment epmParentSourcePathSegment, string propertyName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(propertyName, "propertyName");
			EpmSourcePathSegment propertySourcePathSegment = EpmWriterUtils.GetPropertySourcePathSegment(epmParentSourcePathSegment, propertyName);
			return EpmWriterUtils.GetEntityPropertyMapping(propertySourcePathSegment);
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> for the specified <paramref name="epmSourcePathSegment" />.
		/// </summary>
		/// <param name="epmSourcePathSegment">The EPM source path segment to get the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> from.</param>
		/// <returns>The <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> for the specified <paramref name="epmSourcePathSegment" /> or null if none exists.</returns>
		// Token: 0x06001485 RID: 5253 RVA: 0x0004CAA4 File Offset: 0x0004ACA4
		internal static EntityPropertyMappingAttribute GetEntityPropertyMapping(EpmSourcePathSegment epmSourcePathSegment)
		{
			if (epmSourcePathSegment == null)
			{
				return null;
			}
			EntityPropertyMappingInfo epmInfo = epmSourcePathSegment.EpmInfo;
			if (epmInfo == null)
			{
				return null;
			}
			return epmInfo.Attribute;
		}

		/// <summary>
		/// Returns an <see cref="T:Microsoft.Data.OData.Metadata.EpmSourcePathSegment" /> for a given property provided the parent <see cref="T:Microsoft.Data.OData.Metadata.EpmSourcePathSegment" />.
		/// </summary>
		/// <param name="epmParentSourcePathSegment">The parent <see cref="T:Microsoft.Data.OData.Metadata.EpmSourcePathSegment" /> to get the property segment from.</param>
		/// <param name="propertyName">The name of the property to get the <see cref="T:Microsoft.Data.OData.Metadata.EpmSourcePathSegment" /> for.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Metadata.EpmSourcePathSegment" /> for a given property provided the parent <see cref="T:Microsoft.Data.OData.Metadata.EpmSourcePathSegment" />.</returns>
		// Token: 0x06001486 RID: 5254 RVA: 0x0004CAE8 File Offset: 0x0004ACE8
		internal static EpmSourcePathSegment GetPropertySourcePathSegment(EpmSourcePathSegment epmParentSourcePathSegment, string propertyName)
		{
			EpmSourcePathSegment epmSourcePathSegment = null;
			if (epmParentSourcePathSegment != null)
			{
				epmSourcePathSegment = epmParentSourcePathSegment.SubProperties.FirstOrDefault<EpmSourcePathSegment>((EpmSourcePathSegment subProperty) => subProperty.PropertyName == propertyName);
			}
			return epmSourcePathSegment;
		}

		/// <summary>
		/// Cache all the properties and collection item enumerations needed for EPM processing.
		/// </summary>
		/// <param name="propertyValueCache">The property value cache to cache the EPM related properties in.</param>
		/// <param name="sourceTree">The source tree describing all properties taking part in entity property mappings.</param>
		// Token: 0x06001487 RID: 5255 RVA: 0x0004CB28 File Offset: 0x0004AD28
		internal static void CacheEpmProperties(EntryPropertiesValueCache propertyValueCache, EpmSourceTree sourceTree)
		{
			EpmSourcePathSegment root = sourceTree.Root;
			EpmWriterUtils.CacheEpmSourcePathSegments(propertyValueCache, root.SubProperties, propertyValueCache.EntryProperties);
		}

		/// <summary>
		/// Cache the property and collection item enumerations needed in EPM mappings. We do this for syndication and custom
		/// mappings.
		/// </summary>
		/// <param name="valueCache">The property value cache to use for caching.</param>
		/// <param name="segments">The source path segments to cache.</param>
		/// <param name="properties">The <see cref="T:Microsoft.Data.OData.ODataProperty" /> values to compute the segments against.</param>
		// Token: 0x06001488 RID: 5256 RVA: 0x0004CB50 File Offset: 0x0004AD50
		private static void CacheEpmSourcePathSegments(EpmValueCache valueCache, List<EpmSourcePathSegment> segments, IEnumerable<ODataProperty> properties)
		{
			if (properties == null)
			{
				return;
			}
			foreach (EpmSourcePathSegment epmSourcePathSegment in segments)
			{
				ODataComplexValue odataComplexValue;
				if (epmSourcePathSegment.EpmInfo == null && EpmWriterUtils.TryGetPropertyValue<ODataComplexValue>(properties, epmSourcePathSegment.PropertyName, out odataComplexValue))
				{
					IEnumerable<ODataProperty> enumerable = valueCache.CacheComplexValueProperties(odataComplexValue);
					EpmWriterUtils.CacheEpmSourcePathSegments(valueCache, epmSourcePathSegment.SubProperties, enumerable);
				}
			}
		}

		/// <summary>
		/// Gets the property value as the requested type.
		/// </summary>
		/// <typeparam name="T">The expected type of the property value.</typeparam>
		/// <param name="properties">The properties to search.</param>
		/// <param name="propertyName">The name of the property to get the value for.</param>
		/// <param name="propertyValue">The property value as <typeparamref name="T" /> or null if no property 
		/// with name <paramref name="propertyName" /> or with the expected type exists.</param>
		/// <returns>true if a property of the expected type was found; otherwise false.</returns>
		// Token: 0x06001489 RID: 5257 RVA: 0x0004CBE8 File Offset: 0x0004ADE8
		private static bool TryGetPropertyValue<T>(IEnumerable<ODataProperty> properties, string propertyName, out T propertyValue) where T : class
		{
			propertyValue = default(T);
			ODataProperty odataProperty = properties.Where<ODataProperty>((ODataProperty p) => string.CompareOrdinal(p.Name, propertyName) == 0).FirstOrDefault<ODataProperty>();
			if (odataProperty != null)
			{
				propertyValue = odataProperty.Value as T;
				return propertyValue != null || odataProperty.Value == null;
			}
			return false;
		}
	}
}
