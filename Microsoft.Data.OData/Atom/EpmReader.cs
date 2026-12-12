using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Base class for EPM readers.
	/// </summary>
	// Token: 0x020001F6 RID: 502
	internal abstract class EpmReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="entryState">The reader entry state to use for the entry to which the EPM is applied.</param>
		/// <param name="inputContext">The input context currently in use.</param>
		// Token: 0x06000F5C RID: 3932 RVA: 0x00037120 File Offset: 0x00035320
		protected EpmReader(IODataAtomReaderEntryState entryState, ODataAtomInputContext inputContext)
		{
			this.entryState = entryState;
			this.atomInputContext = inputContext;
		}

		/// <summary>The reader entry state to use for the entry to which the EPM is applied.</summary>
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x00037136 File Offset: 0x00035336
		protected IODataAtomReaderEntryState EntryState
		{
			get
			{
				return this.entryState;
			}
		}

		/// <summary>The version of OData protocol to use.</summary>
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x0003713E File Offset: 0x0003533E
		protected ODataVersion Version
		{
			get
			{
				return this.atomInputContext.Version;
			}
		}

		/// <summary>The reader settings to use.</summary>
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0003714B File Offset: 0x0003534B
		protected ODataMessageReaderSettings MessageReaderSettings
		{
			get
			{
				return this.atomInputContext.MessageReaderSettings;
			}
		}

		/// <summary>
		/// Sets the value read from EPM to a property on an entry.
		/// </summary>
		/// <param name="epmInfo">The EPM info for the mapping for which the value was read.</param>
		/// <param name="propertyValue">The property value read, if the value was specified as null then this should be null,
		/// if the value was missing the method should not be called at all.
		/// For primitive properties this should be the string value, for all other properties this should be the exact value type.</param>
		// Token: 0x06000F60 RID: 3936 RVA: 0x00037158 File Offset: 0x00035358
		protected void SetEntryEpmValue(EntityPropertyMappingInfo epmInfo, object propertyValue)
		{
			this.SetEpmValue(this.entryState.Entry.Properties.ToReadOnlyEnumerable<ODataProperty>("Properties"), this.entryState.EntityType.ToTypeReference(), epmInfo, propertyValue);
		}

		/// <summary>
		/// Sets the value read from EPM to a property on an entry.
		/// </summary>
		/// <param name="targetList">The target list, which is a list of properties (on entry or complex value).</param>
		/// <param name="targetTypeReference">The type of the value on which to set the property (can be entity or complex).</param>
		/// <param name="epmInfo">The EPM info for the mapping for which the value was read.</param>
		/// <param name="propertyValue">The property value read, if the value was specified as null then this should be null,
		/// if the value was missing the method should not be called at all.
		/// For primitive properties this should be the string value, for all other properties this should be the exact value type.</param>
		// Token: 0x06000F61 RID: 3937 RVA: 0x0003718C File Offset: 0x0003538C
		protected void SetEpmValue(ReadOnlyEnumerable<ODataProperty> targetList, IEdmTypeReference targetTypeReference, EntityPropertyMappingInfo epmInfo, object propertyValue)
		{
			this.SetEpmValueForSegment(epmInfo, 0, targetTypeReference.AsStructuredOrNull(), targetList, propertyValue);
		}

		/// <summary>
		/// Sets a property value for a segment of the EPM source path.
		/// </summary>
		/// <param name="epmInfo">The EPM info according to which we are mapping the value to properties.</param>
		/// <param name="propertyValuePathIndex">The index in the epmInfo.PropertyValuePath for the source segment for which to set the value.</param>
		/// <param name="segmentStructuralTypeReference">The structural type of the parent segment.</param>
		/// <param name="existingProperties">The list of properties of the parent segment, this method may add to this list.</param>
		/// <param name="propertyValue">The property value read, if the value was specified as null then this should be null,
		/// if the value was missing the method should not be called at all.
		/// For primitive properties this should be the string value, for all other properties this should be the exact value type.</param>
		// Token: 0x06000F62 RID: 3938 RVA: 0x000371C0 File Offset: 0x000353C0
		private void SetEpmValueForSegment(EntityPropertyMappingInfo epmInfo, int propertyValuePathIndex, IEdmStructuredTypeReference segmentStructuralTypeReference, ReadOnlyEnumerable<ODataProperty> existingProperties, object propertyValue)
		{
			string propertyName = epmInfo.PropertyValuePath[propertyValuePathIndex].PropertyName;
			if (epmInfo.Attribute.KeepInContent)
			{
				return;
			}
			ODataProperty odataProperty = existingProperties.FirstOrDefault<ODataProperty>((ODataProperty p) => string.CompareOrdinal(p.Name, propertyName) == 0);
			ODataComplexValue odataComplexValue = null;
			if (odataProperty != null)
			{
				odataComplexValue = odataProperty.Value as ODataComplexValue;
				if (odataComplexValue == null)
				{
					return;
				}
			}
			IEdmProperty edmProperty = segmentStructuralTypeReference.FindProperty(propertyName);
			if (edmProperty == null && propertyValuePathIndex != epmInfo.PropertyValuePath.Length - 1)
			{
				throw new ODataException(Strings.EpmReader_OpenComplexOrCollectionEpmProperty(epmInfo.Attribute.SourcePath));
			}
			IEdmTypeReference edmTypeReference;
			if (edmProperty == null || (this.MessageReaderSettings.DisablePrimitiveTypeConversion && edmProperty.Type.IsODataPrimitiveTypeKind()))
			{
				edmTypeReference = EdmCoreModel.Instance.GetString(true);
			}
			else
			{
				edmTypeReference = edmProperty.Type;
			}
			switch (edmTypeReference.TypeKind())
			{
			case EdmTypeKind.Primitive:
			{
				if (edmTypeReference.IsStream())
				{
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmReader_SetEpmValueForSegment_StreamProperty));
				}
				object obj;
				if (propertyValue == null)
				{
					ReaderValidationUtils.ValidateNullValue(this.atomInputContext.Model, edmTypeReference, this.atomInputContext.MessageReaderSettings, true, this.atomInputContext.Version, propertyName);
					obj = null;
				}
				else
				{
					obj = AtomValueUtils.ConvertStringToPrimitive((string)propertyValue, edmTypeReference.AsPrimitive());
				}
				this.AddEpmPropertyValue(existingProperties, propertyName, obj, segmentStructuralTypeReference.IsODataEntityTypeKind());
				return;
			}
			case EdmTypeKind.Complex:
			{
				if (odataComplexValue == null)
				{
					odataComplexValue = new ODataComplexValue
					{
						TypeName = edmTypeReference.ODataFullName(),
						Properties = new ReadOnlyEnumerable<ODataProperty>()
					};
					this.AddEpmPropertyValue(existingProperties, propertyName, odataComplexValue, segmentStructuralTypeReference.IsODataEntityTypeKind());
				}
				IEdmComplexTypeReference edmComplexTypeReference = edmTypeReference.AsComplex();
				this.SetEpmValueForSegment(epmInfo, propertyValuePathIndex + 1, edmComplexTypeReference, odataComplexValue.Properties.ToReadOnlyEnumerable<ODataProperty>("Properties"), propertyValue);
				return;
			}
			case EdmTypeKind.Collection:
			{
				ODataCollectionValue odataCollectionValue = new ODataCollectionValue
				{
					TypeName = edmTypeReference.ODataFullName(),
					Items = new ReadOnlyEnumerable((List<object>)propertyValue)
				};
				this.AddEpmPropertyValue(existingProperties, propertyName, odataCollectionValue, segmentStructuralTypeReference.IsODataEntityTypeKind());
				return;
			}
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmReader_SetEpmValueForSegment_TypeKind));
		}

		/// <summary>
		/// Creates and adds a new property to the list of properties for an EPM.
		/// </summary>
		/// <param name="properties">The list of properties to add the property to.</param>
		/// <param name="propertyName">The name of the property to add.</param>
		/// <param name="propertyValue">The value of the property to add.</param>
		/// <param name="checkDuplicateEntryPropertyNames">true if the new property should be checked for duplicates against the entry properties; false otherwise.
		/// This should be true if the <paramref name="properties" /> is the list of properties for the entry, and false in all other cases.</param>
		// Token: 0x06000F63 RID: 3939 RVA: 0x000373E8 File Offset: 0x000355E8
		private void AddEpmPropertyValue(ReadOnlyEnumerable<ODataProperty> properties, string propertyName, object propertyValue, bool checkDuplicateEntryPropertyNames)
		{
			ODataProperty odataProperty = new ODataProperty
			{
				Name = propertyName,
				Value = propertyValue
			};
			if (checkDuplicateEntryPropertyNames)
			{
				this.entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataProperty);
			}
			properties.AddToSourceList(odataProperty);
		}

		/// <summary>The input context currently in use.</summary>
		// Token: 0x04000571 RID: 1393
		private readonly ODataAtomInputContext atomInputContext;

		/// <summary>The reader entry state to use for the entry to which the EPM is applied.</summary>
		// Token: 0x04000572 RID: 1394
		private readonly IODataAtomReaderEntryState entryState;
	}
}
