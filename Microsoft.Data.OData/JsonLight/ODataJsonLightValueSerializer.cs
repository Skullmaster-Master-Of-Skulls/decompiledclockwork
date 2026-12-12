using System;
using System.Collections;
using System.Diagnostics;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight serializer for value types.
	/// </summary>
	// Token: 0x02000146 RID: 326
	internal class ODataJsonLightValueSerializer : ODataJsonLightSerializer, IODataJsonLightValueSerializer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightValueSerializer" /> class.
		/// </summary>
		/// <param name="propertySerializer">The property serializer to use when writing complex values.</param>
		// Token: 0x060008C2 RID: 2242 RVA: 0x0001C2C2 File Offset: 0x0001A4C2
		internal ODataJsonLightValueSerializer(ODataJsonLightPropertySerializer propertySerializer)
			: base(propertySerializer.JsonLightOutputContext)
		{
			this.propertySerializer = propertySerializer;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightValueSerializer" /> class.
		/// </summary>
		/// <param name="outputContext">The output context to use.</param>
		// Token: 0x060008C3 RID: 2243 RVA: 0x0001C2D7 File Offset: 0x0001A4D7
		internal ODataJsonLightValueSerializer(ODataJsonLightOutputContext outputContext)
			: base(outputContext)
		{
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.Json.JsonWriter" /> which is to be used to write the content of the message.
		/// Both ODataJsonLightSerializer and IODataJsonLightValueSerializer define this, so we pass through to our base class.
		/// </summary>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x0001C2E0 File Offset: 0x0001A4E0
		IJsonWriter IODataJsonLightValueSerializer.JsonWriter
		{
			get
			{
				return base.JsonWriter;
			}
		}

		/// <summary>
		/// The OData version of the output.
		/// Both ODataJsonLightSerializer and IODataJsonLightValueSerializer define this, so we pass through to our base class.
		/// </summary>
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0001C2E8 File Offset: 0x0001A4E8
		ODataVersion IODataJsonLightValueSerializer.Version
		{
			get
			{
				return base.Version;
			}
		}

		/// <summary>
		/// The model to use.
		/// </summary>
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0001C2F0 File Offset: 0x0001A4F0
		IEdmModel IODataJsonLightValueSerializer.Model
		{
			get
			{
				return base.Model;
			}
		}

		/// <summary>
		/// The message writer settings to use when writing the message payload.
		/// </summary>
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0001C2F8 File Offset: 0x0001A4F8
		ODataMessageWriterSettings IODataJsonLightValueSerializer.Settings
		{
			get
			{
				return base.JsonLightOutputContext.MessageWriterSettings;
			}
		}

		/// <summary>
		/// Gets the property serializer.
		/// </summary>
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0001C305 File Offset: 0x0001A505
		private ODataJsonLightPropertySerializer PropertySerializer
		{
			get
			{
				if (this.propertySerializer == null)
				{
					this.propertySerializer = new ODataJsonLightPropertySerializer(base.JsonLightOutputContext);
				}
				return this.propertySerializer;
			}
		}

		/// <summary>
		/// Writes a null value to the wire.
		/// </summary>
		// Token: 0x060008C9 RID: 2249 RVA: 0x0001C326 File Offset: 0x0001A526
		public void WriteNullValue()
		{
			base.JsonWriter.WriteValue(null);
		}

		/// <summary>
		/// Writes out the value of a complex property.
		/// </summary>
		/// <param name="complexValue">The complex value to write.</param>
		/// <param name="metadataTypeReference">The metadata type for the complex value.</param>
		/// <param name="isTopLevel">true when writing a top-level property; false for nested properties.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <remarks>The current recursion depth should be a value, measured by the number of complex and collection values between
		/// this complex value and the top-level payload, not including this one.</remarks>
		// Token: 0x060008CA RID: 2250 RVA: 0x0001C334 File Offset: 0x0001A534
		public void WriteComplexValue(ODataComplexValue complexValue, IEdmTypeReference metadataTypeReference, bool isTopLevel, bool isOpenPropertyType, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			this.IncreaseRecursionDepth();
			if (!isTopLevel)
			{
				base.JsonWriter.StartObjectScope();
			}
			string text = complexValue.TypeName;
			if (isTopLevel)
			{
				if (text == null)
				{
					throw new ODataException(Strings.ODataJsonLightValueSerializer_MissingTypeNameOnComplex);
				}
			}
			else if (metadataTypeReference == null && !base.WritingResponse && text == null && base.Model.IsUserModel())
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueSerializer_NoExpectedTypeOrTypeNameSpecifiedForComplexValueRequest);
			}
			IEdmComplexTypeReference edmComplexTypeReference = (IEdmComplexTypeReference)TypeNameOracle.ResolveAndValidateTypeNameForValue(base.Model, metadataTypeReference, complexValue, isOpenPropertyType);
			text = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(complexValue, metadataTypeReference, edmComplexTypeReference, isOpenPropertyType);
			if (text != null)
			{
				ODataJsonLightWriterUtils.WriteODataTypeInstanceAnnotation(base.JsonWriter, text);
			}
			this.PropertySerializer.WriteProperties((edmComplexTypeReference == null) ? null : edmComplexTypeReference.ComplexDefinition(), complexValue.Properties, true, duplicatePropertyNamesChecker, null);
			if (!isTopLevel)
			{
				base.JsonWriter.EndObjectScope();
			}
			this.DecreaseRecursionDepth();
		}

		/// <summary>
		/// Writes out the value of a collection property.
		/// </summary>
		/// <param name="collectionValue">The collection value to write.</param>
		/// <param name="metadataTypeReference">The metadata type reference for the collection.</param>
		/// <param name="isTopLevelProperty">Whether or not a top-level property is being written.</param>
		/// <param name="isInUri">Whether or not the value is being written for a URI.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <remarks>The current recursion depth is measured by the number of complex and collection values between 
		/// this one and the top-level payload, not including this one.</remarks>
		// Token: 0x060008CB RID: 2251 RVA: 0x0001C404 File Offset: 0x0001A604
		public void WriteCollectionValue(ODataCollectionValue collectionValue, IEdmTypeReference metadataTypeReference, bool isTopLevelProperty, bool isInUri, bool isOpenPropertyType)
		{
			this.IncreaseRecursionDepth();
			string text = collectionValue.TypeName;
			if (isTopLevelProperty)
			{
				if (text == null)
				{
					throw new ODataException(Strings.ODataJsonLightValueSerializer_MissingTypeNameOnCollection);
				}
			}
			else if (metadataTypeReference == null && !base.WritingResponse && text == null && base.Model.IsUserModel())
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueSerializer_NoExpectedTypeOrTypeNameSpecifiedForCollectionValueInRequest);
			}
			IEdmCollectionTypeReference edmCollectionTypeReference = (IEdmCollectionTypeReference)TypeNameOracle.ResolveAndValidateTypeNameForValue(base.Model, metadataTypeReference, collectionValue, isOpenPropertyType);
			text = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(collectionValue, metadataTypeReference, edmCollectionTypeReference, isOpenPropertyType);
			bool flag = isInUri && !string.IsNullOrEmpty(text);
			if (flag)
			{
				base.JsonWriter.StartObjectScope();
				ODataJsonLightWriterUtils.WriteODataTypeInstanceAnnotation(base.JsonWriter, text);
				base.JsonWriter.WriteValuePropertyName();
			}
			base.JsonWriter.StartArrayScope();
			IEnumerable items = collectionValue.Items;
			if (items != null)
			{
				IEdmTypeReference edmTypeReference = ((edmCollectionTypeReference == null) ? null : edmCollectionTypeReference.ElementType());
				DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = null;
				foreach (object obj in items)
				{
					ValidationUtils.ValidateCollectionItem(obj, false);
					ODataComplexValue odataComplexValue = obj as ODataComplexValue;
					if (odataComplexValue != null)
					{
						if (duplicatePropertyNamesChecker == null)
						{
							duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
						}
						this.WriteComplexValue(odataComplexValue, edmTypeReference, false, false, duplicatePropertyNamesChecker);
						duplicatePropertyNamesChecker.Clear();
					}
					else
					{
						this.WritePrimitiveValue(obj, edmTypeReference);
					}
				}
			}
			base.JsonWriter.EndArrayScope();
			if (flag)
			{
				base.JsonWriter.EndObjectScope();
			}
			this.DecreaseRecursionDepth();
		}

		/// <summary>
		/// Writes a primitive value.
		/// Uses a registered primitive type converter to write the value if one is registered for the type, otherwise directly writes the value.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <param name="expectedTypeReference">The expected type reference of the primitive value.</param>
		// Token: 0x060008CC RID: 2252 RVA: 0x0001C584 File Offset: 0x0001A784
		public void WritePrimitiveValue(object value, IEdmTypeReference expectedTypeReference)
		{
			IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(value.GetType());
			if (expectedTypeReference != null)
			{
				ValidationUtils.ValidateIsExpectedPrimitiveType(value, primitiveTypeReference, expectedTypeReference);
			}
			if (primitiveTypeReference != null && primitiveTypeReference.IsSpatial())
			{
				PrimitiveConverter.Instance.WriteJsonLight(value, base.JsonWriter, base.Version);
				return;
			}
			base.JsonWriter.WritePrimitiveValue(value, base.Version);
		}

		/// <summary>
		/// Creates a new instance of a duplicate property names checker.
		/// Both ODataJsonLightSerializer and IODataJsonLightValueSerializer define this, so we pass through to our base class.
		/// </summary>
		/// <returns>The newly created instance of duplicate property names checker.</returns>
		// Token: 0x060008CD RID: 2253 RVA: 0x0001C5DD File Offset: 0x0001A7DD
		DuplicatePropertyNamesChecker IODataJsonLightValueSerializer.CreateDuplicatePropertyNamesChecker()
		{
			return base.CreateDuplicatePropertyNamesChecker();
		}

		/// <summary>
		/// Asserts that the current recursion depth of values is zero. This should be true on all calls into this class from outside of this class.
		/// </summary>
		// Token: 0x060008CE RID: 2254 RVA: 0x0001C5E5 File Offset: 0x0001A7E5
		[Conditional("DEBUG")]
		internal void AssertRecursionDepthIsZero()
		{
		}

		/// <summary>
		/// Increases the recursion depth of values by 1. This will throw if the recursion depth exceeds the current limit.
		/// </summary>
		// Token: 0x060008CF RID: 2255 RVA: 0x0001C5E7 File Offset: 0x0001A7E7
		private void IncreaseRecursionDepth()
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref this.recursionDepth, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
		}

		/// <summary>
		/// Decreases the recursion depth of values by 1.
		/// </summary>
		// Token: 0x060008D0 RID: 2256 RVA: 0x0001C604 File Offset: 0x0001A804
		private void DecreaseRecursionDepth()
		{
			this.recursionDepth--;
		}

		/// <summary>
		/// The current recursion depth of values written by this serializer.
		/// </summary>
		// Token: 0x04000352 RID: 850
		private int recursionDepth;

		/// <summary>
		/// Property serializer.
		/// </summary>
		// Token: 0x04000353 RID: 851
		private ODataJsonLightPropertySerializer propertySerializer;
	}
}
