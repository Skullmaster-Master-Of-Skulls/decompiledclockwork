using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON deserializer for entries and feeds.
	/// </summary>
	// Token: 0x02000235 RID: 565
	internal sealed class ODataVerboseJsonEntryAndFeedDeserializer : ODataVerboseJsonPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The Verbose JSON input context to read from.</param>
		// Token: 0x060011F6 RID: 4598 RVA: 0x00043018 File Offset: 0x00041218
		internal ODataVerboseJsonEntryAndFeedDeserializer(ODataVerboseJsonInputContext verboseJsonInputContext)
			: base(verboseJsonInputContext)
		{
		}

		/// <summary>
		/// Reads the start of a feed; this includes feed-level properties if the version permits it.
		/// </summary>
		/// <param name="feed">The <see cref="T:Microsoft.Data.OData.ODataFeed" /> instance to fill with the data read.</param>
		/// <param name="isResultsWrapperExpected">A flag indicating whether we expect the results wrapper for feeds to be present.</param>
		/// <param name="isExpandedLinkContent">true if the feed is inside an expanded link.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartArray:    for a feed without 'results' wrapper
		///                 JsonNodeType.StartObject:   for a feed wrapped with 'results' wrapper
		/// Post-Condition: Any start node              The first item in the feed
		///                 JsonNodeType.EndArray:      The end of the feed
		/// </remarks>
		// Token: 0x060011F7 RID: 4599 RVA: 0x00043024 File Offset: 0x00041224
		internal void ReadFeedStart(ODataFeed feed, bool isResultsWrapperExpected, bool isExpandedLinkContent)
		{
			if (isResultsWrapperExpected)
			{
				base.JsonReader.ReadNext();
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = base.JsonReader.ReadPropertyName();
					if (string.CompareOrdinal("results", text) == 0)
					{
						goto IL_004C;
					}
					this.ReadFeedProperty(feed, text, isExpandedLinkContent);
				}
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_ExpectedFeedResultsPropertyNotFound);
			}
			IL_004C:
			if (base.JsonReader.NodeType != JsonNodeType.StartArray)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotReadFeedContentStart(base.JsonReader.NodeType));
			}
			base.JsonReader.ReadStartArray();
		}

		/// <summary>
		/// Reads the end of a feed; this includes feed-level properties if the version permits them.
		/// </summary>
		/// <param name="feed">The <see cref="T:Microsoft.Data.OData.ODataFeed" /> instance to fill with the data read.</param>
		/// <param name="readResultsWrapper">A flag indicating whether we expect the results wrapper for feeds to be present.</param>
		/// <param name="isExpandedLinkContent">true if the feed is inside an expanded link.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.EndArray
		/// Post-Condition: JsonNodeType.EndArray   if the feed is not wrapped
		///                 JsonNodeType.EndObject  if the feed is wrapped
		/// </remarks>
		// Token: 0x060011F8 RID: 4600 RVA: 0x000430B4 File Offset: 0x000412B4
		internal void ReadFeedEnd(ODataFeed feed, bool readResultsWrapper, bool isExpandedLinkContent)
		{
			if (readResultsWrapper)
			{
				base.JsonReader.ReadEndArray();
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = base.JsonReader.ReadPropertyName();
					this.ReadFeedProperty(feed, text, isExpandedLinkContent);
				}
			}
		}

		/// <summary>
		/// Reads the start of an entry (non-null)
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject            Will fail if it's anything else
		/// Post-Condition: JsonNodeType.Property               The first property of the entry
		///                 JsonNodeType.EndObject              The end of the property object
		/// </remarks>
		// Token: 0x060011F9 RID: 4601 RVA: 0x000430F4 File Offset: 0x000412F4
		internal void ReadEntryStart()
		{
			if (base.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonReader_CannotReadEntryStart(base.JsonReader.NodeType));
			}
			base.JsonReader.ReadNext();
		}

		/// <summary>
		/// Reads the entry metadata property.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <remarks>
		/// This method does not move the reader.
		/// Pre-Condition:  JsonNodeType.Object             The start object of the __metadata property value.
		/// Post-Condition: JsonNodeType.EndObject          The end object of the __metadtaa property value.
		/// </remarks>
		// Token: 0x060011FA RID: 4602 RVA: 0x0004312C File Offset: 0x0004132C
		internal void ReadEntryMetadataPropertyValue(IODataVerboseJsonReaderEntryState entryState)
		{
			ODataEntry entry = entryState.Entry;
			base.JsonReader.ReadStartObject();
			ODataStreamReferenceValue odataStreamReferenceValue = null;
			ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertyBitMask = ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.None;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				string text2;
				switch (text2 = text)
				{
				case "uri":
					this.ReadUriMetadataProperty(entry, ref metadataPropertyBitMask);
					continue;
				case "id":
					this.ReadIdMetadataProperty(entry, ref metadataPropertyBitMask);
					continue;
				case "etag":
					this.ReadETagMetadataProperty(entry, ref metadataPropertyBitMask);
					continue;
				case "type":
					base.JsonReader.SkipValue();
					continue;
				case "media_src":
					this.ReadMediaSourceMetadataProperty(ref metadataPropertyBitMask, ref odataStreamReferenceValue);
					continue;
				case "edit_media":
					this.ReadEditMediaMetadataProperty(ref metadataPropertyBitMask, ref odataStreamReferenceValue);
					continue;
				case "content_type":
					this.ReadContentTypeMetadataProperty(ref metadataPropertyBitMask, ref odataStreamReferenceValue);
					continue;
				case "media_etag":
					this.ReadMediaETagMetadataProperty(ref metadataPropertyBitMask, ref odataStreamReferenceValue);
					continue;
				case "actions":
					this.ReadActionsMetadataProperty(entry, ref metadataPropertyBitMask);
					continue;
				case "functions":
					this.ReadFunctionsMetadataProperty(entry, ref metadataPropertyBitMask);
					continue;
				case "properties":
					this.ReadPropertiesMetadataProperty(entryState, ref metadataPropertyBitMask);
					continue;
				}
				base.JsonReader.SkipValue();
			}
			entry.MediaResource = odataStreamReferenceValue;
		}

		/// <summary>
		/// Validates entry metadata properties against the model.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <remarks>
		/// This method must be called only after the ReadEntryMetadata was already called.
		/// It should be called always, regardless of whether the __metadata property was found ot not.
		/// </remarks>
		// Token: 0x060011FB RID: 4603 RVA: 0x000432F8 File Offset: 0x000414F8
		internal void ValidateEntryMetadata(IODataVerboseJsonReaderEntryState entryState)
		{
			ODataEntry entry = entryState.Entry;
			IEdmEntityType entityType = entryState.EntityType;
			if (base.Model.HasDefaultStream(entityType) && entry.MediaResource == null)
			{
				ODataStreamReferenceValue odataStreamReferenceValue = null;
				ODataVerboseJsonReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref odataStreamReferenceValue);
				entry.MediaResource = odataStreamReferenceValue;
			}
			bool useDefaultFormatBehavior = base.UseDefaultFormatBehavior;
			ValidationUtils.ValidateEntryMetadataResource(entry, entityType, base.Model, useDefaultFormatBehavior);
		}

		/// <summary>
		/// Reads the content of an entry until a navigation link is detected.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="navigationProperty">If a navigation link was found this parameter will hold the navigation property for that link, otherwise it's null.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.ODataNavigationLink" /> instance representing the navigation link detected while reading the entry contents; null if no navigation link was detected.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property               The property to read
		///                 JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		/// Post-Condition: JsonNodeType.EndObject              If no (more) properties exist in the entry's content
		///                 JsonNodeType.StartObject            The first node of the navigation link property value to read next 
		///                                                     (deferred link or entry inside expanded link or feed with 'results' wrapper inside expanded link)
		///                 JsonNodeType.StartArray             feed without 'results' wrapper inside of expanded link
		///                 JsonNodeType.PrimitiveValue (null)  Expanded null entry
		/// </remarks>
		// Token: 0x060011FC RID: 4604 RVA: 0x00043350 File Offset: 0x00041550
		internal ODataNavigationLink ReadEntryContent(IODataVerboseJsonReaderEntryState entryState, out IEdmNavigationProperty navigationProperty)
		{
			ODataNavigationLink odataNavigationLink = null;
			navigationProperty = null;
			IEdmEntityType entityType = entryState.EntityType;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("__metadata", text) == 0)
				{
					if (entryState.MetadataPropertyFound)
					{
						throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesInEntryValue);
					}
					entryState.MetadataPropertyFound = true;
					base.JsonReader.SkipValue();
				}
				else
				{
					if (!ValidationUtils.IsValidPropertyName(text))
					{
						base.JsonReader.SkipValue();
						continue;
					}
					IEdmProperty edmProperty = ReaderValidationUtils.FindDefinedProperty(text, entityType);
					if (edmProperty != null)
					{
						navigationProperty = edmProperty as IEdmNavigationProperty;
						if (navigationProperty != null)
						{
							if (this.ShouldEntryPropertyBeSkipped())
							{
								base.JsonReader.SkipValue();
							}
							else
							{
								bool flag = navigationProperty.Type.IsCollection();
								odataNavigationLink = new ODataNavigationLink
								{
									Name = text,
									IsCollection = new bool?(flag)
								};
								this.ValidateNavigationLinkPropertyValue(flag);
								entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNamesOnNavigationLinkStart(odataNavigationLink);
							}
						}
						else
						{
							this.ReadEntryProperty(entryState, edmProperty);
						}
					}
					else
					{
						odataNavigationLink = this.ReadUndeclaredProperty(entryState, text);
					}
				}
				if (odataNavigationLink != null)
				{
					break;
				}
			}
			return odataNavigationLink;
		}

		/// <summary>
		/// Reads the Url of a non-expanded link and moves the reader forward to the position after the link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to set the Url on.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject:    the start of the object representing the deferred link
		/// Post-Condition: JsonNodeType.Property:       the next property after the deferred link
		///                 JsonNodeType.EndObject       the end of the owning entry if the deferred link is the last property
		/// </remarks>
		// Token: 0x060011FD RID: 4605 RVA: 0x00043464 File Offset: 0x00041664
		internal void ReadDeferredNavigationLink(ODataNavigationLink navigationLink)
		{
			base.JsonReader.ReadStartObject();
			base.JsonReader.ReadPropertyName();
			base.JsonReader.ReadStartObject();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("uri", text) == 0)
				{
					if (navigationLink.Url != null)
					{
						throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_MultipleUriPropertiesInDeferredLink);
					}
					string text2 = base.JsonReader.ReadStringValue("uri");
					if (text2 == null)
					{
						throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_DeferredLinkUriCannotBeNull);
					}
					navigationLink.Url = base.ProcessUriFromPayload(text2);
				}
				else
				{
					base.JsonReader.SkipValue();
				}
			}
			if (navigationLink.Url == null)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_DeferredLinkMissingUri);
			}
			base.JsonReader.ReadEndObject();
			base.JsonReader.ReadEndObject();
		}

		/// <summary>
		/// Reads the entity reference link and moves the reader forward to the position after the link.
		/// </summary>
		/// <returns>The entity reference link read from the payload.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject:    the start of the object representing the entity reference link
		/// Post-Condition: JsonNodeType.Property:       the next property after the entity reference link
		///                 JsonNodeType.EndObject:      the end of the owning entry if the entity reference link is the last property
		///                 JsonNodeType.EndArray:       the end of the owning array (if the entity reference link is part of expanded feed)
		///                 Any:                         the next item in the owning array (if the entity reference link is part of expanded feed)
		/// </remarks>
		// Token: 0x060011FE RID: 4606 RVA: 0x00043540 File Offset: 0x00041740
		internal ODataEntityReferenceLink ReadEntityReferenceLink()
		{
			base.JsonReader.ReadStartObject();
			base.JsonReader.ReadPropertyName();
			base.JsonReader.ReadStartObject();
			ODataEntityReferenceLink odataEntityReferenceLink = new ODataEntityReferenceLink();
			ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertyBitMask = ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.None;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("uri", text) == 0)
				{
					ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertyBitMask, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.Uri, "uri");
					string text2 = base.JsonReader.ReadStringValue("uri");
					ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text2, "uri");
					odataEntityReferenceLink.Url = base.ProcessUriFromPayload(text2);
				}
				else
				{
					base.JsonReader.SkipValue();
				}
			}
			base.JsonReader.ReadEndObject();
			base.JsonReader.ReadEndObject();
			return odataEntityReferenceLink;
		}

		/// <summary>
		/// Analyzes the current navigation property node to determine whether it represents a deferred link.
		/// </summary>
		/// <param name="navigationLinkFound">true if we already detected a navigation link and now determine its kind; false if we are detecting a deferred navigation link.</param>
		/// <returns>true if the current navigation property represents a deferred link; false for an expanded navigation link.</returns>
		/// <remarks>
		/// This method does not move the reader.
		/// Pre-Condition:  The first node of the property value
		/// Post-Condition: The first node of the property value
		/// </remarks>
		// Token: 0x060011FF RID: 4607 RVA: 0x000435FC File Offset: 0x000417FC
		internal bool IsDeferredLink(bool navigationLinkFound)
		{
			JsonNodeType jsonNodeType = base.JsonReader.NodeType;
			if (jsonNodeType == JsonNodeType.PrimitiveValue)
			{
				if (base.JsonReader.Value == null)
				{
					return false;
				}
				if (navigationLinkFound)
				{
					throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotReadNavigationPropertyValue);
				}
				return false;
			}
			else
			{
				if (jsonNodeType == JsonNodeType.StartArray)
				{
					return false;
				}
				base.JsonReader.StartBuffering();
				bool flag;
				try
				{
					base.JsonReader.ReadStartObject();
					jsonNodeType = base.JsonReader.NodeType;
					if (jsonNodeType == JsonNodeType.EndObject)
					{
						flag = false;
					}
					else
					{
						string text = base.JsonReader.ReadPropertyName();
						if (string.CompareOrdinal("__deferred", text) != 0)
						{
							flag = false;
						}
						else
						{
							base.JsonReader.SkipValue();
							flag = base.JsonReader.NodeType == JsonNodeType.EndObject;
						}
					}
				}
				finally
				{
					base.JsonReader.StopBuffering();
				}
				return flag;
			}
		}

		/// <summary>
		/// Analyzes the current node to determine whether it represents an entity reference link.
		/// </summary>
		/// <returns>true if the current node represents an entity reference link; false is it's an entry or something else.</returns>
		/// <remarks>
		/// This method does not move the reader.
		/// Pre-Condition:  The first node of the property value
		/// Post-Condition: The first node of the property value
		/// </remarks>
		// Token: 0x06001200 RID: 4608 RVA: 0x000436C0 File Offset: 0x000418C0
		internal bool IsEntityReferenceLink()
		{
			JsonNodeType jsonNodeType = base.JsonReader.NodeType;
			if (jsonNodeType != JsonNodeType.StartObject)
			{
				return false;
			}
			base.JsonReader.StartBuffering();
			bool flag;
			try
			{
				base.JsonReader.ReadStartObject();
				jsonNodeType = base.JsonReader.NodeType;
				if (jsonNodeType == JsonNodeType.EndObject)
				{
					flag = false;
				}
				else
				{
					bool flag2 = false;
					while (base.JsonReader.NodeType == JsonNodeType.Property)
					{
						string text = base.JsonReader.ReadPropertyName();
						if (string.CompareOrdinal("__metadata", text) != 0)
						{
							return false;
						}
						if (base.JsonReader.NodeType != JsonNodeType.StartObject)
						{
							return false;
						}
						base.JsonReader.ReadStartObject();
						while (base.JsonReader.NodeType == JsonNodeType.Property)
						{
							string text2 = base.JsonReader.ReadPropertyName();
							if (string.CompareOrdinal("uri", text2) == 0)
							{
								flag2 = true;
							}
							base.JsonReader.SkipValue();
						}
						base.JsonReader.ReadEndObject();
					}
					flag = flag2;
				}
			}
			finally
			{
				base.JsonReader.StopBuffering();
			}
			return flag;
		}

		/// <summary>
		/// Adds a new property to an entry.
		/// </summary>
		/// <param name="entryState">The entry state for the entry to add the property to.</param>
		/// <param name="propertyName">The name of the property to add.</param>
		/// <param name="propertyValue">The value of the property to add.</param>
		// Token: 0x06001201 RID: 4609 RVA: 0x000437C8 File Offset: 0x000419C8
		private static void AddEntryProperty(IODataVerboseJsonReaderEntryState entryState, string propertyName, object propertyValue)
		{
			ODataProperty odataProperty = new ODataProperty
			{
				Name = propertyName,
				Value = propertyValue
			};
			entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataProperty);
			ODataEntry entry = entryState.Entry;
			entry.Properties = entry.Properties.ConcatToReadOnlyEnumerable("Properties", odataProperty);
		}

		/// <summary>
		/// Read a feed-level property (e.g., __count, __next, etc.) and check its version compliance. 
		/// This method fails on properties that are not recognized as feed-level properties.
		/// </summary>
		/// <param name="feed">The <see cref="T:Microsoft.Data.OData.ODataFeed" /> instance to fill with the data read.</param>
		/// <param name="propertyName">The name of the property being read.</param>
		/// <param name="isExpandedLinkContent">true if the feed is inside an expanded link.</param>
		/// <remarks>
		/// Pre-Condition:  The reader is on the first node of the feed-level property's value.
		/// Post-Condition: JsonNodeType.Property:          the next feed property to read or
		///                 JsonNodeType.EndObject:         the end of the results wrapper
		/// </remarks>
		// Token: 0x06001202 RID: 4610 RVA: 0x00043818 File Offset: 0x00041A18
		private void ReadFeedProperty(ODataFeed feed, string propertyName, bool isExpandedLinkContent)
		{
			switch (ODataVerboseJsonReaderUtils.DetermineFeedPropertyKind(propertyName))
			{
			case ODataVerboseJsonReaderUtils.FeedPropertyKind.Unsupported:
				base.JsonReader.SkipValue();
				return;
			case ODataVerboseJsonReaderUtils.FeedPropertyKind.Count:
				if (base.ReadingResponse && base.Version >= ODataVersion.V2 && !isExpandedLinkContent)
				{
					string text = base.JsonReader.ReadStringValue("__count");
					ODataVerboseJsonReaderUtils.ValidateFeedProperty(text, "__count");
					long num = (long)ODataVerboseJsonReaderUtils.ConvertValue(text, EdmCoreModel.Instance.GetInt64(false), base.MessageReaderSettings, base.Version, true, propertyName);
					feed.Count = new long?(num);
					return;
				}
				base.JsonReader.SkipValue();
				return;
			case ODataVerboseJsonReaderUtils.FeedPropertyKind.Results:
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_MultipleFeedResultsPropertiesFound);
			case ODataVerboseJsonReaderUtils.FeedPropertyKind.NextPageLink:
				if (base.ReadingResponse && base.Version >= ODataVersion.V2)
				{
					string text2 = base.JsonReader.ReadStringValue("__next");
					ODataVerboseJsonReaderUtils.ValidateFeedProperty(text2, "__next");
					feed.NextPageLink = base.ProcessUriFromPayload(text2);
					return;
				}
				base.JsonReader.SkipValue();
				return;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataVerboseJsonEntryAndFeedDeserializer_ReadFeedProperty));
			}
		}

		/// <summary>
		/// Read an entry-level property and check its version compliance. 
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="edmProperty">The EDM property of the property being read, or null if the property is an open property.</param>
		/// <remarks>
		/// Pre-Condition:  The reader is positioned on the first node of the property value
		/// Post-Condition: JsonNodeType.Property:    the next property of the entry
		///                 JsonNodeType.EndObject:   the end-object node of the entry
		/// </remarks>
		// Token: 0x06001203 RID: 4611 RVA: 0x00043928 File Offset: 0x00041B28
		private void ReadEntryProperty(IODataVerboseJsonReaderEntryState entryState, IEdmProperty edmProperty)
		{
			ODataNullValueBehaviorKind odataNullValueBehaviorKind = (base.ReadingResponse ? ODataNullValueBehaviorKind.Default : base.Model.NullValueReadBehaviorKind(edmProperty));
			IEdmTypeReference type = edmProperty.Type;
			object obj = (type.IsStream() ? this.ReadStreamPropertyValue() : base.ReadNonEntityValue(type, null, null, odataNullValueBehaviorKind == ODataNullValueBehaviorKind.Default, edmProperty.Name));
			if (odataNullValueBehaviorKind != ODataNullValueBehaviorKind.IgnoreValue || obj != null)
			{
				ODataVerboseJsonEntryAndFeedDeserializer.AddEntryProperty(entryState, edmProperty.Name, obj);
			}
		}

		/// <summary>
		/// Read an open property.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="propertyName">The name of the open property to read.</param>
		/// <remarks>
		/// Pre-Condition:  The reader is positioned on the first node of the property value
		/// Post-Condition: JsonNodeType.Property:    the next property of the entry
		///                 JsonNodeType.EndObject:   the end-object node of the entry
		/// </remarks>
		// Token: 0x06001204 RID: 4612 RVA: 0x0004398C File Offset: 0x00041B8C
		private void ReadOpenProperty(IODataVerboseJsonReaderEntryState entryState, string propertyName)
		{
			object obj = base.ReadNonEntityValue(null, null, null, true, propertyName);
			ValidationUtils.ValidateOpenPropertyValue(propertyName, obj, base.MessageReaderSettings.UndeclaredPropertyBehaviorKinds);
			ODataVerboseJsonEntryAndFeedDeserializer.AddEntryProperty(entryState, propertyName, obj);
		}

		/// <summary>
		/// Read an undeclared property. That is a property which is not declared by the model, but the owning type is not an open type.
		/// </summary>
		/// <param name="entryState">The state of the reader for entry to read.</param>
		/// <param name="propertyName">The name of the open property to read.</param>
		/// <remarks>
		/// Pre-Condition:  The reader is positioned on the first node of the property value
		/// Post-Condition: JsonNodeType.Property:    the next property of the entry
		///                 JsonNodeType.EndObject:   the end-object node of the entry
		/// </remarks>
		/// <returns>A navigation link instance if the propery read is a navigation link which should be reported to the caller.
		/// Otherwise null if the property was either ignored or read and added to the list of properties on the entry.</returns>
		// Token: 0x06001205 RID: 4613 RVA: 0x000439C0 File Offset: 0x00041BC0
		private ODataNavigationLink ReadUndeclaredProperty(IODataVerboseJsonReaderEntryState entryState, string propertyName)
		{
			if (entryState.EntityType.IsOpen && this.ShouldEntryPropertyBeSkipped())
			{
				base.JsonReader.SkipValue();
				return null;
			}
			bool flag = false;
			bool flag2 = false;
			if (base.JsonReader.NodeType == JsonNodeType.StartObject)
			{
				base.JsonReader.StartBuffering();
				base.JsonReader.Read();
				if (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = base.JsonReader.ReadPropertyName();
					if (string.CompareOrdinal(text, "__deferred") == 0)
					{
						flag2 = true;
					}
					else if (string.CompareOrdinal(text, "__mediaresource") == 0)
					{
						flag = true;
					}
					base.JsonReader.SkipValue();
					if (base.JsonReader.NodeType != JsonNodeType.EndObject)
					{
						flag = false;
						flag2 = false;
					}
				}
				base.JsonReader.StopBuffering();
			}
			if (flag || flag2)
			{
				if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty))
				{
					throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, entryState.EntityType.ODataFullName()));
				}
			}
			else
			{
				if (entryState.EntityType.IsOpen)
				{
					this.ReadOpenProperty(entryState, propertyName);
					return null;
				}
				if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty))
				{
					throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, entryState.EntityType.ODataFullName()));
				}
			}
			if (flag2)
			{
				ODataNavigationLink odataNavigationLink = new ODataNavigationLink
				{
					Name = propertyName,
					IsCollection = null
				};
				entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNamesOnNavigationLinkStart(odataNavigationLink);
				return odataNavigationLink;
			}
			if (flag)
			{
				object obj = this.ReadStreamPropertyValue();
				ODataVerboseJsonEntryAndFeedDeserializer.AddEntryProperty(entryState, propertyName, obj);
				return null;
			}
			base.JsonReader.SkipValue();
			return null;
		}

		/// <summary>
		/// Reads a stream property value.
		/// </summary>
		/// <returns>The value of the stream property.</returns>
		/// <remarks>
		/// Pre-Condition:  Fails if the current node is not a JsonNodeType.StartObject
		/// Post-Condition: almost anything - the node after the stream reference (after the EndObject)
		/// </remarks>
		// Token: 0x06001206 RID: 4614 RVA: 0x00043B38 File Offset: 0x00041D38
		private ODataStreamReferenceValue ReadStreamPropertyValue()
		{
			if (!base.ReadingResponse)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_StreamPropertyInRequest);
			}
			ODataVersionChecker.CheckStreamReferenceProperty(base.Version);
			base.JsonReader.ReadStartObject();
			if (base.JsonReader.NodeType != JsonNodeType.Property)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotParseStreamReference);
			}
			string text = base.JsonReader.ReadPropertyName();
			if (string.CompareOrdinal("__mediaresource", text) != 0)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotParseStreamReference);
			}
			ODataStreamReferenceValue odataStreamReferenceValue = this.ReadStreamReferenceValue();
			if (base.JsonReader.NodeType != JsonNodeType.EndObject)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotParseStreamReference);
			}
			base.JsonReader.Read();
			return odataStreamReferenceValue;
		}

		/// <summary>
		/// Reads the uri property in metadata value.
		/// </summary>
		/// <param name="entry">The entry being read.</param>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'uri' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x06001207 RID: 4615 RVA: 0x00043BDC File Offset: 0x00041DDC
		private void ReadUriMetadataProperty(ODataEntry entry, ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField)
		{
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.Uri, "uri");
			string text = base.JsonReader.ReadStringValue("uri");
			if (text != null)
			{
				ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text, "uri");
				entry.EditLink = base.ProcessUriFromPayload(text);
			}
		}

		/// <summary>
		/// Reads the id property in metadata value.
		/// </summary>
		/// <param name="entry">The entry being read.</param>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'id' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x06001208 RID: 4616 RVA: 0x00043C24 File Offset: 0x00041E24
		private void ReadIdMetadataProperty(ODataEntry entry, ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField)
		{
			if (base.UseServerFormatBehavior)
			{
				base.JsonReader.SkipValue();
				return;
			}
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.Id, "id");
			string text = base.JsonReader.ReadStringValue("id");
			ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text, "id");
			entry.Id = text;
		}

		/// <summary>
		/// Reads the etag property in metadata value.
		/// </summary>
		/// <param name="entry">The entry being read.</param>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'etag' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x06001209 RID: 4617 RVA: 0x00043C78 File Offset: 0x00041E78
		private void ReadETagMetadataProperty(ODataEntry entry, ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField)
		{
			if (base.UseServerFormatBehavior)
			{
				base.JsonReader.SkipValue();
				return;
			}
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.ETag, "etag");
			string text = base.JsonReader.ReadStringValue("etag");
			ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text, "etag");
			entry.ETag = text;
		}

		/// <summary>
		/// Reads the media_src property in metadata value.
		/// </summary>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <param name="mediaResource">The media resource value for the entry.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'media_src' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x0600120A RID: 4618 RVA: 0x00043CC8 File Offset: 0x00041EC8
		private void ReadMediaSourceMetadataProperty(ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField, ref ODataStreamReferenceValue mediaResource)
		{
			if (base.UseServerFormatBehavior)
			{
				base.JsonReader.SkipValue();
				return;
			}
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.MediaUri, "media_src");
			ODataVerboseJsonReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
			string text = base.JsonReader.ReadStringValue("media_src");
			ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text, "media_src");
			mediaResource.ReadLink = base.ProcessUriFromPayload(text);
		}

		/// <summary>
		/// Reads the edit_media property in metadata value.
		/// </summary>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <param name="mediaResource">The media resource value for the entry.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'edit_media' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x0600120B RID: 4619 RVA: 0x00043D28 File Offset: 0x00041F28
		private void ReadEditMediaMetadataProperty(ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField, ref ODataStreamReferenceValue mediaResource)
		{
			if (base.UseServerFormatBehavior)
			{
				base.JsonReader.SkipValue();
				return;
			}
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.EditMedia, "edit_media");
			ODataVerboseJsonReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
			string text = base.JsonReader.ReadStringValue("edit_media");
			ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text, "edit_media");
			mediaResource.EditLink = base.ProcessUriFromPayload(text);
		}

		/// <summary>
		/// Reads the content_type property in metadata value.
		/// </summary>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <param name="mediaResource">The media resource value for the entry.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'content_type' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x0600120C RID: 4620 RVA: 0x00043D88 File Offset: 0x00041F88
		private void ReadContentTypeMetadataProperty(ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField, ref ODataStreamReferenceValue mediaResource)
		{
			if (base.UseServerFormatBehavior)
			{
				base.JsonReader.SkipValue();
				return;
			}
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.ContentType, "content_type");
			ODataVerboseJsonReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
			string text = base.JsonReader.ReadStringValue("content_type");
			ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text, "content_type");
			mediaResource.ContentType = text;
		}

		/// <summary>
		/// Reads the media_etag property in metadata value.
		/// </summary>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <param name="mediaResource">The media resource value for the entry.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'media_etag' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x0600120D RID: 4621 RVA: 0x00043DE0 File Offset: 0x00041FE0
		private void ReadMediaETagMetadataProperty(ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField, ref ODataStreamReferenceValue mediaResource)
		{
			if (base.UseServerFormatBehavior)
			{
				base.JsonReader.SkipValue();
				return;
			}
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.MediaETag, "media_etag");
			ODataVerboseJsonReaderUtils.EnsureInstance<ODataStreamReferenceValue>(ref mediaResource);
			string text = base.JsonReader.ReadStringValue("media_etag");
			ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text, "media_etag");
			mediaResource.ETag = text;
		}

		/// <summary>
		/// Reads the actions property in metadata value.
		/// </summary>
		/// <param name="entry">The entry being read.</param>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'actions' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x0600120E RID: 4622 RVA: 0x00043E38 File Offset: 0x00042038
		private void ReadActionsMetadataProperty(ODataEntry entry, ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField)
		{
			if (base.MessageReaderSettings.MaxProtocolVersion >= ODataVersion.V3 && base.ReadingResponse)
			{
				ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.Actions, "actions");
				this.ReadOperationsMetadata(entry, true);
				return;
			}
			base.JsonReader.SkipValue();
		}

		/// <summary>
		/// Reads the functions property in metadata value.
		/// </summary>
		/// <param name="entry">The entry being read.</param>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'functions' property's value
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x0600120F RID: 4623 RVA: 0x00043E74 File Offset: 0x00042074
		private void ReadFunctionsMetadataProperty(ODataEntry entry, ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField)
		{
			if (base.MessageReaderSettings.MaxProtocolVersion >= ODataVersion.V3 && base.ReadingResponse)
			{
				ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.Functions, "functions");
				this.ReadOperationsMetadata(entry, false);
				return;
			}
			base.JsonReader.SkipValue();
		}

		/// <summary>
		/// Read the property metadata for the properties of an entry being read.
		/// </summary>
		/// <param name="entryState">The entry state for the current reader.</param>
		/// <param name="metadataPropertiesFoundBitField">The bit fields with all the properties found in metadata value so far.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'properties' property's value (we will throw if this is not a start object node)
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		///
		/// This method will not validate anything against the model because it will read the type name and thus it can't rely
		/// on knowing the actual type of the entry being read.
		/// </remarks>
		// Token: 0x06001210 RID: 4624 RVA: 0x00043EB0 File Offset: 0x000420B0
		private void ReadPropertiesMetadataProperty(IODataVerboseJsonReaderEntryState entryState, ref ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertiesFoundBitField)
		{
			if (!base.ReadingResponse || base.MessageReaderSettings.MaxProtocolVersion < ODataVersion.V3)
			{
				base.JsonReader.SkipValue();
				return;
			}
			ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertiesFoundBitField, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.Properties, "properties");
			if (base.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_PropertyInEntryMustHaveObjectValue("properties", base.JsonReader.NodeType));
			}
			base.JsonReader.ReadStartObject();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				ValidationUtils.ValidateAssociationLinkName(text);
				ReaderValidationUtils.ValidateNavigationPropertyDefined(text, entryState.EntityType, base.MessageReaderSettings);
				base.JsonReader.ReadStartObject();
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text2 = base.JsonReader.ReadPropertyName();
					if (string.CompareOrdinal(text2, "associationuri") == 0)
					{
						string text3 = base.JsonReader.ReadStringValue("associationuri");
						ODataVerboseJsonReaderUtils.ValidateMetadataStringProperty(text3, "associationuri");
						ODataAssociationLink odataAssociationLink = new ODataAssociationLink
						{
							Name = text,
							Url = base.ProcessUriFromPayload(text3)
						};
						ValidationUtils.ValidateAssociationLink(odataAssociationLink);
						ReaderUtils.CheckForDuplicateAssociationLinkAndUpdateNavigationLink(entryState.DuplicatePropertyNamesChecker, odataAssociationLink);
						entryState.Entry.AddAssociationLink(odataAssociationLink);
					}
					else
					{
						base.JsonReader.SkipValue();
					}
				}
				base.JsonReader.ReadEndObject();
			}
			base.JsonReader.ReadEndObject();
		}

		/// <summary>
		/// Read the 'actions' or 'functions' metadata for the entry being read.
		/// </summary>
		/// <param name="entry">The <see cref="T:Microsoft.Data.OData.ODataEntry" /> the 'actions' or 'functions' metadata is read for.</param>
		/// <param name="isActions">When True the 'actions' metadata is being read, otherwise 'functions' metadata is being read.</param>
		/// <remarks>
		/// Pre-Condition:  first node of the 'actions' or 'functions' property's value (we will throw if this is not a start object node)
		/// Post-Condition: JsonNodeType.Property:      the next metadata property
		///                 JsonNodeType.EndObject:     the end-object node of the metadata object
		/// </remarks>
		// Token: 0x06001211 RID: 4625 RVA: 0x0004401C File Offset: 0x0004221C
		private void ReadOperationsMetadata(ODataEntry entry, bool isActions)
		{
			IODataJsonOperationsDeserializerContext iodataJsonOperationsDeserializerContext = new ODataVerboseJsonEntryAndFeedDeserializer.OperationsDeserializerContext(entry, this);
			string text = (isActions ? "actions" : "functions");
			if (iodataJsonOperationsDeserializerContext.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationsPropertyMustHaveObjectValue(text, iodataJsonOperationsDeserializerContext.JsonReader.NodeType));
			}
			iodataJsonOperationsDeserializerContext.JsonReader.ReadStartObject();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			while (iodataJsonOperationsDeserializerContext.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text2 = iodataJsonOperationsDeserializerContext.JsonReader.ReadPropertyName();
				if (hashSet.Contains(text2))
				{
					throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_RepeatMetadataValue(text, text2));
				}
				hashSet.Add(text2);
				if (iodataJsonOperationsDeserializerContext.JsonReader.NodeType != JsonNodeType.StartArray)
				{
					throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_MetadataMustHaveArrayValue(text2, iodataJsonOperationsDeserializerContext.JsonReader.NodeType, text));
				}
				iodataJsonOperationsDeserializerContext.JsonReader.ReadStartArray();
				if (iodataJsonOperationsDeserializerContext.JsonReader.NodeType != JsonNodeType.StartObject)
				{
					throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationMetadataArrayExpectedAnObject(text2, iodataJsonOperationsDeserializerContext.JsonReader.NodeType, text));
				}
				Uri uri = this.ResolveUri(text2);
				while (iodataJsonOperationsDeserializerContext.JsonReader.NodeType == JsonNodeType.StartObject)
				{
					iodataJsonOperationsDeserializerContext.JsonReader.ReadStartObject();
					ODataOperation odataOperation;
					if (isActions)
					{
						odataOperation = new ODataAction();
					}
					else
					{
						odataOperation = new ODataFunction();
					}
					odataOperation.Metadata = uri;
					while (iodataJsonOperationsDeserializerContext.JsonReader.NodeType == JsonNodeType.Property)
					{
						string text3 = iodataJsonOperationsDeserializerContext.JsonReader.ReadPropertyName();
						string text4;
						if ((text4 = text3) != null)
						{
							if (!(text4 == "title"))
							{
								if (text4 == "target")
								{
									if (odataOperation.Target != null)
									{
										throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_MultipleTargetPropertiesInOperation(text2, text));
									}
									string text5 = iodataJsonOperationsDeserializerContext.JsonReader.ReadStringValue("target");
									ReaderValidationUtils.ValidateOperationProperty(text5, text3, text2, text);
									odataOperation.Target = iodataJsonOperationsDeserializerContext.ProcessUriFromPayload(text5);
									continue;
								}
							}
							else
							{
								if (odataOperation.Title != null)
								{
									throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_MultipleOptionalPropertiesInOperation(text3, text2, text));
								}
								string text6 = iodataJsonOperationsDeserializerContext.JsonReader.ReadStringValue("title");
								ReaderValidationUtils.ValidateOperationProperty(text6, text3, text2, text);
								odataOperation.Title = text6;
								continue;
							}
						}
						iodataJsonOperationsDeserializerContext.JsonReader.SkipValue();
					}
					if (odataOperation.Target == null)
					{
						throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationMissingTargetProperty(text2, text));
					}
					iodataJsonOperationsDeserializerContext.JsonReader.ReadEndObject();
					if (isActions)
					{
						iodataJsonOperationsDeserializerContext.AddActionToEntry((ODataAction)odataOperation);
					}
					else
					{
						iodataJsonOperationsDeserializerContext.AddFunctionToEntry((ODataFunction)odataOperation);
					}
				}
				iodataJsonOperationsDeserializerContext.JsonReader.ReadEndArray();
			}
			iodataJsonOperationsDeserializerContext.JsonReader.ReadEndObject();
		}

		/// <summary>
		/// Reads the stream reference metadata from the value of the __mediaresource property.
		/// </summary>
		/// <returns>The value of the stream reference with the metadata properties filled.</returns>
		/// <remarks>
		/// Pre-Condition:  Fails if the current node is not a JsonNodeType.StartObject
		/// Post-Condition: Either a property node or an EndObject node.
		/// </remarks>
		// Token: 0x06001212 RID: 4626 RVA: 0x000442A8 File Offset: 0x000424A8
		private ODataStreamReferenceValue ReadStreamReferenceValue()
		{
			base.JsonReader.ReadStartObject();
			ODataStreamReferenceValue odataStreamReferenceValue = new ODataStreamReferenceValue();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "edit_media"))
					{
						if (!(text2 == "media_src"))
						{
							if (!(text2 == "content_type"))
							{
								if (text2 == "media_etag")
								{
									if (odataStreamReferenceValue.ETag != null)
									{
										throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesForStreamProperty("media_etag"));
									}
									string text3 = base.JsonReader.ReadStringValue("media_etag");
									ODataVerboseJsonReaderUtils.ValidateMediaResourceStringProperty(text3, "media_etag");
									odataStreamReferenceValue.ETag = text3;
									continue;
								}
							}
							else
							{
								if (odataStreamReferenceValue.ContentType != null)
								{
									throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesForStreamProperty("content_type"));
								}
								string text4 = base.JsonReader.ReadStringValue("content_type");
								ODataVerboseJsonReaderUtils.ValidateMediaResourceStringProperty(text4, "content_type");
								odataStreamReferenceValue.ContentType = text4;
								continue;
							}
						}
						else
						{
							if (odataStreamReferenceValue.ReadLink != null)
							{
								throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesForStreamProperty("media_src"));
							}
							string text5 = base.JsonReader.ReadStringValue("media_src");
							ODataVerboseJsonReaderUtils.ValidateMediaResourceStringProperty(text5, "media_src");
							odataStreamReferenceValue.ReadLink = base.ProcessUriFromPayload(text5);
							continue;
						}
					}
					else
					{
						if (odataStreamReferenceValue.EditLink != null)
						{
							throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_MultipleMetadataPropertiesForStreamProperty("edit_media"));
						}
						string text6 = base.JsonReader.ReadStringValue("edit_media");
						ODataVerboseJsonReaderUtils.ValidateMediaResourceStringProperty(text6, "edit_media");
						odataStreamReferenceValue.EditLink = base.ProcessUriFromPayload(text6);
						continue;
					}
				}
				base.JsonReader.SkipValue();
			}
			base.JsonReader.ReadEndObject();
			return odataStreamReferenceValue;
		}

		/// <summary>
		/// Tries to resolve the payload URI using the custom URI resolver. If the custom resolver fails, it returns the actual URI from the payload.
		/// </summary>
		/// <param name="uriFromPayload">the URI to be resolved.</param>
		/// <returns>A resolved URI or the URI from the payload, if the custom resolver fails.</returns>
		// Token: 0x06001213 RID: 4627 RVA: 0x00044464 File Offset: 0x00042664
		private Uri ResolveUri(string uriFromPayload)
		{
			Uri uri = new Uri(uriFromPayload, UriKind.RelativeOrAbsolute);
			Uri uri2 = base.VerboseJsonInputContext.ResolveUri(base.MessageReaderSettings.BaseUri, uri);
			if (uri2 != null)
			{
				return uri2;
			}
			return uri;
		}

		/// <summary>
		/// Validates that the value of a JSON property can represent navigation link.
		/// </summary>
		/// <param name="isCollection">true if the property is entity set reference property; false for a resource reference property.</param>
		// Token: 0x06001214 RID: 4628 RVA: 0x000444A0 File Offset: 0x000426A0
		private void ValidateNavigationLinkPropertyValue(bool isCollection)
		{
			JsonNodeType nodeType = base.JsonReader.NodeType;
			if (nodeType == JsonNodeType.StartArray)
			{
				if (!isCollection)
				{
					throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotReadSingletonNavigationPropertyValue(nodeType));
				}
			}
			else if (nodeType == JsonNodeType.PrimitiveValue && base.JsonReader.Value == null)
			{
				if (isCollection)
				{
					throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotReadCollectionNavigationPropertyValue(nodeType));
				}
			}
			else if (nodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonEntryAndFeedDeserializer_CannotReadNavigationPropertyValue);
			}
		}

		/// <summary>
		/// Determines whether a property of an entry should be skipped during reading.
		/// </summary>
		/// <returns>true if the current property should be skipped; otherwise false.</returns>
		// Token: 0x06001215 RID: 4629 RVA: 0x00044505 File Offset: 0x00042705
		private bool ShouldEntryPropertyBeSkipped()
		{
			return !base.ReadingResponse && base.UseServerFormatBehavior && this.IsDeferredLink(false);
		}

		/// <summary>
		/// Operations deserializer context to pass to JSON operations reader.
		/// </summary>
		// Token: 0x02000236 RID: 566
		private sealed class OperationsDeserializerContext : IODataJsonOperationsDeserializerContext
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="entry">The entry to add operations to.</param>
			/// <param name="verboseJsonEntryAndFeedDeserializer">The deserializer to use.</param>
			// Token: 0x06001216 RID: 4630 RVA: 0x00044520 File Offset: 0x00042720
			public OperationsDeserializerContext(ODataEntry entry, ODataVerboseJsonEntryAndFeedDeserializer verboseJsonEntryAndFeedDeserializer)
			{
				this.entry = entry;
				this.verboseJsonEntryAndFeedDeserializer = verboseJsonEntryAndFeedDeserializer;
			}

			/// <summary>
			/// The JSON reader to read the operations value from.
			/// </summary>
			// Token: 0x170003DE RID: 990
			// (get) Token: 0x06001217 RID: 4631 RVA: 0x00044536 File Offset: 0x00042736
			public JsonReader JsonReader
			{
				get
				{
					return this.verboseJsonEntryAndFeedDeserializer.JsonReader;
				}
			}

			/// <summary>
			/// Given a URI from the payload, this method will try to make it absolute, or fail otherwise.
			/// </summary>
			/// <param name="uriFromPayload">The URI string from the payload to process.</param>
			/// <returns>An absolute URI to report.</returns>
			// Token: 0x06001218 RID: 4632 RVA: 0x00044543 File Offset: 0x00042743
			public Uri ProcessUriFromPayload(string uriFromPayload)
			{
				return this.verboseJsonEntryAndFeedDeserializer.ProcessUriFromPayload(uriFromPayload);
			}

			/// <summary>
			/// Adds the specified action to the current entry.
			/// </summary>
			/// <param name="action">The action whcih is fully populated with the data from the payload.</param>
			// Token: 0x06001219 RID: 4633 RVA: 0x00044551 File Offset: 0x00042751
			public void AddActionToEntry(ODataAction action)
			{
				this.entry.AddAction(action);
			}

			/// <summary>
			/// Adds the specified function to the current entry.
			/// </summary>
			/// <param name="function">The function whcih is fully populated with the data from the payload.</param>
			// Token: 0x0600121A RID: 4634 RVA: 0x0004455F File Offset: 0x0004275F
			public void AddFunctionToEntry(ODataFunction function)
			{
				this.entry.AddFunction(function);
			}

			/// <summary>
			/// The entry to add operations to.
			/// </summary>
			// Token: 0x04000690 RID: 1680
			private ODataEntry entry;

			/// <summary>
			/// The deserializer to use.
			/// </summary>
			// Token: 0x04000691 RID: 1681
			private ODataVerboseJsonEntryAndFeedDeserializer verboseJsonEntryAndFeedDeserializer;
		}
	}
}
