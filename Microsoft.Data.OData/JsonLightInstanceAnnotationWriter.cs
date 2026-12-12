using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.JsonLight;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class responsible for writing a collection of <see cref="T:Microsoft.Data.OData.ODataInstanceAnnotation" />.
	/// </summary>
	// Token: 0x02000144 RID: 324
	internal sealed class JsonLightInstanceAnnotationWriter
	{
		/// <summary>
		/// Constructs a <see cref="T:Microsoft.Data.OData.JsonLightInstanceAnnotationWriter" /> that can write a collection of <see cref="T:Microsoft.Data.OData.ODataInstanceAnnotation" />.
		/// </summary>
		/// <param name="valueSerializer">The <see cref="T:Microsoft.Data.OData.JsonLight.IODataJsonLightValueSerializer" /> to use for writing values of instance annotations.
		/// The <see cref="T:Microsoft.Data.OData.Json.IJsonWriter" /> that is also used internally will be acquired from the this instance.</param>
		/// <param name="typeNameOracle">The oracle to use to determine the type name to write for entries and values.</param>
		// Token: 0x060008B3 RID: 2227 RVA: 0x0001BE4F File Offset: 0x0001A04F
		internal JsonLightInstanceAnnotationWriter(IODataJsonLightValueSerializer valueSerializer, JsonLightTypeNameOracle typeNameOracle)
		{
			this.valueSerializer = valueSerializer;
			this.typeNameOracle = typeNameOracle;
		}

		/// <summary>
		/// JsonWriter instance to use for writing term names.
		/// </summary>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0001BE65 File Offset: 0x0001A065
		private IJsonWriter JsonWriter
		{
			get
			{
				return this.valueSerializer.JsonWriter;
			}
		}

		/// <summary>
		/// Writes all the instance annotations specified in <paramref name="instanceAnnotations" />.
		/// </summary>
		/// <param name="instanceAnnotations">Collection of instance annotations to write.</param>
		/// <param name="tracker">The tracker to track if instance annotations are written.</param>
		// Token: 0x060008B5 RID: 2229 RVA: 0x0001BE74 File Offset: 0x0001A074
		internal void WriteInstanceAnnotations(IEnumerable<ODataInstanceAnnotation> instanceAnnotations, InstanceAnnotationWriteTracker tracker)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (ODataInstanceAnnotation odataInstanceAnnotation in instanceAnnotations)
			{
				if (!hashSet.Add(odataInstanceAnnotation.Name))
				{
					throw new ODataException(Strings.JsonLightInstanceAnnotationWriter_DuplicateAnnotationNameInCollection(odataInstanceAnnotation.Name));
				}
				if (!tracker.IsAnnotationWritten(odataInstanceAnnotation.Name))
				{
					this.WriteInstanceAnnotation(odataInstanceAnnotation);
					tracker.MarkAnnotationWritten(odataInstanceAnnotation.Name);
				}
			}
		}

		/// <summary>
		/// Writes all the instance annotations specified in <paramref name="instanceAnnotations" />.
		/// </summary>
		/// <param name="instanceAnnotations">Collection of instance annotations to write.</param>
		// Token: 0x060008B6 RID: 2230 RVA: 0x0001BF04 File Offset: 0x0001A104
		internal void WriteInstanceAnnotations(IEnumerable<ODataInstanceAnnotation> instanceAnnotations)
		{
			this.WriteInstanceAnnotations(instanceAnnotations, new InstanceAnnotationWriteTracker());
		}

		/// <summary>
		/// Writes an instance annotation.
		/// </summary>
		/// <param name="instanceAnnotation">The instance annotation to write.</param>
		// Token: 0x060008B7 RID: 2231 RVA: 0x0001BF14 File Offset: 0x0001A114
		internal void WriteInstanceAnnotation(ODataInstanceAnnotation instanceAnnotation)
		{
			string name = instanceAnnotation.Name;
			ODataValue value = instanceAnnotation.Value;
			if (this.valueSerializer.Settings.ShouldSkipAnnotation(name))
			{
				return;
			}
			IEdmTypeReference edmTypeReference = MetadataUtils.LookupTypeOfValueTerm(name, this.valueSerializer.Model);
			if (value is ODataNullValue)
			{
				if (edmTypeReference != null && !edmTypeReference.IsNullable)
				{
					throw new ODataException(Strings.ODataAtomPropertyAndValueSerializer_NullValueNotAllowedForInstanceAnnotation(instanceAnnotation.Name, edmTypeReference.ODataFullName()));
				}
				this.JsonWriter.WriteName(name);
				this.valueSerializer.WriteNullValue();
				return;
			}
			else
			{
				bool flag = edmTypeReference == null;
				ODataComplexValue odataComplexValue = value as ODataComplexValue;
				if (odataComplexValue != null)
				{
					this.JsonWriter.WriteName(name);
					this.valueSerializer.WriteComplexValue(odataComplexValue, edmTypeReference, false, flag, this.valueSerializer.CreateDuplicatePropertyNamesChecker());
					return;
				}
				IEdmTypeReference edmTypeReference2 = TypeNameOracle.ResolveAndValidateTypeNameForValue(this.valueSerializer.Model, edmTypeReference, value, flag);
				ODataCollectionValue odataCollectionValue = value as ODataCollectionValue;
				if (odataCollectionValue != null)
				{
					string valueTypeNameForWriting = this.typeNameOracle.GetValueTypeNameForWriting(odataCollectionValue, edmTypeReference, edmTypeReference2, flag);
					if (valueTypeNameForWriting != null)
					{
						ODataJsonLightWriterUtils.WriteODataTypePropertyAnnotation(this.JsonWriter, name, valueTypeNameForWriting);
					}
					this.JsonWriter.WriteName(name);
					this.valueSerializer.WriteCollectionValue(odataCollectionValue, edmTypeReference, false, false, flag);
					return;
				}
				ODataPrimitiveValue odataPrimitiveValue = value as ODataPrimitiveValue;
				string valueTypeNameForWriting2 = this.typeNameOracle.GetValueTypeNameForWriting(odataPrimitiveValue, edmTypeReference, edmTypeReference2, flag);
				if (valueTypeNameForWriting2 != null)
				{
					ODataJsonLightWriterUtils.WriteODataTypePropertyAnnotation(this.JsonWriter, name, valueTypeNameForWriting2);
				}
				this.JsonWriter.WriteName(name);
				this.valueSerializer.WritePrimitiveValue(odataPrimitiveValue.Value, edmTypeReference);
				return;
			}
		}

		/// <summary>
		/// Value serializer, responsible for serializing the annotation values.
		/// </summary>
		// Token: 0x0400034D RID: 845
		private readonly IODataJsonLightValueSerializer valueSerializer;

		/// <summary>
		/// The oracle to use to determine the type name to write for entries and values.
		/// </summary>
		// Token: 0x0400034E RID: 846
		private readonly JsonLightTypeNameOracle typeNameOracle;
	}
}
