using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight deserializer for entity reference links.
	/// </summary>
	// Token: 0x0200018B RID: 395
	internal sealed class ODataJsonLightEntityReferenceLinkDeserializer : ODataJsonLightDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x06000B30 RID: 2864 RVA: 0x000252D8 File Offset: 0x000234D8
		internal ODataJsonLightEntityReferenceLinkDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06000B31 RID: 2865 RVA: 0x000252E4 File Offset: 0x000234E4
		internal ODataEntityReferenceLinks ReadEntityReferenceLinks(IEdmNavigationProperty navigationProperty)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			base.ReadPayloadStart(ODataPayloadKind.EntityReferenceLinks, duplicatePropertyNamesChecker, false, false);
			ODataEntityReferenceLinks odataEntityReferenceLinks = this.ReadEntityReferenceLinksImplementation(navigationProperty, duplicatePropertyNamesChecker);
			base.ReadPayloadEnd(false);
			return odataEntityReferenceLinks;
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>A task which returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06000B32 RID: 2866 RVA: 0x00025350 File Offset: 0x00023550
		internal Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync(IEdmNavigationProperty navigationProperty)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			return base.ReadPayloadStartAsync(ODataPayloadKind.EntityReferenceLinks, duplicatePropertyNamesChecker, false, false).FollowOnSuccessWith<ODataEntityReferenceLinks>(delegate(Task t)
			{
				ODataEntityReferenceLinks odataEntityReferenceLinks = this.ReadEntityReferenceLinksImplementation(navigationProperty, duplicatePropertyNamesChecker);
				this.ReadPayloadEnd(false);
				return odataEntityReferenceLinks;
			});
		}

		/// <summary>
		/// Reads a top-level entity reference link - implementation of the actual functionality.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06000B33 RID: 2867 RVA: 0x000253A0 File Offset: 0x000235A0
		internal ODataEntityReferenceLink ReadEntityReferenceLink(IEdmNavigationProperty navigationProperty)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			base.ReadPayloadStart(ODataPayloadKind.EntityReferenceLink, duplicatePropertyNamesChecker, false, false);
			ODataEntityReferenceLink odataEntityReferenceLink = this.ReadEntityReferenceLinkImplementation(navigationProperty, duplicatePropertyNamesChecker);
			base.ReadPayloadEnd(false);
			return odataEntityReferenceLink;
		}

		/// <summary>
		/// Reads a top-level entity reference link - implementation of the actual functionality.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>A task which returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06000B34 RID: 2868 RVA: 0x0002540C File Offset: 0x0002360C
		internal Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync(IEdmNavigationProperty navigationProperty)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			return base.ReadPayloadStartAsync(ODataPayloadKind.EntityReferenceLink, duplicatePropertyNamesChecker, false, false).FollowOnSuccessWith<ODataEntityReferenceLink>(delegate(Task t)
			{
				ODataEntityReferenceLink odataEntityReferenceLink = this.ReadEntityReferenceLinkImplementation(navigationProperty, duplicatePropertyNamesChecker);
				this.ReadPayloadEnd(false);
				return odataEntityReferenceLink;
			});
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use for the top-level scope.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06000B35 RID: 2869 RVA: 0x0002545C File Offset: 0x0002365C
		private ODataEntityReferenceLinks ReadEntityReferenceLinksImplementation(IEdmNavigationProperty navigationProperty, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			ODataEntityReferenceLinks odataEntityReferenceLinks = new ODataEntityReferenceLinks();
			if (base.JsonLightInputContext.ReadingResponse)
			{
				ReaderValidationUtils.ValidateEntityReferenceLinkMetadataUri(base.MetadataUriParseResult, navigationProperty);
			}
			this.ReadEntityReferenceLinksAnnotations(odataEntityReferenceLinks, duplicatePropertyNamesChecker, true);
			base.JsonReader.ReadStartArray();
			List<ODataEntityReferenceLink> list = new List<ODataEntityReferenceLink>();
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker2 = base.JsonLightInputContext.CreateDuplicatePropertyNamesChecker();
			while (base.JsonReader.NodeType != JsonNodeType.EndArray)
			{
				ODataEntityReferenceLink odataEntityReferenceLink = this.ReadSingleEntityReferenceLink(duplicatePropertyNamesChecker2, false);
				list.Add(odataEntityReferenceLink);
				duplicatePropertyNamesChecker2.Clear();
			}
			base.JsonReader.ReadEndArray();
			this.ReadEntityReferenceLinksAnnotations(odataEntityReferenceLinks, duplicatePropertyNamesChecker, false);
			base.JsonReader.ReadEndObject();
			odataEntityReferenceLinks.Links = new ReadOnlyEnumerable<ODataEntityReferenceLink>(list);
			return odataEntityReferenceLinks;
		}

		/// <summary>
		/// Reads a top-level entity reference link - implementation of the actual functionality.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use for the top-level scope.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06000B36 RID: 2870 RVA: 0x00025500 File Offset: 0x00023700
		private ODataEntityReferenceLink ReadEntityReferenceLinkImplementation(IEdmNavigationProperty navigationProperty, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			if (base.JsonLightInputContext.ReadingResponse)
			{
				ReaderValidationUtils.ValidateEntityReferenceLinkMetadataUri(base.MetadataUriParseResult, navigationProperty);
			}
			return this.ReadSingleEntityReferenceLink(duplicatePropertyNamesChecker, true);
		}

		/// <summary>
		/// Reads the entity reference link instance annotations.
		/// </summary>
		/// <param name="links">The <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> to read the annotations for.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker for the entity reference links scope.</param>
		/// <param name="forLinksStart">true when parsing the instance annotations before the 'value' property; 
		/// false when parsing the instance annotations after the 'value' property.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property               The first property in the payload (or the first property after the metadata URI in responses)
		///                 JsonNodeType.EndObject              The end of the entity reference links object
		/// Post-Condition: JsonNodeType.EndObject              When the end of the entity reference links object is reached
		///                 Any                                 The first node of the value of the 'url' property (if found)
		/// </remarks>
		// Token: 0x06000B37 RID: 2871 RVA: 0x00025638 File Offset: 0x00023838
		private void ReadEntityReferenceLinksAnnotations(ODataEntityReferenceLinks links, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool forLinksStart)
		{
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				Func<string, object> func = delegate(string annotationName)
				{
					throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLinks);
				};
				bool foundValueProperty = false;
				base.ProcessProperty(duplicatePropertyNamesChecker, func, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParseResult, string propertyName)
				{
					switch (propertyParseResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
						if (string.CompareOrdinal("value", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidEntityReferenceLinksPropertyFound(propertyName, "value"));
						}
						foundValueProperty = true;
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyAnnotationInEntityReferenceLinks(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						if (string.CompareOrdinal("odata.nextLink", propertyName) == 0)
						{
							this.ReadEntityReferenceLinksNextLinkAnnotationValue(links);
							return;
						}
						if (string.CompareOrdinal("odata.count", propertyName) == 0)
						{
							this.ReadEntityReferenceCountAnnotationValue(links);
							return;
						}
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						this.JsonReader.SkipValue();
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightEntityReferenceLinkDeserializer_ReadEntityReferenceLinksAnnotations));
					}
				});
				if (foundValueProperty)
				{
					return;
				}
			}
			if (forLinksStart)
			{
				throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_ExpectedEntityReferenceLinksPropertyNotFound("value"));
			}
		}

		/// <summary>
		/// Reads the odata.nextlink value of an entity reference links nextlink annotation.
		/// </summary>
		/// <param name="links">The entity reference links to read the next link value for; the value of the nextlink will be assigned to this instance.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the instance annotation
		/// Post-Condition: JsonNodeType.EndObject              The end of the entity reference links object
		///                 JsonNodeType.Property               The next property after the instance annotation
		/// </remarks>
		// Token: 0x06000B38 RID: 2872 RVA: 0x000256CC File Offset: 0x000238CC
		private void ReadEntityReferenceLinksNextLinkAnnotationValue(ODataEntityReferenceLinks links)
		{
			Uri uri = base.ReadAndValidateAnnotationStringValueAsUri("odata.nextLink");
			links.NextPageLink = uri;
		}

		/// <summary>
		/// Reads the value of an entity reference links count annotation.
		/// </summary>
		/// <param name="links">The entity reference links to read the count value for; the value of the count will be assigned to this instance.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the instance annotation
		/// Post-Condition: JsonNodeType.EndObject              The end of the entity reference links object
		///                 JsonNodeType.Property               The next property after the instance annotation
		/// </remarks>
		// Token: 0x06000B39 RID: 2873 RVA: 0x000256EC File Offset: 0x000238EC
		private void ReadEntityReferenceCountAnnotationValue(ODataEntityReferenceLinks links)
		{
			links.Count = new long?(base.ReadAndValidateAnnotationStringValueAsLong("odata.count"));
		}

		/// <summary>
		/// Read an entity reference link.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to check for duplicate properties and 
		/// duplicate annotations; this is a separate instance per entity reference link.</param>
		/// <param name="topLevel">true if we are reading a singleton entity reference link at the top level; false if we are reading 
		/// an entity reference link as part of a collection of entity reference links.</param>
		/// <returns>An instance of <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> which was read.</returns>
		/// <remarks>
		/// Pre-Condition:  StartObject     when the entity reference link is part of a collection
		///                 Property        the first property in the entity reference link (for a top-level link)
		///                 EndObject       the end object node of an entity reference link (for a top-level link)
		/// Post-Condition: EndInput        for a top-level object
		///                 EndArray        for the last link in a collection of links
		///                 Any             for the first node of the next link in a collection of links
		/// </remarks>
		// Token: 0x06000B3A RID: 2874 RVA: 0x00025828 File Offset: 0x00023A28
		private ODataEntityReferenceLink ReadSingleEntityReferenceLink(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool topLevel)
		{
			ODataJsonLightEntityReferenceLinkDeserializer.<>c__DisplayClass12 CS$<>8__locals1 = new ODataJsonLightEntityReferenceLinkDeserializer.<>c__DisplayClass12();
			CS$<>8__locals1.<>4__this = this;
			if (!topLevel)
			{
				if (base.JsonReader.NodeType != JsonNodeType.StartObject)
				{
					throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkMustBeObjectValue(base.JsonReader.NodeType));
				}
				base.JsonReader.ReadStartObject();
			}
			ODataJsonLightEntityReferenceLinkDeserializer.<>c__DisplayClass12 CS$<>8__locals2 = CS$<>8__locals1;
			ODataEntityReferenceLink[] array = new ODataEntityReferenceLink[1];
			CS$<>8__locals2.entityReferenceLink = array;
			Func<string, object> func = delegate(string annotationName)
			{
				throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLink(annotationName));
			};
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				base.ProcessProperty(duplicatePropertyNamesChecker, func, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
					{
						if (string.CompareOrdinal("url", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyInEntityReferenceLink(propertyName, "url"));
						}
						if (CS$<>8__locals1.entityReferenceLink[0] != null)
						{
							throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_MultipleUriPropertiesInEntityReferenceLink("url"));
						}
						string text = CS$<>8__locals1.<>4__this.JsonReader.ReadStringValue("url");
						if (text == null)
						{
							throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkUrlCannotBeNull("url"));
						}
						CS$<>8__locals1.entityReferenceLink[0] = new ODataEntityReferenceLink
						{
							Url = CS$<>8__locals1.<>4__this.ProcessUriFromPayload(text)
						};
						ReaderValidationUtils.ValidateEntityReferenceLink(CS$<>8__locals1.entityReferenceLink[0]);
						return;
					}
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidAnnotationInEntityReferenceLink(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidAnnotationInEntityReferenceLink(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						CS$<>8__locals1.<>4__this.JsonReader.SkipValue();
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightEntityReferenceLinkDeserializer_ReadSingleEntityReferenceLink));
					}
				});
			}
			if (CS$<>8__locals1.entityReferenceLink[0] == null)
			{
				throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_MissingEntityReferenceLinkProperty("url"));
			}
			base.JsonReader.ReadEndObject();
			return CS$<>8__locals1.entityReferenceLink[0];
		}
	}
}
