using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight deserializer for entries and feeds.
	/// </summary>
	// Token: 0x0200018D RID: 397
	internal sealed class ODataJsonLightEntryAndFeedDeserializer : ODataJsonLightPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x06000B44 RID: 2884 RVA: 0x00025BE6 File Offset: 0x00023DE6
		internal ODataJsonLightEntryAndFeedDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
			this.annotationGroupDeserializer = new JsonLightAnnotationGroupDeserializer(jsonLightInputContext);
		}

		/// <summary>
		/// Reads the start of the JSON array for the content of the feed.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartArray:    The start of the feed property array; this method will fail if the node is anything else.
		/// Post-Condition: JsonNodeType.StartObject:   The first item in the feed
		///                 JsonNodeType.EndArray:      The end of the feed
		/// </remarks>
		// Token: 0x06000B45 RID: 2885 RVA: 0x00025BFC File Offset: 0x00023DFC
		internal void ReadFeedContentStart()
		{
			if (base.JsonReader.NodeType != JsonNodeType.StartArray)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_CannotReadFeedContentStart(base.JsonReader.NodeType));
			}
			base.JsonReader.ReadStartArray();
			if (base.JsonReader.NodeType != JsonNodeType.EndArray && base.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_InvalidNodeTypeForItemsInFeed(base.JsonReader.NodeType));
			}
		}

		/// <summary>
		/// Reads the end of the array containing the feed content.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndArray
		/// Post-Condition: JsonNodeType.Property   if the feed is part of an expanded navigation link and there are more properties in the object
		///                 JsonNodeType.EndObject  if the feed is a top-level feed or the expanded navigation link is the last property of the payload
		/// </remarks>
		// Token: 0x06000B46 RID: 2886 RVA: 0x00025C74 File Offset: 0x00023E74
		internal void ReadFeedContentEnd()
		{
			base.JsonReader.ReadEndArray();
		}

		/// <summary>
		/// Reads the entry type name annotation (odata.type)
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property          The first property after the odata.metadata in the entry object.
		///                 JsonNodeType.EndObject         End of the entry object.
		/// Post-Condition: JsonNodeType.Property          The property after the odata.type (if there was any), or the property on which the method was called.
		///                 JsonNodeType.EndObject         End of the entry object.
		///
		/// This method fills the ODataEntry.TypeName property if the type name is found in the payload.
		/// </remarks>
		// Token: 0x06000B47 RID: 2887 RVA: 0x00025C84 File Offset: 0x00023E84
		internal void ReadEntryTypeName(IODataJsonLightReaderEntryState entryState)
		{
			if (base.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("odata.type", base.JsonReader.GetPropertyName()) == 0)
			{
				if (!string.IsNullOrEmpty(entryState.Entry.TypeName))
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_EntryTypeAlreadySpecified);
				}
				base.JsonReader.Read();
				entryState.Entry.TypeName = base.ReadODataTypeAnnotationValue();
			}
		}

		/// <summary>
		/// Reads the content of an entry until a navigation link is detected.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <returns>A reader navigation link info representing the navigation link detected while reading the entry contents; null if no navigation link was detected.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property               The property to read
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// Post-Condition: JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		///                 JsonNodeType.Property               If we've read a deferred link (this is the property after the deferred link)
		///                 JsonNodeType.StartObject            Expanded entry
		///                 JsonNodeType.StartArray             Expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null
		/// </remarks>
		// Token: 0x06000B48 RID: 2888 RVA: 0x00025DBC File Offset: 0x00023FBC
		internal ODataJsonLightReaderNavigationLinkInfo ReadEntryContent(IODataJsonLightReaderEntryState entryState)
		{
			ODataJsonLightReaderNavigationLinkInfo navigationLinkInfo = null;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				base.ProcessProperty(entryState.DuplicatePropertyNamesChecker, new Func<string, object>(this.ReadEntryPropertyAnnotationValue), delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						break;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
						entryState.AnyPropertyFound = true;
						navigationLinkInfo = this.ReadEntryPropertyWithValue(entryState, propertyName);
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						entryState.AnyPropertyFound = true;
						navigationLinkInfo = this.ReadEntryPropertyWithoutValue(entryState, propertyName);
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
					{
						object obj = this.ReadEntryInstanceAnnotation(propertyName, entryState.AnyPropertyFound, true, entryState.DuplicatePropertyNamesChecker);
						this.ApplyEntryInstanceAnnotation(entryState, propertyName, obj);
						return;
					}
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						this.ReadMetadataReferencePropertyValue(entryState, propertyName);
						break;
					default:
						return;
					}
				});
				if (navigationLinkInfo != null)
				{
					break;
				}
			}
			return navigationLinkInfo;
		}

		/// <summary>
		/// Validates entry metadata.
		/// </summary>
		/// <param name="entryState">The entry state to use.</param>
		// Token: 0x06000B49 RID: 2889 RVA: 0x00025E34 File Offset: 0x00024034
		internal void ValidateEntryMetadata(IODataJsonLightReaderEntryState entryState)
		{
			ODataEntry entry = entryState.Entry;
			if (entry != null)
			{
				IEdmEntityType entityType = entryState.EntityType;
				if (!base.ReadingResponse && base.Model.HasDefaultStream(entityType) && entry.MediaResource == null)
				{
					ODataStreamReferenceValue mediaResource = entry.MediaResource;
					ODataJsonLightReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
					this.SetEntryMediaResource(entryState, mediaResource);
				}
				bool flag = base.UseDefaultFormatBehavior || base.UseServerFormatBehavior;
				ValidationUtils.ValidateEntryMetadataResource(entry, entityType, base.Model, flag);
			}
		}

		/// <summary>
		/// Reads the feed instance annotations for a top-level feed.
		/// </summary>
		/// <param name="feed">The <see cref="T:Microsoft.Data.OData.ODataFeed" /> to read the instance annotations for.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker for the top-level scope.</param>
		/// <param name="forFeedStart">true when parsing the instance annotations before the feed property; 
		/// false when parsing the instance annotations after the feed property.</param>
		/// <param name="readAllFeedProperties">true if we should scan ahead for the annotations and ignore the actual data properties (used with
		/// the reordering reader); otherwise false.</param>
		// Token: 0x06000B4A RID: 2890 RVA: 0x00025FD8 File Offset: 0x000241D8
		internal void ReadTopLevelFeedAnnotations(ODataFeed feed, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool forFeedStart, bool readAllFeedProperties)
		{
			bool buffering = false;
			try
			{
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					bool foundValueProperty = false;
					if (!forFeedStart && readAllFeedProperties)
					{
						duplicatePropertyNamesChecker = new DuplicatePropertyNamesChecker(true, base.JsonLightInputContext.ReadingResponse);
					}
					base.ProcessProperty(duplicatePropertyNamesChecker, new Func<string, object>(base.ReadTypePropertyAnnotationValue), delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParseResult, string propertyName)
					{
						switch (propertyParseResult)
						{
						case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
							return;
						case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
							if (string.CompareOrdinal("value", propertyName) != 0)
							{
								throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_InvalidPropertyInTopLevelFeed(propertyName, "value"));
							}
							if (readAllFeedProperties)
							{
								this.JsonReader.StartBuffering();
								buffering = true;
								this.JsonReader.SkipValue();
								return;
							}
							foundValueProperty = true;
							return;
						case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
							throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_InvalidPropertyAnnotationInTopLevelFeed(propertyName));
						case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
							if (forFeedStart || !readAllFeedProperties)
							{
								this.ReadAndApplyFeedInstanceAnnotationValue(propertyName, feed, duplicatePropertyNamesChecker);
								return;
							}
							this.JsonReader.SkipValue();
							return;
						case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
						default:
							throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightEntryAndFeedDeserializer_ReadTopLevelFeedAnnotations));
						}
					});
					if (foundValueProperty)
					{
						return;
					}
				}
			}
			finally
			{
				if (buffering)
				{
					base.JsonReader.StopBuffering();
				}
			}
			if (forFeedStart && !readAllFeedProperties)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_ExpectedFeedPropertyNotFound("value"));
			}
		}

		/// <summary>
		/// Reads a value of property annotation on the entry level.
		/// </summary>
		/// <param name="propertyAnnotationName">The name of the property annotation to read.</param>
		/// <returns>The value of the property annotation.</returns>
		/// <remarks>
		/// This method should read the property annotation value and return a representation of the value which will be later
		/// consumed by the entry reading code.
		///
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the property annotation property
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		/// Post-Condition: JsonNodeType.EndObject              The end of the entry object
		///                 JsonNodeType.Property               The next property after the property annotation
		/// </remarks>
		// Token: 0x06000B4B RID: 2891 RVA: 0x000260D8 File Offset: 0x000242D8
		internal object ReadEntryPropertyAnnotationValue(string propertyAnnotationName)
		{
			string text;
			if (base.TryReadODataTypeAnnotationValue(propertyAnnotationName, out text))
			{
				return text;
			}
			switch (propertyAnnotationName)
			{
			case "odata.navigationLinkUrl":
			case "odata.associationLinkUrl":
			case "odata.nextLink":
			case "odata.mediaEditLink":
			case "odata.mediaReadLink":
				return base.ReadAndValidateAnnotationStringValueAsUri(propertyAnnotationName);
			case "odata.mediaETag":
			case "odata.mediaContentType":
				return base.ReadAndValidateAnnotationStringValue(propertyAnnotationName);
			case "odata.bind":
			{
				if (base.JsonReader.NodeType != JsonNodeType.StartArray)
				{
					return new ODataEntityReferenceLink
					{
						Url = base.ReadAndValidateAnnotationStringValueAsUri("odata.bind")
					};
				}
				LinkedList<ODataEntityReferenceLink> linkedList = new LinkedList<ODataEntityReferenceLink>();
				base.JsonReader.Read();
				while (base.JsonReader.NodeType != JsonNodeType.EndArray)
				{
					linkedList.AddLast(new ODataEntityReferenceLink
					{
						Url = base.ReadAndValidateAnnotationStringValueAsUri("odata.bind")
					});
				}
				base.JsonReader.Read();
				if (linkedList.Count == 0)
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_EmptyBindArray("odata.bind"));
				}
				return linkedList;
			}
			}
			throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyAnnotationName));
		}

		/// <summary>
		/// Reads an annotation group if one exists, and updates the given entry with the annotations from the annotation group.
		/// </summary>
		/// <param name="entryState">The state for the entry which should get the annotations.</param>
		// Token: 0x06000B4C RID: 2892 RVA: 0x00026278 File Offset: 0x00024478
		internal void ApplyAnnotationGroupIfPresent(IODataJsonLightReaderEntryState entryState)
		{
			ODataJsonLightAnnotationGroup odataJsonLightAnnotationGroup = this.annotationGroupDeserializer.ReadAnnotationGroup(new Func<string, object>(this.ReadEntryPropertyAnnotationValue), (string annotationName, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker) => this.ReadEntryInstanceAnnotation(annotationName, false, false, duplicatePropertyNamesChecker));
			this.ApplyAnnotationGroup(entryState, odataJsonLightAnnotationGroup);
		}

		/// <summary>
		/// Reads instance annotation in the entry object.
		/// </summary>
		/// <param name="annotationName">The name of the instance annotation found.</param>
		/// <param name="anyPropertyFound">true if a non-annotation property has already been encountered.</param>
		/// <param name="typeAnnotationFound">true if the 'odata.type' annotation has already been encountered, or should have been by now.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker for the entry being read.</param>
		/// <returns>The value of the annotation.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the instance annotation property
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		/// Post-Condition: JsonNodeType.EndObject              The end of the entry object
		///                 JsonNodeType.Property               The next property after the instance annotation
		/// </remarks>
		// Token: 0x06000B4D RID: 2893 RVA: 0x000262B4 File Offset: 0x000244B4
		internal object ReadEntryInstanceAnnotation(string annotationName, bool anyPropertyFound, bool typeAnnotationFound, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			switch (annotationName)
			{
			case "odata.type":
				if (!typeAnnotationFound)
				{
					return base.ReadODataTypeAnnotationValue();
				}
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_EntryTypeAnnotationNotFirst);
			case "odata.id":
				if (anyPropertyFound)
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_EntryInstanceAnnotationPrecededByProperty(annotationName));
				}
				return base.ReadAndValidateAnnotationStringValue(annotationName);
			case "odata.etag":
				if (anyPropertyFound)
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_EntryInstanceAnnotationPrecededByProperty(annotationName));
				}
				return base.ReadAndValidateAnnotationStringValue(annotationName);
			case "odata.editLink":
			case "odata.readLink":
			case "odata.mediaEditLink":
			case "odata.mediaReadLink":
				return base.ReadAndValidateAnnotationStringValueAsUri(annotationName);
			case "odata.mediaContentType":
			case "odata.mediaETag":
				return base.ReadAndValidateAnnotationStringValue(annotationName);
			case "odata.annotationGroup":
			case "odata.annotationGroupReference":
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_EncounteredAnnotationGroupInUnexpectedPosition);
			}
			ODataAnnotationNames.ValidateIsCustomAnnotationName(annotationName);
			return this.ReadCustomInstanceAnnotationValue(duplicatePropertyNamesChecker, annotationName);
		}

		/// <summary>
		/// Reads instance annotation in the entry object.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="annotationName">The name of the instance annotation found.</param>
		/// <param name="annotationValue">The value of the annotation.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the instance annotation property
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		/// Post-Condition: JsonNodeType.EndObject              The end of the entry object
		///                 JsonNodeType.Property               The next property after the instance annotation
		/// </remarks>
		// Token: 0x06000B4E RID: 2894 RVA: 0x00026420 File Offset: 0x00024620
		internal void ApplyEntryInstanceAnnotation(IODataJsonLightReaderEntryState entryState, string annotationName, object annotationValue)
		{
			ODataEntry entry = entryState.Entry;
			ODataStreamReferenceValue mediaResource = entry.MediaResource;
			switch (annotationName)
			{
			case "odata.type":
				entry.TypeName = (string)annotationValue;
				goto IL_01C1;
			case "odata.id":
				entry.Id = (string)annotationValue;
				goto IL_01C1;
			case "odata.etag":
				entry.ETag = (string)annotationValue;
				goto IL_01C1;
			case "odata.editLink":
				entry.EditLink = (Uri)annotationValue;
				goto IL_01C1;
			case "odata.readLink":
				entry.ReadLink = (Uri)annotationValue;
				goto IL_01C1;
			case "odata.mediaEditLink":
				ODataJsonLightReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
				mediaResource.EditLink = (Uri)annotationValue;
				goto IL_01C1;
			case "odata.mediaReadLink":
				ODataJsonLightReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
				mediaResource.ReadLink = (Uri)annotationValue;
				goto IL_01C1;
			case "odata.mediaContentType":
				ODataJsonLightReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
				mediaResource.ContentType = (string)annotationValue;
				goto IL_01C1;
			case "odata.mediaETag":
				ODataJsonLightReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
				mediaResource.ETag = (string)annotationValue;
				goto IL_01C1;
			case "odata.annotationGroup":
			case "odata.annotationGroupReference":
				goto IL_01C1;
			}
			ODataAnnotationNames.ValidateIsCustomAnnotationName(annotationName);
			entry.InstanceAnnotations.Add(new ODataInstanceAnnotation(annotationName, annotationValue.ToODataValue()));
			IL_01C1:
			if (mediaResource != null && entry.MediaResource == null)
			{
				this.SetEntryMediaResource(entryState, mediaResource);
			}
		}

		/// <summary>
		/// Reads the value of the instance annotation.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker instance.</param>
		/// <param name="name">The name of the instance annotation.</param>
		/// <returns>Returns the value of the instance annotation.</returns>
		// Token: 0x06000B4F RID: 2895 RVA: 0x00026604 File Offset: 0x00024804
		internal object ReadCustomInstanceAnnotationValue(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, string name)
		{
			Dictionary<string, object> odataPropertyAnnotations = duplicatePropertyNamesChecker.GetODataPropertyAnnotations(name);
			string text = null;
			object obj;
			if (odataPropertyAnnotations != null && odataPropertyAnnotations.TryGetValue("odata.type", out obj))
			{
				text = (string)obj;
			}
			IEdmTypeReference edmTypeReference = MetadataUtils.LookupTypeOfValueTerm(name, base.Model);
			return base.ReadNonEntityValue(text, edmTypeReference, null, null, false, false, false, name);
		}

		/// <summary>
		/// Reads the value of a feed annotation (count or next link).
		/// </summary>
		/// <param name="annotationName">The name of the annotation found.</param>
		/// <param name="feed">The feed to read the annotation for; if non-null, the annotation value will be assigned to the feed.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker instance.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the annotation
		/// Post-Condition: JsonNodeType.EndObject              The end of the feed object
		///                 JsonNodeType.Property               The next annotation after the current annotation
		/// </remarks>
		// Token: 0x06000B50 RID: 2896 RVA: 0x00026654 File Offset: 0x00024854
		internal void ReadAndApplyFeedInstanceAnnotationValue(string annotationName, ODataFeed feed, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			if (annotationName != null)
			{
				if (annotationName == "odata.count")
				{
					feed.Count = new long?(base.ReadAndValidateAnnotationStringValueAsLong("odata.count"));
					return;
				}
				if (annotationName == "odata.nextLink")
				{
					feed.NextPageLink = base.ReadAndValidateAnnotationStringValueAsUri("odata.nextLink");
					return;
				}
				if (annotationName == "odata.deltaLink")
				{
					feed.DeltaLink = base.ReadAndValidateAnnotationStringValueAsUri("odata.deltaLink");
					return;
				}
			}
			ODataAnnotationNames.ValidateIsCustomAnnotationName(annotationName);
			object obj = this.ReadCustomInstanceAnnotationValue(duplicatePropertyNamesChecker, annotationName);
			feed.InstanceAnnotations.Add(new ODataInstanceAnnotation(annotationName, obj.ToODataValue()));
		}

		/// <summary>
		/// Reads entry property which doesn't have value, just annotations.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="propertyName">The name of the property read.</param>
		/// <returns>A reader navigation link info representing the navigation link detected while reading the entry contents; null if no navigation link was detected.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndObject              The end of the entry object.
		///                 JsonNodeType.Property               The property after the one we're to read.
		/// Post-Condition: JsonNodeType.EndObject              This method doesn't move the reader.
		///                 JsonNodeType.Property               
		/// </remarks>
		// Token: 0x06000B51 RID: 2897 RVA: 0x000266F0 File Offset: 0x000248F0
		internal ODataJsonLightReaderNavigationLinkInfo ReadEntryPropertyWithoutValue(IODataJsonLightReaderEntryState entryState, string propertyName)
		{
			ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = null;
			IEdmEntityType entityType = entryState.EntityType;
			IEdmProperty edmProperty = ReaderValidationUtils.FindDefinedProperty(propertyName, entityType);
			if (edmProperty != null)
			{
				IEdmNavigationProperty edmNavigationProperty = edmProperty as IEdmNavigationProperty;
				if (edmNavigationProperty != null)
				{
					if (base.ReadingResponse)
					{
						odataJsonLightReaderNavigationLinkInfo = ODataJsonLightEntryAndFeedDeserializer.ReadDeferredNavigationLink(entryState, propertyName, edmNavigationProperty);
					}
					else
					{
						odataJsonLightReaderNavigationLinkInfo = (edmNavigationProperty.Type.IsCollection() ? ODataJsonLightEntryAndFeedDeserializer.ReadEntityReferenceLinksForCollectionNavigationLinkInRequest(entryState, edmNavigationProperty, false) : ODataJsonLightEntryAndFeedDeserializer.ReadEntityReferenceLinkForSingletonNavigationLinkInRequest(entryState, edmNavigationProperty, false));
						if (!odataJsonLightReaderNavigationLinkInfo.HasEntityReferenceLink)
						{
							throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_NavigationPropertyWithoutValueAndEntityReferenceLink(propertyName, "odata.bind"));
						}
					}
					entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNamesOnNavigationLinkStart(odataJsonLightReaderNavigationLinkInfo.NavigationLink);
				}
				else
				{
					IEdmTypeReference type = edmProperty.Type;
					if (!type.IsStream())
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_PropertyWithoutValueWithWrongType(propertyName, type.ODataFullName()));
					}
					ODataStreamReferenceValue odataStreamReferenceValue = this.ReadStreamPropertyValue(entryState, propertyName);
					ODataJsonLightEntryAndFeedDeserializer.AddEntryProperty(entryState, edmProperty.Name, odataStreamReferenceValue);
				}
			}
			else
			{
				odataJsonLightReaderNavigationLinkInfo = this.ReadUndeclaredProperty(entryState, propertyName, false);
			}
			return odataJsonLightReaderNavigationLinkInfo;
		}

		/// <summary>
		/// Reads any next link annotation immediately after the end of a feed.
		/// </summary>
		/// <param name="feed">The feed being read.</param>
		/// <param name="expandedNavigationLinkInfo">The information about the expanded link. This must be non-null if we're reading an expanded feed, and must be null if we're reading a top-level feed.</param>
		/// <param name="duplicatePropertyNamesChecker">The top-level duplicate property names checker, if we're reading a top-level feed.</param>
		// Token: 0x06000B52 RID: 2898 RVA: 0x000267C8 File Offset: 0x000249C8
		internal void ReadNextLinkAnnotationAtFeedEnd(ODataFeed feed, ODataJsonLightReaderNavigationLinkInfo expandedNavigationLinkInfo, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			if (expandedNavigationLinkInfo != null)
			{
				this.ReadExpandedFeedAnnotationsAtFeedEnd(feed, expandedNavigationLinkInfo);
				return;
			}
			bool flag = base.JsonReader is ReorderingJsonReader;
			this.ReadTopLevelFeedAnnotations(feed, duplicatePropertyNamesChecker, false, flag);
		}

		/// <summary>
		/// Reads the information of a deferred link.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="navigationPropertyName">The name of the navigation property for which to read the deferred link.</param>
		/// <param name="navigationProperty">The navigation property for which to read the deferred link. This can be null.</param>
		/// <returns>Returns the navigation link info for the deferred navigation link read.</returns>
		/// <remarks>
		/// This method doesn't move the reader.
		/// </remarks>
		// Token: 0x06000B53 RID: 2899 RVA: 0x000267FC File Offset: 0x000249FC
		private static ODataJsonLightReaderNavigationLinkInfo ReadDeferredNavigationLink(IODataJsonLightReaderEntryState entryState, string navigationPropertyName, IEdmNavigationProperty navigationProperty)
		{
			ODataNavigationLink odataNavigationLink = new ODataNavigationLink
			{
				Name = navigationPropertyName,
				IsCollection = ((navigationProperty == null) ? null : new bool?(navigationProperty.Type.IsCollection()))
			};
			Dictionary<string, object> odataPropertyAnnotations = entryState.DuplicatePropertyNamesChecker.GetODataPropertyAnnotations(odataNavigationLink.Name);
			if (odataPropertyAnnotations != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in odataPropertyAnnotations)
				{
					string key;
					if ((key = keyValuePair.Key) != null)
					{
						if (key == "odata.navigationLinkUrl")
						{
							odataNavigationLink.Url = (Uri)keyValuePair.Value;
							continue;
						}
						if (key == "odata.associationLinkUrl")
						{
							odataNavigationLink.AssociationLinkUrl = (Uri)keyValuePair.Value;
							continue;
						}
					}
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_UnexpectedDeferredLinkPropertyAnnotation(odataNavigationLink.Name, keyValuePair.Key));
				}
			}
			return ODataJsonLightReaderNavigationLinkInfo.CreateDeferredLinkInfo(odataNavigationLink, navigationProperty);
		}

		/// <summary>
		/// Reads expanded entry navigation link.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="navigationProperty">The navigation property for which to read the expanded link.</param>
		/// <returns>The navigation link info for the expanded link read.</returns>
		/// <remarks>
		/// This method doesn't move the reader.
		/// </remarks>
		// Token: 0x06000B54 RID: 2900 RVA: 0x00026904 File Offset: 0x00024B04
		private static ODataJsonLightReaderNavigationLinkInfo ReadExpandedEntryNavigationLink(IODataJsonLightReaderEntryState entryState, IEdmNavigationProperty navigationProperty)
		{
			ODataNavigationLink odataNavigationLink = new ODataNavigationLink
			{
				Name = navigationProperty.Name,
				IsCollection = new bool?(false)
			};
			Dictionary<string, object> odataPropertyAnnotations = entryState.DuplicatePropertyNamesChecker.GetODataPropertyAnnotations(odataNavigationLink.Name);
			if (odataPropertyAnnotations != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in odataPropertyAnnotations)
				{
					string key;
					if ((key = keyValuePair.Key) != null)
					{
						if (key == "odata.navigationLinkUrl")
						{
							odataNavigationLink.Url = (Uri)keyValuePair.Value;
							continue;
						}
						if (key == "odata.associationLinkUrl")
						{
							odataNavigationLink.AssociationLinkUrl = (Uri)keyValuePair.Value;
							continue;
						}
					}
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_UnexpectedExpandedSingletonNavigationLinkPropertyAnnotation(odataNavigationLink.Name, keyValuePair.Key));
				}
			}
			return ODataJsonLightReaderNavigationLinkInfo.CreateExpandedEntryLinkInfo(odataNavigationLink, navigationProperty);
		}

		/// <summary>
		/// Reads expanded feed navigation link.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="navigationProperty">The navigation property for which to read the expanded link.</param>
		/// <returns>The navigation link info for the expanded link read.</returns>
		/// <remarks>
		/// This method doesn't move the reader.
		/// </remarks>
		// Token: 0x06000B55 RID: 2901 RVA: 0x000269F8 File Offset: 0x00024BF8
		private static ODataJsonLightReaderNavigationLinkInfo ReadExpandedFeedNavigationLink(IODataJsonLightReaderEntryState entryState, IEdmNavigationProperty navigationProperty)
		{
			ODataNavigationLink odataNavigationLink = new ODataNavigationLink
			{
				Name = navigationProperty.Name,
				IsCollection = new bool?(true)
			};
			ODataFeed odataFeed = new ODataFeed();
			Dictionary<string, object> odataPropertyAnnotations = entryState.DuplicatePropertyNamesChecker.GetODataPropertyAnnotations(odataNavigationLink.Name);
			if (odataPropertyAnnotations != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in odataPropertyAnnotations)
				{
					string key;
					if ((key = keyValuePair.Key) != null)
					{
						if (key == "odata.navigationLinkUrl")
						{
							odataNavigationLink.Url = (Uri)keyValuePair.Value;
							continue;
						}
						if (key == "odata.associationLinkUrl")
						{
							odataNavigationLink.AssociationLinkUrl = (Uri)keyValuePair.Value;
							continue;
						}
						if (key == "odata.nextLink")
						{
							odataFeed.NextPageLink = (Uri)keyValuePair.Value;
							continue;
						}
						if (!(key == "odata.deltaLink"))
						{
						}
					}
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_UnexpectedExpandedCollectionNavigationLinkPropertyAnnotation(odataNavigationLink.Name, keyValuePair.Key));
				}
			}
			return ODataJsonLightReaderNavigationLinkInfo.CreateExpandedFeedLinkInfo(odataNavigationLink, navigationProperty, odataFeed);
		}

		/// <summary>
		/// Reads entity reference link for a singleton navigation link in request.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <param name="isExpanded">true if the navigation link is expanded.</param>
		/// <returns>The navigation link info for the entity reference link read.</returns>
		/// <remarks>
		/// This method doesn't move the reader.
		/// </remarks>
		// Token: 0x06000B56 RID: 2902 RVA: 0x00026B2C File Offset: 0x00024D2C
		private static ODataJsonLightReaderNavigationLinkInfo ReadEntityReferenceLinkForSingletonNavigationLinkInRequest(IODataJsonLightReaderEntryState entryState, IEdmNavigationProperty navigationProperty, bool isExpanded)
		{
			ODataNavigationLink odataNavigationLink = new ODataNavigationLink
			{
				Name = navigationProperty.Name,
				IsCollection = new bool?(false)
			};
			Dictionary<string, object> odataPropertyAnnotations = entryState.DuplicatePropertyNamesChecker.GetODataPropertyAnnotations(odataNavigationLink.Name);
			ODataEntityReferenceLink odataEntityReferenceLink = null;
			if (odataPropertyAnnotations != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in odataPropertyAnnotations)
				{
					string key;
					if ((key = keyValuePair.Key) == null || !(key == "odata.bind"))
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_UnexpectedNavigationLinkInRequestPropertyAnnotation(odataNavigationLink.Name, keyValuePair.Key, "odata.bind"));
					}
					LinkedList<ODataEntityReferenceLink> linkedList = keyValuePair.Value as LinkedList<ODataEntityReferenceLink>;
					if (linkedList != null)
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_ArrayValueForSingletonBindPropertyAnnotation(odataNavigationLink.Name, "odata.bind"));
					}
					if (isExpanded)
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_SingletonNavigationPropertyWithBindingAndValue(odataNavigationLink.Name, "odata.bind"));
					}
					odataEntityReferenceLink = (ODataEntityReferenceLink)keyValuePair.Value;
				}
			}
			return ODataJsonLightReaderNavigationLinkInfo.CreateSingletonEntityReferenceLinkInfo(odataNavigationLink, navigationProperty, odataEntityReferenceLink, isExpanded);
		}

		/// <summary>
		/// Reads entity reference links for a collection navigation link in request.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <param name="isExpanded">true if the navigation link is expanded.</param>
		/// <returns>The navigation link info for the entity reference links read.</returns>
		/// <remarks>
		/// This method doesn't move the reader.
		/// </remarks>
		// Token: 0x06000B57 RID: 2903 RVA: 0x00026C48 File Offset: 0x00024E48
		private static ODataJsonLightReaderNavigationLinkInfo ReadEntityReferenceLinksForCollectionNavigationLinkInRequest(IODataJsonLightReaderEntryState entryState, IEdmNavigationProperty navigationProperty, bool isExpanded)
		{
			ODataNavigationLink odataNavigationLink = new ODataNavigationLink
			{
				Name = navigationProperty.Name,
				IsCollection = new bool?(true)
			};
			Dictionary<string, object> odataPropertyAnnotations = entryState.DuplicatePropertyNamesChecker.GetODataPropertyAnnotations(odataNavigationLink.Name);
			LinkedList<ODataEntityReferenceLink> linkedList = null;
			if (odataPropertyAnnotations != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in odataPropertyAnnotations)
				{
					string key;
					if ((key = keyValuePair.Key) == null || !(key == "odata.bind"))
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_UnexpectedNavigationLinkInRequestPropertyAnnotation(odataNavigationLink.Name, keyValuePair.Key, "odata.bind"));
					}
					ODataEntityReferenceLink odataEntityReferenceLink = keyValuePair.Value as ODataEntityReferenceLink;
					if (odataEntityReferenceLink != null)
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_StringValueForCollectionBindPropertyAnnotation(odataNavigationLink.Name, "odata.bind"));
					}
					linkedList = (LinkedList<ODataEntityReferenceLink>)keyValuePair.Value;
				}
			}
			return ODataJsonLightReaderNavigationLinkInfo.CreateCollectionEntityReferenceLinksInfo(odataNavigationLink, navigationProperty, linkedList, isExpanded);
		}

		/// <summary>
		/// Adds a new property to an entry.
		/// </summary>
		/// <param name="entryState">The entry state for the entry to add the property to.</param>
		/// <param name="propertyName">The name of the property to add.</param>
		/// <param name="propertyValue">The value of the property to add.</param>
		/// <returns>The added ODataProperty.</returns>
		// Token: 0x06000B58 RID: 2904 RVA: 0x00026D48 File Offset: 0x00024F48
		private static ODataProperty AddEntryProperty(IODataJsonLightReaderEntryState entryState, string propertyName, object propertyValue)
		{
			ODataProperty odataProperty = new ODataProperty
			{
				Name = propertyName,
				Value = propertyValue
			};
			entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataProperty);
			ODataEntry entry = entryState.Entry;
			entry.Properties = entry.Properties.ConcatToReadOnlyEnumerable("Properties", odataProperty);
			return odataProperty;
		}

		/// <summary>
		/// Checks if there is a next link annotation immediately after an expanded feed, and reads and stores it if there is one. 
		/// We fail here if we encounter any other property annotation for the expanded navigation (since these should come before the property itself).
		/// </summary>
		/// <param name="feed">The feed that was just read.</param>
		/// <param name="expandedNavigationLinkInfo">The information for the current expanded navigation link being read.</param>
		// Token: 0x06000B59 RID: 2905 RVA: 0x00026D98 File Offset: 0x00024F98
		private void ReadExpandedFeedAnnotationsAtFeedEnd(ODataFeed feed, ODataJsonLightReaderNavigationLinkInfo expandedNavigationLinkInfo)
		{
			string text;
			string text2;
			while (base.JsonReader.NodeType == JsonNodeType.Property && ODataJsonLightDeserializer.TryParsePropertyAnnotation(base.JsonReader.GetPropertyName(), out text, out text2) && string.CompareOrdinal(text, expandedNavigationLinkInfo.NavigationLink.Name) == 0)
			{
				if (!base.ReadingResponse)
				{
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedPropertyAnnotation(text, text2));
				}
				base.JsonReader.Read();
				string text3;
				if ((text3 = text2) != null)
				{
					if (!(text3 == "odata.nextLink"))
					{
						if (!(text3 == "odata.count") && !(text3 == "odata.deltaLink"))
						{
						}
					}
					else
					{
						if (feed.NextPageLink != null)
						{
							throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_DuplicateExpandedFeedAnnotation("odata.nextLink", expandedNavigationLinkInfo.NavigationLink.Name));
						}
						feed.NextPageLink = base.ReadAndValidateAnnotationStringValueAsUri("odata.nextLink");
						continue;
					}
				}
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_UnexpectedPropertyAnnotationAfterExpandedFeed(text2, expandedNavigationLinkInfo.NavigationLink.Name));
			}
		}

		/// <summary>
		/// Applies the all the annotations from the given annotation group to an entry.
		/// </summary>
		/// <param name="entryState">The state for the entry which should get the annotations.</param>
		/// <param name="annotationGroup">The annotation group to apply.</param>
		// Token: 0x06000B5A RID: 2906 RVA: 0x00026E88 File Offset: 0x00025088
		private void ApplyAnnotationGroup(IODataJsonLightReaderEntryState entryState, ODataJsonLightAnnotationGroup annotationGroup)
		{
			if (annotationGroup != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in annotationGroup.Annotations)
				{
					string key = keyValuePair.Key;
					object value = keyValuePair.Value;
					string text;
					string text2;
					if (ODataJsonLightDeserializer.TryParsePropertyAnnotation(key, out text, out text2))
					{
						entryState.DuplicatePropertyNamesChecker.AddODataPropertyAnnotation(text, text2, value);
					}
					else
					{
						this.ApplyEntryInstanceAnnotation(entryState, key, value);
					}
				}
			}
		}

		/// <summary>
		/// Sets specified media resource on an entry and hooks up metadata builder.
		/// </summary>
		/// <param name="entryState">The entry state to use.</param>
		/// <param name="mediaResource">The media resource to set.</param>
		// Token: 0x06000B5B RID: 2907 RVA: 0x00026F0C File Offset: 0x0002510C
		private void SetEntryMediaResource(IODataJsonLightReaderEntryState entryState, ODataStreamReferenceValue mediaResource)
		{
			ODataEntry entry = entryState.Entry;
			ODataEntityMetadataBuilder entityMetadataBuilderForReader = base.MetadataContext.GetEntityMetadataBuilderForReader(entryState);
			mediaResource.SetMetadataBuilder(entityMetadataBuilderForReader, null);
			entry.MediaResource = mediaResource;
		}

		/// <summary>
		/// Reads entry property (which is neither instance nor property annotation) which has a value.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="propertyName">The name of the property read.</param>
		/// <returns>A reader navigation link info representing the navigation link detected while reading the entry contents; null if no navigation link was detected.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the property
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		/// Post-Condition: JsonNodeType.EndObject              The end of the entry object
		///                 JsonNodeType.Property               The next property after the property
		///                 JsonNodeType.StartObject            Expanded entry
		///                 JsonNodeType.StartArray             Expanded feed
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry
		/// </remarks>
		// Token: 0x06000B5C RID: 2908 RVA: 0x00026F3C File Offset: 0x0002513C
		private ODataJsonLightReaderNavigationLinkInfo ReadEntryPropertyWithValue(IODataJsonLightReaderEntryState entryState, string propertyName)
		{
			ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = null;
			IEdmEntityType entityType = entryState.EntityType;
			IEdmProperty edmProperty = ReaderValidationUtils.FindDefinedProperty(propertyName, entityType);
			if (edmProperty != null)
			{
				IEdmNavigationProperty edmNavigationProperty = edmProperty as IEdmNavigationProperty;
				if (edmNavigationProperty != null)
				{
					bool flag = edmNavigationProperty.Type.IsCollection();
					this.ValidateExpandedNavigationLinkPropertyValue(new bool?(flag));
					if (flag)
					{
						odataJsonLightReaderNavigationLinkInfo = (base.ReadingResponse ? ODataJsonLightEntryAndFeedDeserializer.ReadExpandedFeedNavigationLink(entryState, edmNavigationProperty) : ODataJsonLightEntryAndFeedDeserializer.ReadEntityReferenceLinksForCollectionNavigationLinkInRequest(entryState, edmNavigationProperty, true));
					}
					else
					{
						odataJsonLightReaderNavigationLinkInfo = (base.ReadingResponse ? ODataJsonLightEntryAndFeedDeserializer.ReadExpandedEntryNavigationLink(entryState, edmNavigationProperty) : ODataJsonLightEntryAndFeedDeserializer.ReadEntityReferenceLinkForSingletonNavigationLinkInRequest(entryState, edmNavigationProperty, true));
					}
					entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNamesOnNavigationLinkStart(odataJsonLightReaderNavigationLinkInfo.NavigationLink);
				}
				else
				{
					IEdmTypeReference type = edmProperty.Type;
					if (type.IsStream())
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_StreamPropertyWithValue(propertyName));
					}
					this.ReadEntryDataProperty(entryState, edmProperty, ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(entryState.DuplicatePropertyNamesChecker, propertyName));
				}
			}
			else
			{
				odataJsonLightReaderNavigationLinkInfo = this.ReadUndeclaredProperty(entryState, propertyName, true);
			}
			return odataJsonLightReaderNavigationLinkInfo;
		}

		/// <summary>
		/// Read an entry-level data property and check its version compliance. 
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="edmProperty">The EDM property of the property being read, or null if the property is an open property.</param>
		/// <param name="propertyTypeName">The type name specified for the property in property annotation, or null if no such type name is available.</param>
		/// <remarks>
		/// Pre-Condition:  The reader is positioned on the first node of the property value
		/// Post-Condition: JsonNodeType.Property:    the next property of the entry
		///                 JsonNodeType.EndObject:   the end-object node of the entry
		/// </remarks>
		// Token: 0x06000B5D RID: 2909 RVA: 0x00027010 File Offset: 0x00025210
		private void ReadEntryDataProperty(IODataJsonLightReaderEntryState entryState, IEdmProperty edmProperty, string propertyTypeName)
		{
			ODataNullValueBehaviorKind odataNullValueBehaviorKind = (base.ReadingResponse ? ODataNullValueBehaviorKind.Default : base.Model.NullValueReadBehaviorKind(edmProperty));
			object obj = base.ReadNonEntityValue(propertyTypeName, edmProperty.Type, null, null, odataNullValueBehaviorKind == ODataNullValueBehaviorKind.Default, false, false, edmProperty.Name);
			if (odataNullValueBehaviorKind != ODataNullValueBehaviorKind.IgnoreValue || obj != null)
			{
				ODataJsonLightEntryAndFeedDeserializer.AddEntryProperty(entryState, edmProperty.Name, obj);
			}
		}

		/// <summary>
		/// Read an open entity's undeclared property.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="owningStructuredType">The owning type of the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</param>
		/// <param name="propertyName">The name of the open property to read.</param>
		/// <param name="propertyWithValue">true if the property has a value, false if it doesn't.</param>
		/// <remarks>
		/// Pre-Condition:  The reader is positioned on the first node of the property value
		/// Post-Condition: JsonNodeType.Property:    the next property of the entry
		///                 JsonNodeType.EndObject:   the end-object node of the entry
		/// </remarks>
		// Token: 0x06000B5E RID: 2910 RVA: 0x00027068 File Offset: 0x00025268
		private void InnerReadOpenUndeclaredProperty(IODataJsonLightReaderEntryState entryState, IEdmStructuredType owningStructuredType, string propertyName, bool propertyWithValue)
		{
			if (!propertyWithValue)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_OpenPropertyWithoutValue(propertyName));
			}
			bool flag = false;
			string text = ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(entryState.DuplicatePropertyNamesChecker, propertyName);
			string text2 = base.TryReadOrPeekPayloadType(entryState.DuplicatePropertyNamesChecker, propertyName, flag);
			EdmTypeKind edmTypeKind;
			IEdmType edmType = ReaderValidationUtils.ResolvePayloadTypeName(base.Model, null, text2, EdmTypeKind.Complex, base.MessageReaderSettings.ReaderBehavior, base.Version, out edmTypeKind);
			IEdmTypeReference edmTypeReference = null;
			if (!string.IsNullOrEmpty(text2) && edmType != null)
			{
				EdmTypeKind edmTypeKind2;
				SerializationTypeNameAnnotation serializationTypeNameAnnotation;
				edmTypeReference = ReaderValidationUtils.ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind.None, null, null, text2, base.Model, base.MessageReaderSettings, base.Version, new Func<EdmTypeKind>(base.GetNonEntityValueKind), out edmTypeKind2, out serializationTypeNameAnnotation);
			}
			object obj = null;
			bool flag2 = ODataJsonLightPropertyAndValueDeserializer.IsKnownValueTypeForOpenEntityOrComplex(base.JsonReader.NodeType, base.JsonReader.Value, text2, edmTypeReference);
			bool flag5;
			if (flag2)
			{
				bool flag3 = true;
				if (ODataJsonReaderCoreUtils.TryReadNullValue(base.JsonReader, base.JsonLightInputContext, edmTypeReference, flag3, propertyName))
				{
					bool flag4 = false;
					if (flag4)
					{
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyWithPrimitiveNullValue("odata.null", "true"));
					}
					obj = null;
				}
				else
				{
					obj = base.ReadNonEntityValue(text, null, null, null, true, false, false, propertyName);
				}
				flag5 = true;
			}
			else if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
			{
				if (!string.IsNullOrEmpty(text2) && edmTypeReference == null)
				{
					throw new ODataException(Strings.ValidationUtils_UnrecognizedTypeName(text2));
				}
				if (string.IsNullOrEmpty(text2) && (base.JsonReader.NodeType == JsonNodeType.StartObject || base.JsonReader.NodeType == JsonNodeType.StartArray))
				{
					throw new ODataException(Strings.ReaderValidationUtils_ValueWithoutType);
				}
				throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, owningStructuredType.ODataFullName()));
			}
			else if (base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
			{
				StringBuilder stringBuilder = new StringBuilder();
				base.JsonReader.SkipValue(stringBuilder);
				obj = new ODataUntypedValue
				{
					RawJson = stringBuilder.ToString()
				};
				flag5 = true;
			}
			else
			{
				base.JsonReader.SkipValue();
				flag5 = false;
			}
			if (flag5)
			{
				ValidationUtils.ValidateOpenPropertyValue(propertyName, obj, base.MessageReaderSettings.UndeclaredPropertyBehaviorKinds);
				ODataProperty odataProperty = ODataJsonLightEntryAndFeedDeserializer.AddEntryProperty(entryState, propertyName, obj);
				bool flag6 = obj is ODataUntypedValue;
				if (flag6)
				{
					ODataJsonLightPropertyAndValueDeserializer.TryAttachRawAnnotationSetToPropertyValue(entryState.DuplicatePropertyNamesChecker, odataProperty);
				}
			}
		}

		/// <summary>
		/// Read an undeclared property. That is a property which is not declared by the model, but the owning type is not an open type.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="propertyName">The name of the open property to read.</param>
		/// <param name="propertyWithValue">true if the property has a value, false if it doesn't.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue:  propertyWithValue is true and the reader is positioned on the first node of the property value.
		///                 JsonNodeType.StartObject:
		///                 JsonNodeType.StartArray:
		///                 JsonNodeType.Property:        propertyWithValue is false and the reader is positioned on the node after the property.
		///                 JsonNodeType.EndObject:
		/// Post-Condition: JsonNodeType.Property:    the next property of the entry
		///                 JsonNodeType.EndObject:   the end-object node of the entry
		/// </remarks>
		/// <returns>A navigation link info instance if the propery read is a navigation link which should be reported to the caller.
		/// Otherwise null if the property was either ignored or read and added to the list of properties on the entry.</returns>
		// Token: 0x06000B5F RID: 2911 RVA: 0x00027284 File Offset: 0x00025484
		private ODataJsonLightReaderNavigationLinkInfo ReadUndeclaredProperty(IODataJsonLightReaderEntryState entryState, string propertyName, bool propertyWithValue)
		{
			if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty) && entryState.EntityType.IsOpen)
			{
				this.InnerReadOpenUndeclaredProperty(entryState, entryState.EntityType, propertyName, propertyWithValue);
				return null;
			}
			Dictionary<string, object> odataPropertyAnnotations = entryState.DuplicatePropertyNamesChecker.GetODataPropertyAnnotations(propertyName);
			if (odataPropertyAnnotations != null)
			{
				object obj;
				if (odataPropertyAnnotations.TryGetValue("odata.navigationLinkUrl", out obj) || odataPropertyAnnotations.TryGetValue("odata.associationLinkUrl", out obj))
				{
					if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty))
					{
						throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, entryState.EntityType.ODataFullName()));
					}
					ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = ODataJsonLightEntryAndFeedDeserializer.ReadDeferredNavigationLink(entryState, propertyName, null);
					entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNamesOnNavigationLinkStart(odataJsonLightReaderNavigationLinkInfo.NavigationLink);
					if (propertyWithValue)
					{
						if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
						{
							throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, entryState.EntityType.ODataFullName()));
						}
						this.ValidateExpandedNavigationLinkPropertyValue(null);
						base.JsonReader.SkipValue();
					}
					return odataJsonLightReaderNavigationLinkInfo;
				}
				else if (odataPropertyAnnotations.TryGetValue("odata.mediaEditLink", out obj) || odataPropertyAnnotations.TryGetValue("odata.mediaReadLink", out obj) || odataPropertyAnnotations.TryGetValue("odata.mediaContentType", out obj) || odataPropertyAnnotations.TryGetValue("odata.mediaETag", out obj))
				{
					if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty))
					{
						throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, entryState.EntityType.ODataFullName()));
					}
					if (propertyWithValue)
					{
						throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_StreamPropertyWithValue(propertyName));
					}
					ODataStreamReferenceValue odataStreamReferenceValue = this.ReadStreamPropertyValue(entryState, propertyName);
					ODataJsonLightEntryAndFeedDeserializer.AddEntryProperty(entryState, propertyName, odataStreamReferenceValue);
					return null;
				}
			}
			if (entryState.EntityType.IsOpen)
			{
				this.InnerReadOpenUndeclaredProperty(entryState, entryState.EntityType, propertyName, propertyWithValue);
				return null;
			}
			if (!propertyWithValue)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_PropertyWithoutValueWithUnknownType(propertyName));
			}
			if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
			{
				throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, entryState.EntityType.ODataFullName()));
			}
			ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(entryState.DuplicatePropertyNamesChecker, propertyName);
			if (base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
			{
				bool flag = false;
				object obj2 = base.InnerReadNonOpenUndeclaredProperty(entryState.DuplicatePropertyNamesChecker, propertyName, flag);
				ODataProperty odataProperty = ODataJsonLightEntryAndFeedDeserializer.AddEntryProperty(entryState, propertyName, obj2);
				ODataJsonLightPropertyAndValueDeserializer.TryAttachRawAnnotationSetToPropertyValue(entryState.DuplicatePropertyNamesChecker, odataProperty);
			}
			else
			{
				base.JsonReader.SkipValue();
			}
			return null;
		}

		/// <summary>
		/// Reads a stream property value from the property annotations.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="streamPropertyName">The name of the stream property to read the value for.</param>
		/// <returns>The newly created stream reference value.</returns>
		// Token: 0x06000B60 RID: 2912 RVA: 0x000274C0 File Offset: 0x000256C0
		private ODataStreamReferenceValue ReadStreamPropertyValue(IODataJsonLightReaderEntryState entryState, string streamPropertyName)
		{
			if (!base.ReadingResponse)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_StreamPropertyInRequest);
			}
			ODataVersionChecker.CheckStreamReferenceProperty(base.Version);
			ODataStreamReferenceValue odataStreamReferenceValue = new ODataStreamReferenceValue();
			Dictionary<string, object> odataPropertyAnnotations = entryState.DuplicatePropertyNamesChecker.GetODataPropertyAnnotations(streamPropertyName);
			if (odataPropertyAnnotations != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in odataPropertyAnnotations)
				{
					string key;
					if ((key = keyValuePair.Key) != null)
					{
						if (key == "odata.mediaEditLink")
						{
							odataStreamReferenceValue.EditLink = (Uri)keyValuePair.Value;
							continue;
						}
						if (key == "odata.mediaReadLink")
						{
							odataStreamReferenceValue.ReadLink = (Uri)keyValuePair.Value;
							continue;
						}
						if (key == "odata.mediaETag")
						{
							odataStreamReferenceValue.ETag = (string)keyValuePair.Value;
							continue;
						}
						if (key == "odata.mediaContentType")
						{
							odataStreamReferenceValue.ContentType = (string)keyValuePair.Value;
							continue;
						}
					}
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_UnexpectedStreamPropertyAnnotation(streamPropertyName, keyValuePair.Key));
				}
			}
			ODataEntityMetadataBuilder entityMetadataBuilderForReader = base.MetadataContext.GetEntityMetadataBuilderForReader(entryState);
			odataStreamReferenceValue.SetMetadataBuilder(entityMetadataBuilderForReader, streamPropertyName);
			return odataStreamReferenceValue;
		}

		/// <summary>
		/// Reads one operation for the entry being read.
		/// </summary>
		/// <param name="readerContext">The Json operation deserializer context.</param>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="metadataReferencePropertyName">The name of the metadata reference property being read.</param>
		/// <param name="insideArray">true if the operation value is inside an array, i.e. multiple targets for the operation; false otherwise.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject:   first node of the operation value.
		/// Post-Condition: JsonNodeType.Property:      the property after the current operation being read when there is one target for the operation.
		///                 JsonNodeType.StartObject:   the first node of the next operation value when there are multiple targets for the operation.
		///                 JsonNodeType.EndArray:      the end-array of the operation values when there are multiple target for the operation.
		/// </remarks>
		// Token: 0x06000B61 RID: 2913 RVA: 0x00027608 File Offset: 0x00025808
		private void ReadSingleOperationValue(IODataJsonOperationsDeserializerContext readerContext, IODataJsonLightReaderEntryState entryState, string metadataReferencePropertyName, bool insideArray)
		{
			if (readerContext.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationsPropertyMustHaveObjectValue(metadataReferencePropertyName, readerContext.JsonReader.NodeType));
			}
			readerContext.JsonReader.ReadStartObject();
			ODataOperation odataOperation = this.CreateODataOperationAndAddToEntry(readerContext, entryState, metadataReferencePropertyName);
			if (odataOperation == null)
			{
				while (readerContext.JsonReader.NodeType == JsonNodeType.Property)
				{
					readerContext.JsonReader.ReadPropertyName();
					readerContext.JsonReader.SkipValue();
				}
				readerContext.JsonReader.ReadEndObject();
				return;
			}
			while (readerContext.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = readerContext.JsonReader.ReadPropertyName();
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "title"))
					{
						if (text2 == "target")
						{
							if (odataOperation.Target != null)
							{
								throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_MultipleOptionalPropertiesInOperation(text, metadataReferencePropertyName));
							}
							string text3 = readerContext.JsonReader.ReadStringValue("target");
							ODataJsonLightValidationUtils.ValidateOperationPropertyValueIsNotNull(text3, text, metadataReferencePropertyName);
							odataOperation.Target = readerContext.ProcessUriFromPayload(text3);
							continue;
						}
					}
					else
					{
						if (odataOperation.Title != null)
						{
							throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_MultipleOptionalPropertiesInOperation(text, metadataReferencePropertyName));
						}
						string text4 = readerContext.JsonReader.ReadStringValue("title");
						ODataJsonLightValidationUtils.ValidateOperationPropertyValueIsNotNull(text4, text, metadataReferencePropertyName);
						odataOperation.Title = text4;
						continue;
					}
				}
				readerContext.JsonReader.SkipValue();
			}
			if (odataOperation.Target == null && insideArray)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_OperationMissingTargetProperty(metadataReferencePropertyName));
			}
			readerContext.JsonReader.ReadEndObject();
			this.SetMetadataBuilder(entryState, odataOperation);
		}

		/// <summary>
		/// Sets the metadata builder for the operation.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="operation">The operation to set the metadata builder on.</param>
		// Token: 0x06000B62 RID: 2914 RVA: 0x00027788 File Offset: 0x00025988
		private void SetMetadataBuilder(IODataJsonLightReaderEntryState entryState, ODataOperation operation)
		{
			ODataEntityMetadataBuilder entityMetadataBuilderForReader = base.MetadataContext.GetEntityMetadataBuilderForReader(entryState);
			operation.SetMetadataBuilder(entityMetadataBuilderForReader, base.MetadataUriParseResult.MetadataDocumentUri);
		}

		/// <summary>
		/// Creates a new instance of ODataAction or ODataFunction for the <paramref name="metadataReferencePropertyName" />.
		/// </summary>
		/// <param name="readerContext">The Json operation deserializer context.</param>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="metadataReferencePropertyName">The name of the metadata reference property being read.</param>
		/// <returns>A new instance of ODataAction or ODataFunction for the <paramref name="metadataReferencePropertyName" />.</returns>
		// Token: 0x06000B63 RID: 2915 RVA: 0x000277B4 File Offset: 0x000259B4
		private ODataOperation CreateODataOperationAndAddToEntry(IODataJsonOperationsDeserializerContext readerContext, IODataJsonLightReaderEntryState entryState, string metadataReferencePropertyName)
		{
			string uriFragmentFromMetadataReferencePropertyName = ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(base.MetadataUriParseResult.MetadataDocumentUri, metadataReferencePropertyName);
			IEnumerable<IEdmFunctionImport> enumerable = base.JsonLightInputContext.Model.ResolveFunctionImports(uriFragmentFromMetadataReferencePropertyName);
			IEdmFunctionImport edmFunctionImport = null;
			bool flag = false;
			foreach (IEdmFunctionImport edmFunctionImport2 in enumerable)
			{
				string text;
				if (base.JsonLightInputContext.Model.TryGetODataAnnotation(edmFunctionImport2, "HttpMethod", out text))
				{
					flag = true;
				}
				else if (edmFunctionImport == null)
				{
					edmFunctionImport = edmFunctionImport2;
				}
			}
			if (edmFunctionImport != null)
			{
				bool flag2;
				ODataOperation odataOperation = ODataJsonLightUtils.CreateODataOperation(base.MetadataUriParseResult.MetadataDocumentUri, metadataReferencePropertyName, edmFunctionImport, out flag2);
				if (flag2)
				{
					readerContext.AddActionToEntry((ODataAction)odataOperation);
				}
				else
				{
					readerContext.AddFunctionToEntry((ODataFunction)odataOperation);
				}
				return odataOperation;
			}
			if (flag)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_FunctionImportIsNotActionOrFunction(uriFragmentFromMetadataReferencePropertyName));
			}
			return null;
		}

		/// <summary>
		/// Read the metadata reference property value for the entry being read.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="metadataReferencePropertyName">The name of the metadata reference property being read.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property:      first node of the metadata reference property's value. Currently 
		///                                             actions and functions are the only supported metadata reference property,
		///                                             we will throw if this is not a start object or start array node.
		/// Post-Condition: JsonNodeType.Property:      the property after the annotation value
		///                 JsonNodeType.EndObject:     the end-object of the entry
		/// </remarks>
		// Token: 0x06000B64 RID: 2916 RVA: 0x00027894 File Offset: 0x00025A94
		private void ReadMetadataReferencePropertyValue(IODataJsonLightReaderEntryState entryState, string metadataReferencePropertyName)
		{
			this.ValidateCanReadMetadataReferenceProperty();
			ODataJsonLightValidationUtils.ValidateMetadataReferencePropertyName(base.MetadataUriParseResult.MetadataDocumentUri, metadataReferencePropertyName);
			IODataJsonOperationsDeserializerContext iodataJsonOperationsDeserializerContext = new ODataJsonLightEntryAndFeedDeserializer.OperationsDeserializerContext(entryState.Entry, this);
			bool flag = false;
			if (iodataJsonOperationsDeserializerContext.JsonReader.NodeType == JsonNodeType.StartArray)
			{
				iodataJsonOperationsDeserializerContext.JsonReader.ReadStartArray();
				flag = true;
			}
			do
			{
				this.ReadSingleOperationValue(iodataJsonOperationsDeserializerContext, entryState, metadataReferencePropertyName, flag);
			}
			while (flag && iodataJsonOperationsDeserializerContext.JsonReader.NodeType != JsonNodeType.EndArray);
			if (flag)
			{
				iodataJsonOperationsDeserializerContext.JsonReader.ReadEndArray();
			}
		}

		/// <summary>
		/// Validates that we can read metadata reference property.
		/// </summary>
		// Token: 0x06000B65 RID: 2917 RVA: 0x0002790B File Offset: 0x00025B0B
		private void ValidateCanReadMetadataReferenceProperty()
		{
			if (!base.ReadingResponse)
			{
				throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_MetadataReferencePropertyInRequest);
			}
		}

		/// <summary>
		/// Validates that the value of a JSON property can represent expanded navigation link.
		/// </summary>
		/// <param name="isCollection">true if the property is entity set reference property; false for a resource reference property, null if unknown.</param>
		// Token: 0x06000B66 RID: 2918 RVA: 0x00027920 File Offset: 0x00025B20
		private void ValidateExpandedNavigationLinkPropertyValue(bool? isCollection)
		{
			JsonNodeType nodeType = base.JsonReader.NodeType;
			if (nodeType == JsonNodeType.StartArray)
			{
				if (isCollection == false)
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_CannotReadSingletonNavigationPropertyValue(nodeType));
				}
			}
			else
			{
				if ((nodeType != JsonNodeType.PrimitiveValue || base.JsonReader.Value != null) && nodeType != JsonNodeType.StartObject)
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_CannotReadNavigationPropertyValue);
				}
				if (isCollection == true)
				{
					throw new ODataException(Strings.ODataJsonLightEntryAndFeedDeserializer_CannotReadCollectionNavigationPropertyValue(nodeType));
				}
			}
		}

		/// <summary>The annotation group deserializer for reading annotation groups.</summary>
		// Token: 0x04000419 RID: 1049
		private readonly JsonLightAnnotationGroupDeserializer annotationGroupDeserializer;

		/// <summary>
		/// Operations deserializer context to pass to JSON operations reader.
		/// </summary>
		// Token: 0x0200018E RID: 398
		private sealed class OperationsDeserializerContext : IODataJsonOperationsDeserializerContext
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="entry">The entry to add operations to.</param>
			/// <param name="jsonLightEntryAndFeedDeserializer">The deserializer to use.</param>
			// Token: 0x06000B68 RID: 2920 RVA: 0x000279AD File Offset: 0x00025BAD
			public OperationsDeserializerContext(ODataEntry entry, ODataJsonLightEntryAndFeedDeserializer jsonLightEntryAndFeedDeserializer)
			{
				this.entry = entry;
				this.jsonLightEntryAndFeedDeserializer = jsonLightEntryAndFeedDeserializer;
			}

			/// <summary>
			/// The JSON reader to read the operations value from.
			/// </summary>
			// Token: 0x1700029C RID: 668
			// (get) Token: 0x06000B69 RID: 2921 RVA: 0x000279C3 File Offset: 0x00025BC3
			public JsonReader JsonReader
			{
				get
				{
					return this.jsonLightEntryAndFeedDeserializer.JsonReader;
				}
			}

			/// <summary>
			/// Given a URI from the payload, this method will try to make it absolute, or fail otherwise.
			/// </summary>
			/// <param name="uriFromPayload">The URI string from the payload to process.</param>
			/// <returns>An absolute URI to report.</returns>
			// Token: 0x06000B6A RID: 2922 RVA: 0x000279D0 File Offset: 0x00025BD0
			public Uri ProcessUriFromPayload(string uriFromPayload)
			{
				return this.jsonLightEntryAndFeedDeserializer.ProcessUriFromPayload(uriFromPayload);
			}

			/// <summary>
			/// Adds the specified action to the current entry.
			/// </summary>
			/// <param name="action">The action whcih is fully populated with the data from the payload.</param>
			// Token: 0x06000B6B RID: 2923 RVA: 0x000279DE File Offset: 0x00025BDE
			public void AddActionToEntry(ODataAction action)
			{
				this.entry.AddAction(action);
			}

			/// <summary>
			/// Adds the specified function to the current entry.
			/// </summary>
			/// <param name="function">The function whcih is fully populated with the data from the payload.</param>
			// Token: 0x06000B6C RID: 2924 RVA: 0x000279EC File Offset: 0x00025BEC
			public void AddFunctionToEntry(ODataFunction function)
			{
				this.entry.AddFunction(function);
			}

			/// <summary>
			/// The entry to add operations to.
			/// </summary>
			// Token: 0x0400041A RID: 1050
			private ODataEntry entry;

			/// <summary>
			/// The deserializer to use.
			/// </summary>
			// Token: 0x0400041B RID: 1051
			private ODataJsonLightEntryAndFeedDeserializer jsonLightEntryAndFeedDeserializer;
		}
	}
}
