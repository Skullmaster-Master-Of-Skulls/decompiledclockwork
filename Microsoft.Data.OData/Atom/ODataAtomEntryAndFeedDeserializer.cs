using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for entries and feeds.
	/// </summary>
	// Token: 0x0200021C RID: 540
	internal sealed class ODataAtomEntryAndFeedDeserializer : ODataAtomPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x060010B4 RID: 4276 RVA: 0x0003D0E0 File Offset: 0x0003B2E0
		internal ODataAtomEntryAndFeedDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.AtomNamespace = nameTable.Add("http://www.w3.org/2005/Atom");
			this.AtomEntryElementName = nameTable.Add("entry");
			this.AtomCategoryElementName = nameTable.Add("category");
			this.AtomCategoryTermAttributeName = nameTable.Add("term");
			this.AtomCategorySchemeAttributeName = nameTable.Add("scheme");
			this.AtomContentElementName = nameTable.Add("content");
			this.AtomLinkElementName = nameTable.Add("link");
			this.AtomPropertiesElementName = nameTable.Add("properties");
			this.AtomFeedElementName = nameTable.Add("feed");
			this.AtomIdElementName = nameTable.Add("id");
			this.AtomLinkRelationAttributeName = nameTable.Add("rel");
			this.AtomLinkHrefAttributeName = nameTable.Add("href");
			this.MediaLinkEntryContentSourceAttributeName = nameTable.Add("src");
			this.ODataETagAttributeName = nameTable.Add("etag");
			this.ODataCountElementName = nameTable.Add("count");
			this.ODataInlineElementName = nameTable.Add("inline");
			this.ODataActionElementName = nameTable.Add("action");
			this.ODataFunctionElementName = nameTable.Add("function");
			this.ODataOperationMetadataAttribute = nameTable.Add("metadata");
			this.ODataOperationTitleAttribute = nameTable.Add("title");
			this.ODataOperationTargetAttribute = nameTable.Add("target");
			this.atomAnnotationReader = new ODataAtomAnnotationReader(base.AtomInputContext, this);
		}

		/// <summary>
		/// ATOM deserializer for ATOM metadata on entries.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0003D278 File Offset: 0x0003B478
		private ODataAtomEntryMetadataDeserializer EntryMetadataDeserializer
		{
			get
			{
				ODataAtomEntryMetadataDeserializer odataAtomEntryMetadataDeserializer;
				if ((odataAtomEntryMetadataDeserializer = this.entryMetadataDeserializer) == null)
				{
					odataAtomEntryMetadataDeserializer = (this.entryMetadataDeserializer = new ODataAtomEntryMetadataDeserializer(base.AtomInputContext));
				}
				return odataAtomEntryMetadataDeserializer;
			}
		}

		/// <summary>
		/// ATOM deserializer for ATOM metadata on feeds.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x0003D2A4 File Offset: 0x0003B4A4
		private ODataAtomFeedMetadataDeserializer FeedMetadataDeserializer
		{
			get
			{
				ODataAtomFeedMetadataDeserializer odataAtomFeedMetadataDeserializer;
				if ((odataAtomFeedMetadataDeserializer = this.feedMetadataDeserializer) == null)
				{
					odataAtomFeedMetadataDeserializer = (this.feedMetadataDeserializer = new ODataAtomFeedMetadataDeserializer(base.AtomInputContext, false));
				}
				return odataAtomFeedMetadataDeserializer;
			}
		}

		/// <summary>
		/// Flag indicating if ATOM metadata is required to be read by the user.
		/// </summary>
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0003D2D0 File Offset: 0x0003B4D0
		private bool ReadAtomMetadata
		{
			get
			{
				return base.AtomInputContext.MessageReaderSettings.EnableAtomMetadataReading;
			}
		}

		/// <summary>
		/// Ensure a media resource is created for the specified entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="validateMLEPresence">If set to true, this method will validate that marking the entry as MLE
		/// doesn't collide with it already being marked as non-MLE.</param>
		// Token: 0x060010B8 RID: 4280 RVA: 0x0003D2E4 File Offset: 0x0003B4E4
		internal static void EnsureMediaResource(IODataAtomReaderEntryState entryState, bool validateMLEPresence)
		{
			if (validateMLEPresence)
			{
				entryState.MediaLinkEntry = new bool?(true);
			}
			ODataEntry entry = entryState.Entry;
			if (entry.MediaResource == null)
			{
				entry.MediaResource = new ODataStreamReferenceValue();
			}
		}

		/// <summary>
		/// Verified that the reader is positioned on the atom:entry start element node.
		/// </summary>
		// Token: 0x060010B9 RID: 4281 RVA: 0x0003D31C File Offset: 0x0003B51C
		internal void VerifyEntryStart()
		{
			if (base.XmlReader.NodeType != XmlNodeType.Element)
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_ElementExpected(base.XmlReader.NodeType));
			}
			if (!base.XmlReader.NamespaceEquals(this.AtomNamespace) || !base.XmlReader.LocalNameEquals(this.AtomEntryElementName))
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_EntryElementWrongName(base.XmlReader.LocalName, base.XmlReader.NamespaceURI));
			}
		}

		/// <summary>
		/// Read the start of the entry.
		/// This method verifies that the current element is atom:entry and it reads the ETag from it.
		/// </summary>
		/// <param name="entry">The entry instance to fill the properties on.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element   - The method will fail if it's not element called atom:entry
		/// Post-Condition: XmlNodeType.Element   - The atom:entry element
		/// </remarks>
		// Token: 0x060010BA RID: 4282 RVA: 0x0003D39C File Offset: 0x0003B59C
		internal void ReadEntryStart(ODataEntry entry)
		{
			this.VerifyEntryStart();
			while (base.XmlReader.MoveToNextAttribute())
			{
				if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace) && base.XmlReader.LocalNameEquals(this.ODataETagAttributeName))
				{
					entry.ETag = base.XmlReader.Value;
					break;
				}
			}
			base.XmlReader.MoveToElement();
		}

		/// <summary>
		/// Reads the content of an entry (child nodes of the atom:entry, not the atom:content element).
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <returns>A descriptor representing the navigation link detected;
		/// null if no navigation link was found and the end of the entry was reached.</returns>
		/// <remarks>
		/// Pre-Condition:  Anything but Attribute - the child node of the atom:entry element, can be pretty much anything, the method will skip over insignificant nodes and text nodes if found.
		/// Post-Condition: XmlNodeType.EndElement atom:entry - The end of the atom:entry element if no nav. link was found and the end of the entry was reached.
		///                 XmlNodeType.Element atom:link     - The start tag of the atom:link element representing a navigation link.
		/// </remarks>
		// Token: 0x060010BB RID: 4283 RVA: 0x0003D408 File Offset: 0x0003B608
		internal ODataAtomReaderNavigationLinkDescriptor ReadEntryContent(IODataAtomReaderEntryState entryState)
		{
			ODataAtomReaderNavigationLinkDescriptor odataAtomReaderNavigationLinkDescriptor = null;
			while (base.XmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (base.XmlReader.NodeType != XmlNodeType.Element)
				{
					base.XmlReader.Skip();
				}
				else if (base.XmlReader.NamespaceEquals(this.AtomNamespace))
				{
					odataAtomReaderNavigationLinkDescriptor = this.ReadAtomElementInEntry(entryState);
					if (odataAtomReaderNavigationLinkDescriptor != null)
					{
						entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNamesOnNavigationLinkStart(odataAtomReaderNavigationLinkDescriptor.NavigationLink);
						break;
					}
				}
				else if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace))
				{
					if (base.XmlReader.LocalNameEquals(this.AtomPropertiesElementName))
					{
						this.ValidateDuplicateElement(entryState.HasProperties && base.AtomInputContext.UseDefaultFormatBehavior);
						ODataAtomEntryAndFeedDeserializer.EnsureMediaResource(entryState, true);
						base.ReadProperties(entryState.EntityType, entryState.Entry.Properties.ToReadOnlyEnumerable<ODataProperty>("Properties"), entryState.DuplicatePropertyNamesChecker, entryState.CachedEpm != null);
						base.XmlReader.Read();
						entryState.HasProperties = true;
					}
					else if (base.MessageReaderSettings.MaxProtocolVersion < ODataVersion.V3 || !base.ReadingResponse || !this.TryReadOperation(entryState))
					{
						AtomInstanceAnnotation atomInstanceAnnotation;
						if (this.atomAnnotationReader.TryReadAnnotation(out atomInstanceAnnotation))
						{
							if (!atomInstanceAnnotation.IsTargetingCurrentElement)
							{
								throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_AnnotationWithNonDotTarget(atomInstanceAnnotation.Target, atomInstanceAnnotation.TermName));
							}
							entryState.Entry.InstanceAnnotations.Add(new ODataInstanceAnnotation(atomInstanceAnnotation.TermName, atomInstanceAnnotation.Value));
						}
						else if (!this.EntryMetadataDeserializer.TryReadExtensionElementInEntryContent(entryState))
						{
							base.XmlReader.Skip();
						}
					}
				}
				else if (!this.EntryMetadataDeserializer.TryReadExtensionElementInEntryContent(entryState))
				{
					base.XmlReader.Skip();
				}
			}
			return odataAtomReaderNavigationLinkDescriptor;
		}

		/// <summary>
		/// Read the end of the entry.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (empty) atom:entry - The atom:entry empty element to read end of.
		///                 XmlNodeType.EndElement atom:entry      - The end element of atom:entry to read.
		/// Post-Condition: Any                                    - The node right after the entry element.
		/// </remarks>
		// Token: 0x060010BC RID: 4284 RVA: 0x0003D5C7 File Offset: 0x0003B7C7
		internal void ReadEntryEnd()
		{
			base.XmlReader.Read();
		}

		/// <summary>
		/// Read the start of the feed.
		/// This method verifies that the current element is atom:feed.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element   - The method will fail if it's not called atom:feed (but won't validate that it's an element)
		/// Post-Condition: XmlNodeType.Element   - The atom:feed element
		/// </remarks>
		// Token: 0x060010BD RID: 4285 RVA: 0x0003D5D8 File Offset: 0x0003B7D8
		internal void ReadFeedStart()
		{
			if (!base.XmlReader.NamespaceEquals(this.AtomNamespace) || !base.XmlReader.LocalNameEquals(this.AtomFeedElementName))
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_FeedElementWrongName(base.XmlReader.LocalName, base.XmlReader.NamespaceURI));
			}
		}

		/// <summary>
		/// Reads the content of a feed (child nodes of the atom:feed).
		/// </summary>
		/// <param name="feedState">The reader feed state for the feed being read.</param>
		/// <param name="isExpandedLinkContent">true if the feed is inside an expanded link.</param>
		/// <returns>true if an entry was found or false if no more entries were found in the feed.</returns>
		/// <remarks>
		/// Pre-Condition:  Anything but Attribute           - the child node of the atom:feed element, can be pretty much anything, the method will skip over insignificant nodes and text nodes if found.
		/// Post-Condition: XmlNodeType.EndElement atom:feed - The end of the atom:feed element if no entry was found and the end of the feed was reached.
		///                 XmlNodeType.Element atom:entry   - The start tag of the atom:entry element representing an entry in the feed.
		/// </remarks>
		// Token: 0x060010BE RID: 4286 RVA: 0x0003D62C File Offset: 0x0003B82C
		internal bool ReadFeedContent(IODataAtomReaderFeedState feedState, bool isExpandedLinkContent)
		{
			bool flag = false;
			while (base.XmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (base.XmlReader.NodeType != XmlNodeType.Element)
				{
					base.XmlReader.Skip();
				}
				else if (base.XmlReader.NamespaceEquals(this.AtomNamespace))
				{
					if (this.ReadAtomElementInFeed(feedState, isExpandedLinkContent))
					{
						flag = true;
						break;
					}
				}
				else if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace))
				{
					AtomInstanceAnnotation atomInstanceAnnotation;
					if (base.ReadingResponse && base.Version >= ODataVersion.V2 && !isExpandedLinkContent && base.XmlReader.LocalNameEquals(this.ODataCountElementName))
					{
						this.ValidateDuplicateElement(feedState.HasCount);
						long num = (long)AtomValueUtils.ReadPrimitiveValue(base.XmlReader, EdmCoreModel.Instance.GetInt64(true));
						feedState.Feed.Count = new long?(num);
						base.XmlReader.Read();
						feedState.HasCount = true;
					}
					else if (this.atomAnnotationReader.TryReadAnnotation(out atomInstanceAnnotation))
					{
						if (isExpandedLinkContent)
						{
							throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_EncounteredAnnotationInNestedFeed);
						}
						if (!atomInstanceAnnotation.IsTargetingCurrentElement)
						{
							throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_AnnotationWithNonDotTarget(atomInstanceAnnotation.Target, atomInstanceAnnotation.TermName));
						}
						feedState.Feed.InstanceAnnotations.Add(new ODataInstanceAnnotation(atomInstanceAnnotation.TermName, atomInstanceAnnotation.Value));
					}
					else
					{
						base.XmlReader.Skip();
					}
				}
				else
				{
					base.XmlReader.Skip();
				}
			}
			return flag;
		}

		/// <summary>
		/// Read the end of the feed.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (empty) atom:feed - The atom:feed empty element to read end of.
		///                 XmlNodeType.EndElement atom:feed      - The end element of atom:feed to read.
		/// Post-Condition: Any                                   - The node right after the entry element.
		/// </remarks>
		// Token: 0x060010BF RID: 4287 RVA: 0x0003D79F File Offset: 0x0003B99F
		internal void ReadFeedEnd()
		{
			base.XmlReader.Read();
		}

		/// <summary>
		/// Read the content of the navigation link before any expansion was found.
		/// </summary>
		/// <returns>
		/// An enumeration value indicating what content was found:
		/// None - no m:inline was found, the link is deferred. The reader is positioned on the atom:link end element.
		/// Empty - empty m:inline was found - usually means null entry. The reader is positioned on empty start m:inline or end element m:inline.
		/// Entry - expanded entry was found. The reader is positioned on the atom:entry element.
		/// Feed - expanded feed was found. The reader is positioned on the atom:feed element.
		/// </returns>
		/// <remarks>
		/// Pre-Condition:  Any                                  - a node in the atom:link content.
		/// Post-Condition: XmlNodeType.EndElement atom:link     - the end of the navigation link was reached.
		///                 XmlNodeType.Element atom:feed        - an expanded feed was found.
		///                 XmlNodeType.Element atom:entry       - an expanded entry was found.
		///                 XmlNodeType.Element (empty) m:inline - empty inline was found.
		///                 XmlNodeType.EndElement m:inline      - empty inline was found.
		/// </remarks>
		// Token: 0x060010C0 RID: 4288 RVA: 0x0003D7AD File Offset: 0x0003B9AD
		internal ODataAtomDeserializerExpandedNavigationLinkContent ReadNavigationLinkContentBeforeExpansion()
		{
			if (!this.ReadNavigationLinkContent())
			{
				return ODataAtomDeserializerExpandedNavigationLinkContent.None;
			}
			if (base.XmlReader.IsEmptyElement)
			{
				return ODataAtomDeserializerExpandedNavigationLinkContent.Empty;
			}
			base.XmlReader.Read();
			return this.ReadInlineElementContent();
		}

		/// <summary>
		/// Determines if the reader is positioned on the m:inline end element or empty m:inline start element.
		/// </summary>
		/// <returns>true if the reader is on m:inline end element or m:inline empty start element; false otherwise.</returns>
		// Token: 0x060010C1 RID: 4289 RVA: 0x0003D7DC File Offset: 0x0003B9DC
		internal bool IsReaderOnInlineEndElement()
		{
			return base.XmlReader.LocalNameEquals(this.ODataInlineElementName) && base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace) && ((base.XmlReader.NodeType == XmlNodeType.Element && base.XmlReader.IsEmptyElement) || base.XmlReader.NodeType == XmlNodeType.EndElement);
		}

		/// <summary>
		/// Skips everything until an end-element for atom:link is found.
		/// </summary>
		/// <remarks>
		/// This method should only be used to skip the rest of the link content after the ReadNavigationLinkContentBeforeExpansion was called.
		/// Pre-Condition:  XmlNodeType.Element atom:entry       - start of the expanded entry
		///                 XmlNodeType.Element atom:feed        - start of the expanded feed
		///                 XmlNodeType.Element (empty) m:inline - empty m:inline element (emptyInline = true)
		///                 XmlNodeType.EndElement m:inline      - end of the m:inline element.
		/// Post-Condition: XmlNodeType.EndElement atom:link     - the end element of the navigation link.
		/// </remarks>
		// Token: 0x060010C2 RID: 4290 RVA: 0x0003D844 File Offset: 0x0003BA44
		internal void SkipNavigationLinkContentOnExpansion()
		{
			do
			{
				base.XmlReader.Skip();
			}
			while (base.XmlReader.NodeType != XmlNodeType.EndElement || !base.XmlReader.LocalNameEquals(this.AtomLinkElementName) || !base.XmlReader.NamespaceEquals(this.AtomNamespace));
		}

		/// <summary>
		/// Read the content of the navigation link after the expansion was found.
		/// The method returns when the entire atom:link was read.
		/// </summary>
		/// <param name="emptyInline">
		/// true if the reader is positioned on the empty start tag or end tag of the m:inline element.
		/// false if the reader is inside m:inline (or on the end tag of m:inline).
		/// </param>
		/// <remarks>
		/// Pre-Condition:  Any                                  - child node of the m:inline element (emptyInline == false)
		///                 XmlNodeType.Element (empty) m:inline - empty m:inline element (emptyInline = true)
		///                 XmlNodeType.EndElement m:inline      - end of the m:inline element.
		/// Post-Condition: XmlNodeType.EndElement atom:link     - the end element of the navigation link.
		/// </remarks>
		// Token: 0x060010C3 RID: 4291 RVA: 0x0003D894 File Offset: 0x0003BA94
		internal void ReadNavigationLinkContentAfterExpansion(bool emptyInline)
		{
			if (!emptyInline)
			{
				ODataAtomDeserializerExpandedNavigationLinkContent odataAtomDeserializerExpandedNavigationLinkContent = this.ReadInlineElementContent();
				if (odataAtomDeserializerExpandedNavigationLinkContent != ODataAtomDeserializerExpandedNavigationLinkContent.Empty)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleExpansionsInInline(odataAtomDeserializerExpandedNavigationLinkContent.ToString()));
				}
			}
			base.XmlReader.Read();
			if (this.ReadNavigationLinkContent())
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleInlineElementsInLink);
			}
		}

		/// <summary>
		/// Read the end of the navigation link.
		/// </summary>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (empty) atom:link  - the empty atom:link element of a deferred navigation link.
		///                 XmlNodeType.EndElement atom:link       - the end element atom:link.
		/// Post-Condition: Any                                    - The node right after the link element.
		/// </remarks>
		// Token: 0x060010C4 RID: 4292 RVA: 0x0003D8E4 File Offset: 0x0003BAE4
		internal void ReadNavigationLinkEnd()
		{
			base.XmlReader.Read();
		}

		/// <summary>
		/// Reads the entry content in buffering mode and looks for the type name (the category element with the right attributes).
		/// </summary>
		/// <returns>The type name if one of found or null if none was found.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element   - the atom:entry element
		/// Post-Condition: XmlNodeType.Element   - the atom:entry element on which the reader started.
		/// </remarks>
		// Token: 0x060010C5 RID: 4293 RVA: 0x0003D8F4 File Offset: 0x0003BAF4
		internal string FindTypeName()
		{
			base.XmlReader.MoveToElement();
			base.XmlReader.StartBuffering();
			try
			{
				if (!base.XmlReader.IsEmptyElement)
				{
					base.XmlReader.Read();
					string text;
					for (;;)
					{
						XmlNodeType nodeType = base.XmlReader.NodeType;
						if (nodeType != XmlNodeType.Element)
						{
							if (nodeType == XmlNodeType.EndElement)
							{
								goto IL_013D;
							}
							base.XmlReader.Skip();
						}
						else
						{
							if (base.XmlReader.NamespaceEquals(this.AtomNamespace) && base.XmlReader.LocalNameEquals(this.AtomCategoryElementName))
							{
								text = null;
								bool flag = false;
								while (base.XmlReader.MoveToNextAttribute())
								{
									bool flag2 = base.XmlReader.NamespaceEquals(this.EmptyNamespace);
									if (flag2 || (base.UseClientFormatBehavior && base.XmlReader.NamespaceEquals(this.AtomNamespace)))
									{
										if (base.XmlReader.LocalNameEquals(this.AtomCategorySchemeAttributeName))
										{
											if (string.CompareOrdinal(base.XmlReader.Value, base.MessageReaderSettings.ReaderBehavior.ODataTypeScheme) == 0)
											{
												flag = true;
											}
										}
										else if (base.XmlReader.LocalNameEquals(this.AtomCategoryTermAttributeName) && (text == null || !flag2))
										{
											text = base.XmlReader.Value;
										}
									}
								}
								if (flag)
								{
									break;
								}
							}
							base.XmlReader.Skip();
						}
					}
					return text;
					IL_013D:
					return null;
				}
			}
			finally
			{
				base.XmlReader.StopBuffering();
			}
			return null;
		}

		/// <summary>
		/// Returns an existing stream property value if it already exists in the list of OData properties otherwise creates a new 
		/// ODataProperty for the stream property and returns the value of that property.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="streamPropertyName">The name of the stream property to return.</param>
		/// <returns>A new or an existing stream property value.</returns>
		// Token: 0x060010C6 RID: 4294 RVA: 0x0003DAA0 File Offset: 0x0003BCA0
		private ODataStreamReferenceValue GetNewOrExistingStreamPropertyValue(IODataAtomReaderEntryState entryState, string streamPropertyName)
		{
			ReadOnlyEnumerable<ODataProperty> readOnlyEnumerable = entryState.Entry.Properties.ToReadOnlyEnumerable<ODataProperty>("Properties");
			ODataProperty odataProperty = readOnlyEnumerable.FirstOrDefault<ODataProperty>((ODataProperty p) => string.CompareOrdinal(p.Name, streamPropertyName) == 0);
			ODataStreamReferenceValue odataStreamReferenceValue;
			if (odataProperty == null)
			{
				IEdmProperty edmProperty = ReaderValidationUtils.ValidateLinkPropertyDefined(streamPropertyName, entryState.EntityType, base.MessageReaderSettings);
				odataStreamReferenceValue = new ODataStreamReferenceValue();
				odataProperty = new ODataProperty
				{
					Name = streamPropertyName,
					Value = odataStreamReferenceValue
				};
				ReaderValidationUtils.ValidateStreamReferenceProperty(odataProperty, entryState.EntityType, edmProperty, base.MessageReaderSettings);
				entryState.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataProperty);
				readOnlyEnumerable.AddToSourceList(odataProperty);
			}
			else
			{
				odataStreamReferenceValue = odataProperty.Value as ODataStreamReferenceValue;
				if (odataStreamReferenceValue == null)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_StreamPropertyDuplicatePropertyName(streamPropertyName));
				}
			}
			return odataStreamReferenceValue;
		}

		/// <summary>
		/// If the <paramref name="duplicateElementFound" /> is true, then the default behavior should throw.
		/// </summary>
		/// <remarks>This method assumes the reader is positioned on the duplicated element.</remarks>
		/// <param name="duplicateElementFound">Used to determine if duplicate check should throw an exception.</param>
		// Token: 0x060010C7 RID: 4295 RVA: 0x0003DB72 File Offset: 0x0003BD72
		private void ValidateDuplicateElement(bool duplicateElementFound)
		{
			if (duplicateElementFound)
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_DuplicateElements(base.XmlReader.NamespaceURI, base.XmlReader.LocalName));
			}
		}

		/// <summary>
		/// Reads an ATOM element inside the atom:entry from the input.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <returns>
		/// If the atom element is representing a navigation link a descriptor for that link is returned,
		/// otherwise null.
		/// </returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element in ATOM namespace - The element in ATOM namespace to read.
		/// Post-Condition: Any                                   - The node after the ATOM element if it's not a navigation link.
		///                 XmlNodeType.Element atom:link         - The start tag of atom:link if it's a navigation link.
		/// </remarks>
		// Token: 0x060010C8 RID: 4296 RVA: 0x0003DB98 File Offset: 0x0003BD98
		private ODataAtomReaderNavigationLinkDescriptor ReadAtomElementInEntry(IODataAtomReaderEntryState entryState)
		{
			if (base.XmlReader.LocalNameEquals(this.AtomContentElementName))
			{
				this.ReadAtomContentElement(entryState);
			}
			else if (base.XmlReader.LocalNameEquals(this.AtomIdElementName))
			{
				this.ReadAtomIdElementInEntry(entryState);
			}
			else if (base.XmlReader.LocalNameEquals(this.AtomCategoryElementName))
			{
				string attribute = base.XmlReader.GetAttribute(this.AtomCategorySchemeAttributeName, this.EmptyNamespace);
				if (attribute != null && string.CompareOrdinal(attribute, base.MessageReaderSettings.ReaderBehavior.ODataTypeScheme) == 0)
				{
					this.ValidateDuplicateElement(entryState.HasTypeNameCategory && base.AtomInputContext.UseDefaultFormatBehavior);
					if (this.ReadAtomMetadata)
					{
						entryState.AtomEntryMetadata.CategoryWithTypeName = this.EntryMetadataDeserializer.ReadAtomCategoryElement();
					}
					else
					{
						base.XmlReader.Skip();
					}
					entryState.HasTypeNameCategory = true;
				}
				else if (entryState.CachedEpm != null || this.ReadAtomMetadata)
				{
					this.EntryMetadataDeserializer.ReadAtomCategoryElementInEntryContent(entryState);
				}
				else
				{
					base.XmlReader.Skip();
				}
			}
			else
			{
				if (base.XmlReader.LocalNameEquals(this.AtomLinkElementName))
				{
					return this.ReadAtomLinkElementInEntry(entryState);
				}
				if (entryState.CachedEpm != null || this.ReadAtomMetadata)
				{
					this.EntryMetadataDeserializer.ReadAtomElementInEntryContent(entryState);
				}
				else
				{
					base.XmlReader.Skip();
				}
			}
			return null;
		}

		/// <summary>
		/// Reads the atom:content element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:content  - The atom:content element to read.
		/// Post-Condition:  Any                               - The node after the atom:content element.
		/// </remarks>
		// Token: 0x060010C9 RID: 4297 RVA: 0x0003DCEC File Offset: 0x0003BEEC
		private void ReadAtomContentElement(IODataAtomReaderEntryState entryState)
		{
			this.ValidateDuplicateElement(entryState.HasContent && base.AtomInputContext.UseDefaultFormatBehavior);
			if (base.AtomInputContext.UseClientFormatBehavior)
			{
				entryState.HasProperties = false;
			}
			string text;
			string text2;
			this.ReadAtomContentAttributes(out text, out text2);
			if (text2 != null)
			{
				ODataEntry entry = entryState.Entry;
				ODataAtomEntryAndFeedDeserializer.EnsureMediaResource(entryState, true);
				if (!base.AtomInputContext.UseServerFormatBehavior)
				{
					entry.MediaResource.ReadLink = base.ProcessUriFromPayload(text2, base.XmlReader.XmlBaseUri);
				}
				entry.MediaResource.ContentType = text;
				if (!base.XmlReader.TryReadEmptyElement())
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_ContentWithSourceLinkIsNotEmpty);
				}
			}
			else
			{
				bool flag = string.IsNullOrEmpty(text);
				if (flag && base.AtomInputContext.UseClientFormatBehavior)
				{
					base.XmlReader.SkipElementContent();
				}
				string text3 = text;
				if (!flag)
				{
					text3 = this.VerifyAtomContentMediaType(text);
				}
				entryState.MediaLinkEntry = new bool?(false);
				base.XmlReader.MoveToElement();
				if (!base.XmlReader.IsEmptyElement && base.XmlReader.NodeType != XmlNodeType.EndElement)
				{
					if (string.IsNullOrEmpty(text3))
					{
						base.XmlReader.ReadElementContentValue();
					}
					else
					{
						base.XmlReader.ReadStartElement();
						while (base.XmlReader.NodeType != XmlNodeType.EndElement)
						{
							XmlNodeType nodeType = base.XmlReader.NodeType;
							if (nodeType != XmlNodeType.Element)
							{
								if (nodeType != XmlNodeType.EndElement)
								{
									base.XmlReader.Skip();
								}
							}
							else
							{
								if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace))
								{
									if (!base.XmlReader.LocalNameEquals(this.AtomPropertiesElementName))
									{
										throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_ContentWithInvalidNode(base.XmlReader.LocalName));
									}
									this.ValidateDuplicateElement(entryState.HasProperties && base.AtomInputContext.UseDefaultFormatBehavior);
									if (base.UseClientFormatBehavior && entryState.HasProperties)
									{
										base.XmlReader.SkipElementContent();
									}
									else
									{
										base.ReadProperties(entryState.EntityType, entryState.Entry.Properties.ToReadOnlyEnumerable<ODataProperty>("Properties"), entryState.DuplicatePropertyNamesChecker, entryState.CachedEpm != null);
									}
									entryState.HasProperties = true;
								}
								else
								{
									base.XmlReader.SkipElementContent();
								}
								base.XmlReader.Read();
							}
						}
					}
				}
			}
			base.XmlReader.Read();
			entryState.HasContent = true;
		}

		/// <summary>
		/// Reads the attributes of the &lt;atom:content&gt; element.
		/// </summary>
		/// <param name="contentType">The content type attribute value (or null if not found).</param>
		/// <param name="contentSource">The content source attribute value (or null if not found).</param>
		// Token: 0x060010CA RID: 4298 RVA: 0x0003DF4C File Offset: 0x0003C14C
		private void ReadAtomContentAttributes(out string contentType, out string contentSource)
		{
			contentType = null;
			contentSource = null;
			while (base.XmlReader.MoveToNextAttribute())
			{
				bool flag = base.XmlReader.NamespaceEquals(this.EmptyNamespace);
				if (flag || (base.UseClientFormatBehavior && base.XmlReader.NamespaceEquals(this.AtomNamespace)))
				{
					if (base.XmlReader.LocalNameEquals(this.AtomTypeAttributeName))
					{
						if (!flag || contentType == null)
						{
							contentType = base.XmlReader.Value;
						}
					}
					else if (base.XmlReader.LocalNameEquals(this.MediaLinkEntryContentSourceAttributeName) && (!flag || contentSource == null))
					{
						contentSource = base.XmlReader.Value;
					}
				}
			}
		}

		/// <summary>
		/// Reads the atom:id element in the atom:entry element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:id - The atom:id element to read.
		/// Post-Condition:  Any                         - The node after the atom:id element.
		/// </remarks>
		// Token: 0x060010CB RID: 4299 RVA: 0x0003DFF4 File Offset: 0x0003C1F4
		private void ReadAtomIdElementInEntry(IODataAtomReaderEntryState entryState)
		{
			this.ValidateDuplicateElement(entryState.HasId && base.AtomInputContext.UseDefaultFormatBehavior);
			string text = base.XmlReader.ReadElementValue();
			if (!base.AtomInputContext.UseClientFormatBehavior || !entryState.HasId)
			{
				entryState.Entry.Id = ((text != null && text.Length == 0) ? null : text);
			}
			entryState.HasId = true;
		}

		/// <summary>
		/// Reads the atom:link element in atom:entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <returns>
		/// If the link is a navigation link the method returns a descriptor representing that link,
		/// otherwise the method returns null.
		/// </returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:link  - The atom:link element to read.
		/// Post-Condition:  Any                            - The node after the atom:link element if it's not a navigation link.
		///                  XmlNodeType.Element atom:link  - The atom:link start tag if it's a navigation link.
		/// </remarks>
		// Token: 0x060010CC RID: 4300 RVA: 0x0003E060 File Offset: 0x0003C260
		private ODataAtomReaderNavigationLinkDescriptor ReadAtomLinkElementInEntry(IODataAtomReaderEntryState entryState)
		{
			string text;
			string text2;
			this.ReadAtomLinkRelationAndHRef(out text, out text2);
			if (text != null)
			{
				bool flag = false;
				if (!base.AtomInputContext.UseServerFormatBehavior && this.TryReadAtomStandardRelationLinkInEntry(entryState, text, text2))
				{
					return null;
				}
				string text3 = AtomUtils.UnescapeAtomLinkRelationAttribute(text);
				if (text3 != null)
				{
					if (!base.AtomInputContext.UseServerFormatBehavior)
					{
						string nameFromAtomLinkRelationAttribute = AtomUtils.GetNameFromAtomLinkRelationAttribute(text3, "http://www.iana.org/assignments/relation/");
						if (nameFromAtomLinkRelationAttribute != null && this.TryReadAtomStandardRelationLinkInEntry(entryState, nameFromAtomLinkRelationAttribute, text2))
						{
							return null;
						}
					}
					ODataAtomReaderNavigationLinkDescriptor odataAtomReaderNavigationLinkDescriptor = this.TryReadNavigationLinkInEntry(entryState, text3, text2);
					if (odataAtomReaderNavigationLinkDescriptor != null)
					{
						return odataAtomReaderNavigationLinkDescriptor;
					}
					if (this.TryReadStreamPropertyLinkInEntry(entryState, text3, text2, out flag))
					{
						return null;
					}
					if (!flag && this.TryReadAssociationLinkInEntry(entryState, text3, text2))
					{
						return null;
					}
				}
			}
			if (entryState.CachedEpm != null || this.ReadAtomMetadata)
			{
				AtomLinkMetadata atomLinkMetadata = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(text, text2);
				if (atomLinkMetadata != null)
				{
					entryState.AtomEntryMetadata.AddLink(atomLinkMetadata);
				}
			}
			base.XmlReader.Skip();
			return null;
		}

		/// <summary>
		/// Reads the atom:link element with one of the standard relation values in the atom:entry element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="linkRelation">The rel attribute value for the link.</param>
		/// <param name="linkHRef">The href attribute value for the link (or null if the href attribute was not present).</param>
		/// <returns>If the rel was one of the recognized standard relations and this method read the link
		/// the return value is true. Otherwise the method doesn't move the reader and returns false.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:link  - The atom:link element to read.
		/// Post-Condition:  Any                            - The node after the atom:link element if the link was read by this method.
		///                  XmlNodeType.Element atom:link  - The atom:link element to read if the link was not read by this method.
		/// </remarks>
		// Token: 0x060010CD RID: 4301 RVA: 0x0003E13C File Offset: 0x0003C33C
		private bool TryReadAtomStandardRelationLinkInEntry(IODataAtomReaderEntryState entryState, string linkRelation, string linkHRef)
		{
			if (string.CompareOrdinal(linkRelation, "edit") == 0)
			{
				if (entryState.HasEditLink && base.AtomInputContext.UseDefaultFormatBehavior)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleLinksInEntry("edit"));
				}
				if (linkHRef != null && (!base.AtomInputContext.UseClientFormatBehavior || !entryState.HasEditLink))
				{
					entryState.Entry.EditLink = base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri);
				}
				if (this.ReadAtomMetadata)
				{
					entryState.AtomEntryMetadata.EditLink = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(linkRelation, linkHRef);
				}
				entryState.HasEditLink = true;
				base.XmlReader.Skip();
				return true;
			}
			else if (string.CompareOrdinal(linkRelation, "self") == 0)
			{
				if (entryState.HasReadLink && base.AtomInputContext.UseDefaultFormatBehavior)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleLinksInEntry("self"));
				}
				if (linkHRef != null && (!base.AtomInputContext.UseClientFormatBehavior || !entryState.HasReadLink))
				{
					entryState.Entry.ReadLink = base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri);
				}
				if (this.ReadAtomMetadata)
				{
					entryState.AtomEntryMetadata.SelfLink = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(linkRelation, linkHRef);
				}
				entryState.HasReadLink = true;
				base.XmlReader.Skip();
				return true;
			}
			else
			{
				if (string.CompareOrdinal(linkRelation, "edit-media") != 0)
				{
					return false;
				}
				if (entryState.HasEditMediaLink && base.AtomInputContext.UseDefaultFormatBehavior)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleLinksInEntry("edit-media"));
				}
				if (!base.AtomInputContext.UseClientFormatBehavior || !entryState.HasEditMediaLink)
				{
					ODataAtomEntryAndFeedDeserializer.EnsureMediaResource(entryState, !base.UseClientFormatBehavior);
					ODataEntry entry = entryState.Entry;
					if (linkHRef != null)
					{
						entry.MediaResource.EditLink = base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri);
					}
					string attribute = base.XmlReader.GetAttribute(this.ODataETagAttributeName, base.XmlReader.ODataMetadataNamespace);
					if (attribute != null)
					{
						entry.MediaResource.ETag = attribute;
					}
					if (this.ReadAtomMetadata)
					{
						AtomLinkMetadata atomLinkMetadata = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(linkRelation, linkHRef);
						entry.MediaResource.SetAnnotation<AtomStreamReferenceMetadata>(new AtomStreamReferenceMetadata
						{
							EditLink = atomLinkMetadata
						});
					}
				}
				entryState.HasEditMediaLink = true;
				base.XmlReader.Skip();
				return true;
			}
		}

		/// <summary>
		/// Reads a navigation link in entry element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="linkRelation">The value of the rel attribute of the link to read, unescaped parsed URI.</param>
		/// <param name="linkHRef">The value of the href attribute of the link to read.</param>
		/// <returns>A descriptor of a navigation link if a navigation link was found; null otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element atom:link - the start tag of the atom:link element to read.
		/// Post-Condition: XmlNodeType.Element atom:link - the start tag of the atom:link element - the reader doesn't move
		/// </remarks>
		// Token: 0x060010CE RID: 4302 RVA: 0x0003E378 File Offset: 0x0003C578
		private ODataAtomReaderNavigationLinkDescriptor TryReadNavigationLinkInEntry(IODataAtomReaderEntryState entryState, string linkRelation, string linkHRef)
		{
			string nameFromAtomLinkRelationAttribute = AtomUtils.GetNameFromAtomLinkRelationAttribute(linkRelation, "http://schemas.microsoft.com/ado/2007/08/dataservices/related/");
			if (string.IsNullOrEmpty(nameFromAtomLinkRelationAttribute))
			{
				return null;
			}
			IEdmNavigationProperty edmNavigationProperty = ReaderValidationUtils.ValidateNavigationPropertyDefined(nameFromAtomLinkRelationAttribute, entryState.EntityType, base.MessageReaderSettings);
			ODataNavigationLink odataNavigationLink = new ODataNavigationLink
			{
				Name = nameFromAtomLinkRelationAttribute
			};
			string attribute = base.XmlReader.GetAttribute(this.AtomTypeAttributeName, this.EmptyNamespace);
			if (!string.IsNullOrEmpty(attribute))
			{
				bool flag;
				bool flag2;
				if (!AtomUtils.IsExactNavigationLinkTypeMatch(attribute, out flag, out flag2))
				{
					string text;
					string text2;
					IList<KeyValuePair<string, string>> list = HttpUtils.ReadMimeType(attribute, out text, out text2);
					if (!HttpUtils.CompareMediaTypeNames(text, "application/atom+xml"))
					{
						return null;
					}
					string text3 = null;
					if (list != null)
					{
						for (int i = 0; i < list.Count; i++)
						{
							KeyValuePair<string, string> keyValuePair = list[i];
							if (HttpUtils.CompareMediaTypeParameterNames("type", keyValuePair.Key))
							{
								text3 = keyValuePair.Value;
								break;
							}
						}
					}
					if (text3 != null)
					{
						if (string.Compare(text3, "entry", StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag = true;
						}
						else if (string.Compare(text3, "feed", StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag2 = true;
						}
					}
				}
				if (flag)
				{
					if (!base.UseClientFormatBehavior)
					{
						odataNavigationLink.IsCollection = new bool?(false);
					}
				}
				else if (flag2)
				{
					odataNavigationLink.IsCollection = new bool?(true);
				}
			}
			if (linkHRef != null)
			{
				odataNavigationLink.Url = base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri);
			}
			base.XmlReader.MoveToElement();
			AtomLinkMetadata atomLinkMetadata = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(linkRelation, linkHRef);
			if (atomLinkMetadata != null)
			{
				odataNavigationLink.SetAnnotation<AtomLinkMetadata>(atomLinkMetadata);
			}
			return new ODataAtomReaderNavigationLinkDescriptor(odataNavigationLink, edmNavigationProperty);
		}

		/// <summary>
		/// Reads a stream property edit or read link in an atom:entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="linkRelation">The rel attribute value for the link, unescaped parsed URI.</param>
		/// <param name="linkHRef">The href attribute value for the link (or null if the href attribute was not present).</param>
		/// <param name="isStreamPropertyLink">true if the link is a stream property read or edit link; otherwise false.</param>
		/// <returns>true, if the named stream was read successfully, false otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:link  - The atom:link element to read.
		/// Post-Condition:  Any                            - The node after the atom:link element if the link was read by this method.
		///                  XmlNodeType.Element atom:link  - The atom:link element to read if the link was not read by this method.
		/// </remarks>
		// Token: 0x060010CF RID: 4303 RVA: 0x0003E4F8 File Offset: 0x0003C6F8
		private bool TryReadStreamPropertyLinkInEntry(IODataAtomReaderEntryState entryState, string linkRelation, string linkHRef, out bool isStreamPropertyLink)
		{
			string text = AtomUtils.GetNameFromAtomLinkRelationAttribute(linkRelation, "http://schemas.microsoft.com/ado/2007/08/dataservices/edit-media/");
			if (text != null)
			{
				isStreamPropertyLink = true;
				return this.ReadStreamPropertyLinkInEntry(entryState, text, linkRelation, linkHRef, true);
			}
			text = AtomUtils.GetNameFromAtomLinkRelationAttribute(linkRelation, "http://schemas.microsoft.com/ado/2007/08/dataservices/mediaresource/");
			if (text != null)
			{
				isStreamPropertyLink = true;
				return this.ReadStreamPropertyLinkInEntry(entryState, text, linkRelation, linkHRef, false);
			}
			isStreamPropertyLink = false;
			return false;
		}

		/// <summary>
		/// Reads a stream property link in an atom:entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="streamPropertyName">The name of the stream property that is being read.</param>
		/// <param name="linkRelation">The rel attribute value for the link.</param>
		/// <param name="linkHRef">The href attribute value for the link (or null if the href attribute was not present).</param>
		/// <param name="editLink">true if we are reading an edit link; otherwise false.</param>
		/// <returns>true if the stream property link was read; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:link  - The atom:link element to read.
		/// Post-Condition:  Any                            - The node after the atom:link element if the link was read by this method.
		///                  XmlNodeType.Element atom:link  - The atom:link element to read if the link was not read by this method.
		/// </remarks>
		// Token: 0x060010D0 RID: 4304 RVA: 0x0003E548 File Offset: 0x0003C748
		private bool ReadStreamPropertyLinkInEntry(IODataAtomReaderEntryState entryState, string streamPropertyName, string linkRelation, string linkHRef, bool editLink)
		{
			if (!base.ReadingResponse || base.Version < ODataVersion.V3)
			{
				return false;
			}
			if (streamPropertyName.Length == 0)
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_StreamPropertyWithEmptyName);
			}
			ODataStreamReferenceValue newOrExistingStreamPropertyValue = this.GetNewOrExistingStreamPropertyValue(entryState, streamPropertyName);
			AtomStreamReferenceMetadata atomStreamReferenceMetadata = null;
			if (this.ReadAtomMetadata)
			{
				atomStreamReferenceMetadata = newOrExistingStreamPropertyValue.GetAnnotation<AtomStreamReferenceMetadata>();
				if (atomStreamReferenceMetadata == null)
				{
					atomStreamReferenceMetadata = new AtomStreamReferenceMetadata();
					newOrExistingStreamPropertyValue.SetAnnotation<AtomStreamReferenceMetadata>(atomStreamReferenceMetadata);
				}
			}
			Uri uri = ((linkHRef == null) ? null : base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri));
			if (editLink)
			{
				if (newOrExistingStreamPropertyValue.EditLink != null)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleEditLinks(streamPropertyName));
				}
				newOrExistingStreamPropertyValue.EditLink = uri;
				if (this.ReadAtomMetadata)
				{
					atomStreamReferenceMetadata.EditLink = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(linkRelation, linkHRef);
				}
			}
			else
			{
				if (newOrExistingStreamPropertyValue.ReadLink != null)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleReadLinks(streamPropertyName));
				}
				newOrExistingStreamPropertyValue.ReadLink = uri;
				if (this.ReadAtomMetadata)
				{
					atomStreamReferenceMetadata.SelfLink = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(linkRelation, linkHRef);
				}
			}
			string attribute = base.XmlReader.GetAttribute(this.AtomTypeAttributeName, this.EmptyNamespace);
			if (attribute != null && newOrExistingStreamPropertyValue.ContentType != null && !HttpUtils.CompareMediaTypeNames(attribute, newOrExistingStreamPropertyValue.ContentType))
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_StreamPropertyWithMultipleContentTypes(streamPropertyName));
			}
			newOrExistingStreamPropertyValue.ContentType = attribute;
			if (editLink)
			{
				string attribute2 = base.XmlReader.GetAttribute(this.ODataETagAttributeName, base.XmlReader.ODataMetadataNamespace);
				newOrExistingStreamPropertyValue.ETag = attribute2;
			}
			base.XmlReader.Skip();
			return true;
		}

		/// <summary>
		/// Reads a an association link in atom:entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="linkRelation">The rel attribute value for the link, unescaped parsed URI.</param>
		/// <param name="linkHRef">The href attribute value for the link (or null if the href attribute was not present).</param>
		/// <returns>true, if the association link was read succesfully, false otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:link  - The atom:link element to read.
		/// Post-Condition:  Any                            - The node after the atom:link element if the link was read by this method.
		///                  XmlNodeType.Element atom:link  - The atom:link element to read if the link was not read by this method.
		/// </remarks>
		// Token: 0x060010D1 RID: 4305 RVA: 0x0003E6BC File Offset: 0x0003C8BC
		private bool TryReadAssociationLinkInEntry(IODataAtomReaderEntryState entryState, string linkRelation, string linkHRef)
		{
			string nameFromAtomLinkRelationAttribute = AtomUtils.GetNameFromAtomLinkRelationAttribute(linkRelation, "http://schemas.microsoft.com/ado/2007/08/dataservices/relatedlinks/");
			if (string.IsNullOrEmpty(nameFromAtomLinkRelationAttribute) || !base.ReadingResponse || base.MessageReaderSettings.MaxProtocolVersion < ODataVersion.V3)
			{
				return false;
			}
			ReaderValidationUtils.ValidateNavigationPropertyDefined(nameFromAtomLinkRelationAttribute, entryState.EntityType, base.MessageReaderSettings);
			string attribute = base.XmlReader.GetAttribute(this.AtomTypeAttributeName, this.EmptyNamespace);
			if (attribute != null && !HttpUtils.CompareMediaTypeNames(attribute, "application/xml"))
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_InvalidTypeAttributeOnAssociationLink(nameFromAtomLinkRelationAttribute));
			}
			ODataAssociationLink odataAssociationLink = new ODataAssociationLink
			{
				Name = nameFromAtomLinkRelationAttribute
			};
			if (linkHRef != null)
			{
				odataAssociationLink.Url = base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri);
			}
			ReaderUtils.CheckForDuplicateAssociationLinkAndUpdateNavigationLink(entryState.DuplicatePropertyNamesChecker, odataAssociationLink);
			entryState.Entry.AddAssociationLink(odataAssociationLink);
			AtomLinkMetadata atomLinkMetadata = this.EntryMetadataDeserializer.ReadAtomLinkElementInEntryContent(linkRelation, linkHRef);
			if (atomLinkMetadata != null)
			{
				odataAssociationLink.SetAnnotation<AtomLinkMetadata>(atomLinkMetadata);
			}
			base.XmlReader.Skip();
			return true;
		}

		/// <summary>
		/// Reads a an m:action or m:function in atom:entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <returns>true, if the m:action or m:function was read succesfully, false otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element m:action|m:function - The m:action or m:function element to read.
		/// Post-Condition:  Any                                     - The node after the m:action or m:function element if it was read by this method.
		///                  XmlNodeType.Element m:action|m:function - The m:action or m:function element to read if it was not read by this method.
		/// </remarks>
		// Token: 0x060010D2 RID: 4306 RVA: 0x0003E7A8 File Offset: 0x0003C9A8
		private bool TryReadOperation(IODataAtomReaderEntryState entryState)
		{
			bool flag = false;
			if (base.XmlReader.LocalNameEquals(this.ODataActionElementName))
			{
				flag = true;
			}
			else if (!base.XmlReader.LocalNameEquals(this.ODataFunctionElementName))
			{
				return false;
			}
			ODataOperation odataOperation;
			if (flag)
			{
				odataOperation = new ODataAction();
				entryState.Entry.AddAction((ODataAction)odataOperation);
			}
			else
			{
				odataOperation = new ODataFunction();
				entryState.Entry.AddFunction((ODataFunction)odataOperation);
			}
			string localName = base.XmlReader.LocalName;
			while (base.XmlReader.MoveToNextAttribute())
			{
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace))
				{
					string value = base.XmlReader.Value;
					if (base.XmlReader.LocalNameEquals(this.ODataOperationMetadataAttribute))
					{
						odataOperation.Metadata = base.ProcessUriFromPayload(value, base.XmlReader.XmlBaseUri, false);
					}
					else if (base.XmlReader.LocalNameEquals(this.ODataOperationTargetAttribute))
					{
						odataOperation.Target = base.ProcessUriFromPayload(value, base.XmlReader.XmlBaseUri);
					}
					else if (base.XmlReader.LocalNameEquals(this.ODataOperationTitleAttribute))
					{
						odataOperation.Title = base.XmlReader.Value;
					}
				}
			}
			if (odataOperation.Metadata == null)
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_OperationMissingMetadataAttribute(localName));
			}
			if (odataOperation.Target == null)
			{
				throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_OperationMissingTargetAttribute(localName));
			}
			base.XmlReader.Skip();
			return true;
		}

		/// <summary>
		/// Reads an ATOM element inside the atom:feed from the input.
		/// </summary>
		/// <param name="feedState">The reader feed state for the feed being read.</param>
		/// <param name="isExpandedLinkContent">true if the feed is inside an expanded link.</param>
		/// <returns>true if the atom:entry element was found and the reader was not moved;
		/// false otherwise and the reader is positioned on the next node after the ATOM element.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element in ATOM namespace - The element in ATOM namespace to read.
		/// Post-Condition: Any                                   - The node after the ATOM element which was consumed.
		///                 XmlNodeType.Element atom:entry        - The start of the atom:entry element (the reader did not move in this case).
		/// </remarks>
		// Token: 0x060010D3 RID: 4307 RVA: 0x0003E918 File Offset: 0x0003CB18
		private bool ReadAtomElementInFeed(IODataAtomReaderFeedState feedState, bool isExpandedLinkContent)
		{
			if (base.XmlReader.LocalNameEquals(this.AtomEntryElementName))
			{
				return true;
			}
			if (base.XmlReader.LocalNameEquals(this.AtomLinkElementName))
			{
				string text;
				string text2;
				this.ReadAtomLinkRelationAndHRef(out text, out text2);
				if (text != null)
				{
					if (this.ReadAtomStandardRelationLinkInFeed(feedState, text, text2, isExpandedLinkContent))
					{
						return false;
					}
					string text3 = AtomUtils.UnescapeAtomLinkRelationAttribute(text);
					if (text3 != null)
					{
						string nameFromAtomLinkRelationAttribute = AtomUtils.GetNameFromAtomLinkRelationAttribute(text, "http://www.iana.org/assignments/relation/");
						if (nameFromAtomLinkRelationAttribute != null && this.ReadAtomStandardRelationLinkInFeed(feedState, nameFromAtomLinkRelationAttribute, text2, isExpandedLinkContent))
						{
							return false;
						}
					}
				}
				if (this.ReadAtomMetadata)
				{
					AtomLinkMetadata atomLinkMetadata = this.FeedMetadataDeserializer.ReadAtomLinkElementInFeed(text, text2);
					feedState.AtomFeedMetadata.AddLink(atomLinkMetadata);
				}
				else
				{
					base.XmlReader.Skip();
				}
			}
			else if (base.XmlReader.LocalNameEquals(this.AtomIdElementName))
			{
				string text4 = base.XmlReader.ReadElementValue();
				feedState.Feed.Id = text4;
			}
			else if (this.ReadAtomMetadata)
			{
				this.FeedMetadataDeserializer.ReadAtomElementAsFeedMetadata(feedState.AtomFeedMetadata);
			}
			else
			{
				base.XmlReader.Skip();
			}
			return false;
		}

		/// <summary>
		/// Reads the atom:link element with one of the standard relation values in the atom:feed element.
		/// </summary>
		/// <param name="feedState">The reader feed state for the feed being read.</param>
		/// <param name="linkRelation">The rel attribute value for the link.</param>
		/// <param name="linkHRef">The href attribute value for the link (or null if the href attribute was not present).</param>
		/// <param name="isExpandedLinkContent">true if the feed is inside an expanded link.</param>
		/// <returns>If the rel was one of the recognized standard relations and this method read the link
		/// the return value is true. Otherwise the method doesn't move the reader and returns false.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:link  - The atom:link element to read.
		/// Post-Condition:  Any                            - The node after the atom:link element if the link was read by this method.
		///                  XmlNodeType.Element atom:link  - The atom:link element to read if the link was not read by this method.
		/// </remarks>
		// Token: 0x060010D4 RID: 4308 RVA: 0x0003EA5C File Offset: 0x0003CC5C
		private bool ReadAtomStandardRelationLinkInFeed(IODataAtomReaderFeedState feedState, string linkRelation, string linkHRef, bool isExpandedLinkContent)
		{
			if (string.CompareOrdinal(linkRelation, "next") == 0)
			{
				if (!base.ReadingResponse || base.Version < ODataVersion.V2)
				{
					return false;
				}
				if (feedState.HasNextPageLink)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleLinksInFeed("next"));
				}
				if (linkHRef != null)
				{
					feedState.Feed.NextPageLink = base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri);
				}
				feedState.HasNextPageLink = true;
				this.ReadLinkMetadataIfRequired(linkRelation, linkHRef, delegate(AtomLinkMetadata linkMetadata)
				{
					feedState.AtomFeedMetadata.NextPageLink = linkMetadata;
				});
				return true;
			}
			else if (string.CompareOrdinal(linkRelation, "self") == 0)
			{
				if (feedState.HasReadLink && base.AtomInputContext.UseDefaultFormatBehavior)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleLinksInFeed("self"));
				}
				this.ReadLinkMetadataIfRequired(linkRelation, linkHRef, delegate(AtomLinkMetadata linkMetadata)
				{
					feedState.AtomFeedMetadata.SelfLink = linkMetadata;
				});
				feedState.HasReadLink = true;
				return true;
			}
			else
			{
				if (string.CompareOrdinal(linkRelation, "http://docs.oasis-open.org/odata/ns/delta") != 0)
				{
					return false;
				}
				if (!base.ReadingResponse || base.Version < ODataVersion.V3)
				{
					return false;
				}
				if (feedState.HasDeltaLink)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_MultipleLinksInFeed("http://docs.oasis-open.org/odata/ns/delta"));
				}
				if (isExpandedLinkContent)
				{
					throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_EncounteredDeltaLinkInNestedFeed);
				}
				if (linkHRef != null)
				{
					feedState.Feed.DeltaLink = base.ProcessUriFromPayload(linkHRef, base.XmlReader.XmlBaseUri);
				}
				this.ReadLinkMetadataIfRequired(linkRelation, linkHRef, delegate(AtomLinkMetadata linkMetadata)
				{
					feedState.AtomFeedMetadata.AddLink(linkMetadata);
				});
				feedState.HasDeltaLink = true;
				return true;
			}
		}

		/// <summary>
		///  Reads the Atom metadata for the link if metadata is required to be read, skip it otherwise.
		/// </summary>
		/// <param name="linkRelation">The rel attribute value for the link.</param>
		/// <param name="linkHRef">The href attribute value for the link (or null if the href attribute was not present).</param>
		/// <param name="setFeedLink">Action for adding AtomLinkMetadata to the AtomFeedMetadata</param>
		// Token: 0x060010D5 RID: 4309 RVA: 0x0003EC00 File Offset: 0x0003CE00
		private void ReadLinkMetadataIfRequired(string linkRelation, string linkHRef, Action<AtomLinkMetadata> setFeedLink)
		{
			if (this.ReadAtomMetadata)
			{
				AtomLinkMetadata atomLinkMetadata = this.FeedMetadataDeserializer.ReadAtomLinkElementInFeed(linkRelation, linkHRef);
				setFeedLink(atomLinkMetadata);
				return;
			}
			base.XmlReader.Skip();
		}

		/// <summary>
		/// Reads the atom:link element's rel and href attributes.
		/// </summary>
		/// <param name="linkRelation">The value of the rel attribute or null if no such attribute was found.</param>
		/// <param name="linkHRef">The value of the href attribute or null if no such attribute was found.</param>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element atom:link  - The atom:link element to read.
		/// Post-Condition:  XmlNodeType.Element atom:link  - The atom:link element to read - the reader doesn't not move.
		/// </remarks>
		// Token: 0x060010D6 RID: 4310 RVA: 0x0003EC38 File Offset: 0x0003CE38
		private void ReadAtomLinkRelationAndHRef(out string linkRelation, out string linkHRef)
		{
			linkRelation = null;
			linkHRef = null;
			while (base.XmlReader.MoveToNextAttribute())
			{
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace))
				{
					if (base.XmlReader.LocalNameEquals(this.AtomLinkRelationAttributeName))
					{
						linkRelation = base.XmlReader.Value;
						if (linkHRef != null)
						{
							break;
						}
					}
					else if (base.XmlReader.LocalNameEquals(this.AtomLinkHrefAttributeName))
					{
						linkHRef = base.XmlReader.Value;
						if (linkRelation != null)
						{
							break;
						}
					}
				}
			}
			base.XmlReader.MoveToElement();
		}

		/// <summary>
		/// Reads the content of navigation link.
		/// </summary>
		/// <returns>
		/// true if m:inline was found,
		/// false if the end of the atom:link was found.
		/// </returns>
		/// <remarks>
		/// Pre-Condition:  Any                              - a child node of the atom:link element.
		/// Post-Condition: XmlNodeType.Element m:inline     - the m:inline was found, the method returns true.
		///                 XmlNodeType.EndElement atom:link - the atom:link end element, end of the navigation link, the method returns false.
		/// </remarks>
		// Token: 0x060010D7 RID: 4311 RVA: 0x0003ECC4 File Offset: 0x0003CEC4
		private bool ReadNavigationLinkContent()
		{
			for (;;)
			{
				XmlNodeType nodeType = base.XmlReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						break;
					}
					base.XmlReader.Skip();
				}
				else
				{
					if (base.XmlReader.LocalNameEquals(this.ODataInlineElementName) && base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace))
					{
						return true;
					}
					base.XmlReader.Skip();
				}
			}
			return false;
		}

		/// <summary>
		/// Reads content of the m:inline element.
		/// </summary>
		/// <returns>
		/// Enumeration denoting what was found in the content.
		/// Empty - The end of the m:inline element was found - the reader is positioned on the m:inline end element.
		/// Entry - An expanded entry was found - the reader is positioned on atom:entry element.
		/// Feed - An expanded feed was found - the reader is positioned on atom:feed element.
		/// None - will never be returned.
		/// </returns>
		/// <remarks>
		/// Pre-Condition:  Any                                  - child node of the m:inline element.
		/// Post-Condition: XmlNodeType.Element atom:feed        - an expanded feed was found.
		///                 XmlNodeType.Element atom:entry       - an expanded entry was found.
		///                 XmlNodeType.EndElement m:inline      - empty inline was found.
		/// </remarks>
		// Token: 0x060010D8 RID: 4312 RVA: 0x0003ED30 File Offset: 0x0003CF30
		private ODataAtomDeserializerExpandedNavigationLinkContent ReadInlineElementContent()
		{
			for (;;)
			{
				XmlNodeType nodeType = base.XmlReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						break;
					}
					base.XmlReader.Skip();
				}
				else
				{
					if (base.XmlReader.NamespaceEquals(this.AtomNamespace))
					{
						goto Block_2;
					}
					base.XmlReader.Skip();
				}
			}
			return ODataAtomDeserializerExpandedNavigationLinkContent.Empty;
			Block_2:
			if (base.XmlReader.LocalNameEquals(this.AtomEntryElementName))
			{
				return ODataAtomDeserializerExpandedNavigationLinkContent.Entry;
			}
			if (base.XmlReader.LocalNameEquals(this.AtomFeedElementName))
			{
				return ODataAtomDeserializerExpandedNavigationLinkContent.Feed;
			}
			throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_UnknownElementInInline(base.XmlReader.LocalName));
		}

		/// <summary>
		/// Verifies that the specified content type of an atom:content element matches the expected value.
		/// </summary>
		/// <param name="contentType">The content type value read from the payload.</param>
		/// <returns>The verified media type name (without parameters or charset) of the content type.</returns>
		// Token: 0x060010D9 RID: 4313 RVA: 0x0003EDC4 File Offset: 0x0003CFC4
		private string VerifyAtomContentMediaType(string contentType)
		{
			if (!HttpUtils.CompareMediaTypeNames("application/xml", contentType) && !HttpUtils.CompareMediaTypeNames("application/atom+xml", contentType))
			{
				string text;
				string text2;
				HttpUtils.ReadMimeType(contentType, out text, out text2);
				if (!HttpUtils.CompareMediaTypeNames(text, "application/xml") && !HttpUtils.CompareMediaTypeNames(text, "application/atom+xml"))
				{
					if (!base.AtomInputContext.UseClientFormatBehavior)
					{
						throw new ODataException(Strings.ODataAtomEntryAndFeedDeserializer_ContentWithWrongType(text));
					}
					base.XmlReader.SkipElementContent();
				}
			}
			return contentType;
		}

		/// <summary>Schema namespace for Atom.</summary>
		// Token: 0x0400060E RID: 1550
		private readonly string AtomNamespace;

		/// <summary>XML element name to mark entry element in Atom.</summary>
		// Token: 0x0400060F RID: 1551
		private readonly string AtomEntryElementName;

		/// <summary>'category' - XML element name for ATOM 'category' element for entries.</summary>
		// Token: 0x04000610 RID: 1552
		private readonly string AtomCategoryElementName;

		/// <summary>'term' - XML attribute name for ATOM 'term' attribute for categories.</summary>
		// Token: 0x04000611 RID: 1553
		private readonly string AtomCategoryTermAttributeName;

		/// <summary>'scheme' - XML attribute name for ATOM 'scheme' attribute for categories.</summary>
		// Token: 0x04000612 RID: 1554
		private readonly string AtomCategorySchemeAttributeName;

		/// <summary>XML element name to mark content element in Atom.</summary>
		// Token: 0x04000613 RID: 1555
		private readonly string AtomContentElementName;

		/// <summary>XML element name to mark link element in Atom.</summary>
		// Token: 0x04000614 RID: 1556
		private readonly string AtomLinkElementName;

		/// <summary>Element containing property values when 'content' is used for media link entries</summary>
		// Token: 0x04000615 RID: 1557
		private readonly string AtomPropertiesElementName;

		/// <summary>XML element name to mark feed element in Atom.</summary>
		// Token: 0x04000616 RID: 1558
		private readonly string AtomFeedElementName;

		/// <summary>XML element name to mark id element in Atom.</summary>
		// Token: 0x04000617 RID: 1559
		private readonly string AtomIdElementName;

		/// <summary>XML attribute name of the link relation attribute in Atom.</summary>
		// Token: 0x04000618 RID: 1560
		private readonly string AtomLinkRelationAttributeName;

		/// <summary>XML attribute name of the href attribute of a link in Atom.</summary>
		// Token: 0x04000619 RID: 1561
		private readonly string AtomLinkHrefAttributeName;

		/// <summary>Atom source attribute name for the content of media link entries.</summary>
		// Token: 0x0400061A RID: 1562
		private readonly string MediaLinkEntryContentSourceAttributeName;

		/// <summary>OData attribute which indicates the etag value for the declaring entry element.</summary>
		// Token: 0x0400061B RID: 1563
		private readonly string ODataETagAttributeName;

		/// <summary>OData element name for the 'count' element</summary>
		// Token: 0x0400061C RID: 1564
		private readonly string ODataCountElementName;

		/// <summary>'Inline' - wrapping element for inlined entry/feed content.</summary>
		// Token: 0x0400061D RID: 1565
		private readonly string ODataInlineElementName;

		/// <summary>Element name for m:action.</summary>
		// Token: 0x0400061E RID: 1566
		private readonly string ODataActionElementName;

		/// <summary>Element name for m:function.</summary>
		// Token: 0x0400061F RID: 1567
		private readonly string ODataFunctionElementName;

		/// <summary>Attribute name for m:action|m:function/@metadata.</summary>
		// Token: 0x04000620 RID: 1568
		private readonly string ODataOperationMetadataAttribute;

		/// <summary>Attribute name for m:action|m:function/@title.</summary>
		// Token: 0x04000621 RID: 1569
		private readonly string ODataOperationTitleAttribute;

		/// <summary>Attribute name for m:action|m:function/@target.</summary>
		// Token: 0x04000622 RID: 1570
		private readonly string ODataOperationTargetAttribute;

		/// <summary>
		/// The reader used to parse annotation elements.
		/// </summary>
		// Token: 0x04000623 RID: 1571
		private readonly ODataAtomAnnotationReader atomAnnotationReader;

		/// <summary>
		/// ATOM deserializer for ATOM metadata on entries.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x04000624 RID: 1572
		private ODataAtomEntryMetadataDeserializer entryMetadataDeserializer;

		/// <summary>
		/// ATOM deserializer for ATOM metadata on feeds.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x04000625 RID: 1573
		private ODataAtomFeedMetadataDeserializer feedMetadataDeserializer;
	}
}
