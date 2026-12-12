using System;
using System.Collections.Generic;
using System.Linq;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Base class for EPM writers.
	/// </summary>
	// Token: 0x02000217 RID: 535
	internal abstract class EpmWriter
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context currently in use.</param>
		// Token: 0x06001083 RID: 4227 RVA: 0x0003CC9F File Offset: 0x0003AE9F
		protected EpmWriter(ODataAtomOutputContext atomOutputContext)
		{
			this.atomOutputContext = atomOutputContext;
		}

		/// <summary>The version of OData protocol to use.</summary>
		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x0003CCAE File Offset: 0x0003AEAE
		protected ODataVersion Version
		{
			get
			{
				return this.atomOutputContext.Version;
			}
		}

		/// <summary>The settings to control the behavior of the writer.</summary>
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0003CCBB File Offset: 0x0003AEBB
		protected ODataWriterBehavior WriterBehavior
		{
			get
			{
				return this.atomOutputContext.MessageWriterSettings.WriterBehavior;
			}
		}

		/// <summary>
		/// Reads a property value starting on an entry.
		/// </summary>
		/// <param name="epmInfo">The EPM info which describes the mapping for which to read the property value.</param>
		/// <param name="epmValueCache">The EPM value cache for the entry to read from.</param>
		/// <param name="entityType">The type of the entry.</param>
		/// <returns>The value of the property (may be null), or null if the property itself was not found due to one of its parent properties being null.</returns>
		// Token: 0x06001086 RID: 4230 RVA: 0x0003CCCD File Offset: 0x0003AECD
		protected object ReadEntryPropertyValue(EntityPropertyMappingInfo epmInfo, EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference entityType)
		{
			return this.ReadPropertyValue(epmInfo, epmValueCache.EntryProperties, 0, entityType, epmValueCache);
		}

		/// <summary>
		/// Reads a property value starting on a complex value.
		/// </summary>
		/// <param name="epmInfo">The EPM info which describes the mapping for which to read the property value.</param>
		/// <param name="complexValue">The complex value to start with.</param>
		/// <param name="epmValueCache">The EPM value cache to use.</param>
		/// <param name="sourceSegmentIndex">The index in the property value path to start with.</param>
		/// <param name="complexType">The type of the complex value.</param>
		/// <returns>The value of the property (may be null), or null if the property itself was not found due to one of its parent properties being null.</returns>
		// Token: 0x06001087 RID: 4231 RVA: 0x0003CCDF File Offset: 0x0003AEDF
		private object ReadComplexPropertyValue(EntityPropertyMappingInfo epmInfo, ODataComplexValue complexValue, EpmValueCache epmValueCache, int sourceSegmentIndex, IEdmComplexTypeReference complexType)
		{
			return this.ReadPropertyValue(epmInfo, EpmValueCache.GetComplexValueProperties(epmValueCache, complexValue, false), sourceSegmentIndex, complexType, epmValueCache);
		}

		/// <summary>
		/// Reads a property value starting with the specified index to the property value path.
		/// </summary>
		/// <param name="epmInfo">The EPM info which describes the mapping for which to read the property value.</param>
		/// <param name="cachedProperties">The enumeration of properties to search for the first property in the property value path.</param>
		/// <param name="sourceSegmentIndex">The index in the property value path to start with.</param>
		/// <param name="structuredTypeReference">The type of the entry or complex value the <paramref name="cachedProperties" /> enumeration belongs to.</param>
		/// <param name="epmValueCache">The EPM value cache to use.</param>
		/// <returns>The value of the property (may be null), or null if the property itself was not found due to one of its parent properties being null.</returns>
		// Token: 0x06001088 RID: 4232 RVA: 0x0003CD10 File Offset: 0x0003AF10
		private object ReadPropertyValue(EntityPropertyMappingInfo epmInfo, IEnumerable<ODataProperty> cachedProperties, int sourceSegmentIndex, IEdmStructuredTypeReference structuredTypeReference, EpmValueCache epmValueCache)
		{
			EpmSourcePathSegment epmSourcePathSegment = epmInfo.PropertyValuePath[sourceSegmentIndex];
			string propertyName = epmSourcePathSegment.PropertyName;
			bool flag = epmInfo.PropertyValuePath.Length == sourceSegmentIndex + 1;
			IEdmStructuredType edmStructuredType = structuredTypeReference.StructuredDefinition();
			IEdmProperty edmProperty = WriterValidationUtils.ValidatePropertyDefined(propertyName, edmStructuredType, this.atomOutputContext.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			IEdmTypeReference edmTypeReference = null;
			if (edmProperty != null)
			{
				edmTypeReference = edmProperty.Type;
				if (flag)
				{
					if (!edmTypeReference.IsODataPrimitiveTypeKind() && !edmTypeReference.IsNonEntityCollectionType())
					{
						throw new ODataException(Strings.EpmSourceTree_EndsWithNonPrimitiveType(propertyName));
					}
				}
				else if (edmTypeReference.TypeKind() != EdmTypeKind.Complex)
				{
					throw new ODataException(Strings.EpmSourceTree_TraversalOfNonComplexType(propertyName));
				}
			}
			ODataProperty odataProperty = ((cachedProperties == null) ? null : cachedProperties.FirstOrDefault<ODataProperty>((ODataProperty p) => p.Name == propertyName));
			if (odataProperty == null)
			{
				throw new ODataException(Strings.EpmSourceTree_MissingPropertyOnInstance(propertyName, structuredTypeReference.ODataFullName()));
			}
			object value = odataProperty.Value;
			ODataComplexValue odataComplexValue = value as ODataComplexValue;
			if (flag)
			{
				if (value == null)
				{
					WriterValidationUtils.ValidateNullPropertyValue(edmTypeReference, propertyName, this.WriterBehavior, this.atomOutputContext.Model);
				}
				else
				{
					if (odataComplexValue != null)
					{
						throw new ODataException(Strings.EpmSourceTree_EndsWithNonPrimitiveType(propertyName));
					}
					ODataCollectionValue odataCollectionValue = value as ODataCollectionValue;
					if (odataCollectionValue != null)
					{
						TypeNameOracle.ResolveAndValidateTypeNameForValue(this.atomOutputContext.Model, edmTypeReference, odataCollectionValue, edmProperty == null);
					}
					else
					{
						if (value is ODataStreamReferenceValue)
						{
							throw new ODataException(Strings.ODataWriter_StreamPropertiesMustBePropertiesOfODataEntry(propertyName));
						}
						if (value is ISpatial)
						{
							throw new ODataException(Strings.EpmSourceTree_OpenPropertySpatialTypeCannotBeMapped(propertyName, epmInfo.DefiningType.FullName()));
						}
						if (edmTypeReference != null)
						{
							ValidationUtils.ValidateIsExpectedPrimitiveType(value, edmTypeReference);
						}
					}
				}
				return value;
			}
			if (odataComplexValue != null)
			{
				IEdmComplexTypeReference edmComplexTypeReference = TypeNameOracle.ResolveAndValidateTypeNameForValue(this.atomOutputContext.Model, (edmProperty == null) ? null : edmProperty.Type, odataComplexValue, edmProperty == null).AsComplexOrNull();
				return this.ReadComplexPropertyValue(epmInfo, odataComplexValue, epmValueCache, sourceSegmentIndex + 1, edmComplexTypeReference);
			}
			if (value != null)
			{
				throw new ODataException(Strings.EpmSourceTree_TraversalOfNonComplexType(propertyName));
			}
			return null;
		}

		/// <summary>The output context currently in use.</summary>
		// Token: 0x04000607 RID: 1543
		private readonly ODataAtomOutputContext atomOutputContext;
	}
}
