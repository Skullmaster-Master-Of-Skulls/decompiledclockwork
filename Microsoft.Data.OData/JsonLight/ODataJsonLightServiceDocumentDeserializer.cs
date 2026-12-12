using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight deserializer for service documents.
	/// </summary>
	// Token: 0x020001A2 RID: 418
	internal sealed class ODataJsonLightServiceDocumentDeserializer : ODataJsonLightDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x06000CBB RID: 3259 RVA: 0x0002C1F7 File Offset: 0x0002A3F7
		internal ODataJsonLightServiceDocumentDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:        assumes that the JSON reader has not been used yet.
		/// Post-Condition: JsonNodeType.EndOfInput  
		/// </remarks>
		// Token: 0x06000CBC RID: 3260 RVA: 0x0002C200 File Offset: 0x0002A400
		internal ODataWorkspace ReadServiceDocument()
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			base.ReadPayloadStart(ODataPayloadKind.ServiceDocument, duplicatePropertyNamesChecker, false, false);
			ODataWorkspace odataWorkspace = this.ReadServiceDocumentImplementation(duplicatePropertyNamesChecker);
			base.ReadPayloadEnd(false);
			return odataWorkspace;
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>A task which returns an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:        assumes that the JSON reader has not been used yet.
		/// Post-Condition: JsonNodeType.EndOfInput  
		/// </remarks>
		// Token: 0x06000CBD RID: 3261 RVA: 0x0002C264 File Offset: 0x0002A464
		internal Task<ODataWorkspace> ReadServiceDocumentAsync()
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			return base.ReadPayloadStartAsync(ODataPayloadKind.ServiceDocument, duplicatePropertyNamesChecker, false, false).FollowOnSuccessWith<ODataWorkspace>(delegate(Task t)
			{
				ODataWorkspace odataWorkspace = this.ReadServiceDocumentImplementation(duplicatePropertyNamesChecker);
				this.ReadPayloadEnd(false);
				return odataWorkspace;
			});
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use for the top-level scope.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property   The property right after the metadata URI property.
		///                 JsonNodeType.EndObject  The EndObject of the service document.
		/// Post-Condition: Any                     The node after the EndObject of the service document.
		/// </remarks>
		// Token: 0x06000CBE RID: 3262 RVA: 0x0002C3D8 File Offset: 0x0002A5D8
		private ODataWorkspace ReadServiceDocumentImplementation(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			ODataJsonLightServiceDocumentDeserializer.<>c__DisplayClass8 CS$<>8__locals1 = new ODataJsonLightServiceDocumentDeserializer.<>c__DisplayClass8();
			CS$<>8__locals1.<>4__this = this;
			ODataJsonLightServiceDocumentDeserializer.<>c__DisplayClass8 CS$<>8__locals2 = CS$<>8__locals1;
			List<ODataResourceCollectionInfo>[] array = new List<ODataResourceCollectionInfo>[1];
			CS$<>8__locals2.collections = array;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				Func<string, object> func = delegate(string annotationName)
				{
					throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInServiceDocument(annotationName, "value"));
				};
				base.ProcessProperty(duplicatePropertyNamesChecker, func, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
					{
						if (string.CompareOrdinal("value", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInServiceDocument(propertyName, "value"));
						}
						if (CS$<>8__locals1.collections[0] != null)
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInServiceDocument("value"));
						}
						CS$<>8__locals1.collections[0] = new List<ODataResourceCollectionInfo>();
						CS$<>8__locals1.<>4__this.JsonReader.ReadStartArray();
						DuplicatePropertyNamesChecker duplicatePropertyNamesChecker2 = CS$<>8__locals1.<>4__this.CreateDuplicatePropertyNamesChecker();
						while (CS$<>8__locals1.<>4__this.JsonReader.NodeType != JsonNodeType.EndArray)
						{
							ODataResourceCollectionInfo odataResourceCollectionInfo = CS$<>8__locals1.<>4__this.ReadResourceCollection(duplicatePropertyNamesChecker2);
							CS$<>8__locals1.collections[0].Add(odataResourceCollectionInfo);
							duplicatePropertyNamesChecker2.Clear();
						}
						CS$<>8__locals1.<>4__this.JsonReader.ReadEndArray();
						return;
					}
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationWithoutProperty(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInServiceDocument(propertyName, "value"));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						CS$<>8__locals1.<>4__this.JsonReader.SkipValue();
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						return;
					}
				});
			}
			if (CS$<>8__locals1.collections[0] == null)
			{
				throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_MissingValuePropertyInServiceDocument("value"));
			}
			base.JsonReader.ReadEndObject();
			return new ODataWorkspace
			{
				Collections = new ReadOnlyEnumerable<ODataResourceCollectionInfo>(CS$<>8__locals1.collections[0])
			};
		}

		/// <summary>
		/// Reads a resource collection within a service document.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The <see cref="T:Microsoft.Data.OData.DuplicatePropertyNamesChecker" /> to use for parsing annotations within the resource collection object.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.ODataResourceCollectionInfo" /> representing the read resource collection.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject:     The beginning of the JSON object representing the resource collection.
		///                 other:                        Will throw with an appropriate message on any other node type encountered.
		/// Post-Condition: JsonNodeType.StartObject:     The beginning of the next resource collection in the array.
		///                 JsonNodeType.EndArray:        The end of the array.
		///                 other:                        Any other node type occuring after the end object of the current resource collection. (Would be invalid).
		/// </remarks>
		// Token: 0x06000CBF RID: 3263 RVA: 0x0002C5A4 File Offset: 0x0002A7A4
		private ODataResourceCollectionInfo ReadResourceCollection(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			ODataJsonLightServiceDocumentDeserializer.<>c__DisplayClassf CS$<>8__locals1 = new ODataJsonLightServiceDocumentDeserializer.<>c__DisplayClassf();
			CS$<>8__locals1.<>4__this = this;
			base.JsonReader.ReadStartObject();
			ODataJsonLightServiceDocumentDeserializer.<>c__DisplayClassf CS$<>8__locals2 = CS$<>8__locals1;
			string[] array = new string[1];
			CS$<>8__locals2.entitySetName = array;
			ODataJsonLightServiceDocumentDeserializer.<>c__DisplayClassf CS$<>8__locals3 = CS$<>8__locals1;
			string[] array2 = new string[1];
			CS$<>8__locals3.entitySetUrl = array2;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				Func<string, object> func = delegate(string annotationName)
				{
					throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationInResourceCollection(annotationName));
				};
				base.ProcessProperty(duplicatePropertyNamesChecker, func, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
						if (string.CompareOrdinal("name", propertyName) == 0)
						{
							if (CS$<>8__locals1.entitySetName[0] != null)
							{
								throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInResourceCollection("name"));
							}
							CS$<>8__locals1.entitySetName[0] = CS$<>8__locals1.<>4__this.JsonReader.ReadStringValue();
							return;
						}
						else
						{
							if (string.CompareOrdinal("url", propertyName) != 0)
							{
								throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_UnexpectedPropertyInResourceCollection(propertyName, "name", "url"));
							}
							if (CS$<>8__locals1.entitySetUrl[0] != null)
							{
								throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_DuplicatePropertiesInResourceCollection("url"));
							}
							CS$<>8__locals1.entitySetUrl[0] = CS$<>8__locals1.<>4__this.JsonReader.ReadStringValue();
							ValidationUtils.ValidateResourceCollectionInfoUrl(CS$<>8__locals1.entitySetUrl[0]);
							return;
						}
						break;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_PropertyAnnotationWithoutProperty(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_InstanceAnnotationInResourceCollection(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						CS$<>8__locals1.<>4__this.JsonReader.SkipValue();
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						return;
					}
				});
			}
			if (string.IsNullOrEmpty(CS$<>8__locals1.entitySetName[0]))
			{
				throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_MissingRequiredPropertyInResourceCollection("name"));
			}
			if (string.IsNullOrEmpty(CS$<>8__locals1.entitySetUrl[0]))
			{
				throw new ODataException(Strings.ODataJsonLightServiceDocumentDeserializer_MissingRequiredPropertyInResourceCollection("url"));
			}
			ODataResourceCollectionInfo odataResourceCollectionInfo = new ODataResourceCollectionInfo
			{
				Url = base.ProcessUriFromPayload(CS$<>8__locals1.entitySetUrl[0]),
				Name = CS$<>8__locals1.entitySetName[0]
			};
			base.JsonReader.ReadEndObject();
			return odataResourceCollectionInfo;
		}
	}
}
