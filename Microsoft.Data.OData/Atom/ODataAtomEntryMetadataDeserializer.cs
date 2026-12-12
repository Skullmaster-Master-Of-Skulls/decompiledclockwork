using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for ATOM metadata on entries.
	/// </summary>
	// Token: 0x0200021D RID: 541
	internal sealed class ODataAtomEntryMetadataDeserializer : ODataAtomEpmDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x060010DA RID: 4314 RVA: 0x0003EE38 File Offset: 0x0003D038
		internal ODataAtomEntryMetadataDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.EmptyNamespace = nameTable.Add(string.Empty);
			this.AtomNamespace = nameTable.Add("http://www.w3.org/2005/Atom");
		}

		/// <summary>
		/// Feed ATOM metadata deserializer for deserializing the atom:source element in an entry.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0003EE7C File Offset: 0x0003D07C
		private ODataAtomFeedMetadataDeserializer SourceMetadataDeserializer
		{
			get
			{
				ODataAtomFeedMetadataDeserializer odataAtomFeedMetadataDeserializer;
				if ((odataAtomFeedMetadataDeserializer = this.sourceMetadataDeserializer) == null)
				{
					odataAtomFeedMetadataDeserializer = (this.sourceMetadataDeserializer = new ODataAtomFeedMetadataDeserializer(base.AtomInputContext, true));
				}
				return odataAtomFeedMetadataDeserializer;
			}
		}

		/// <summary>
		/// Reads an element in ATOM namespace in the content of the entry element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:*) - the ATOM element to read.
		/// Post-Condition: Any                          - the node after the ATOM element which was read.
		/// </remarks>
		// Token: 0x060010DC RID: 4316 RVA: 0x0003EEA8 File Offset: 0x0003D0A8
		internal void ReadAtomElementInEntryContent(IODataAtomReaderEntryState entryState)
		{
			ODataEntityPropertyMappingCache cachedEpm = entryState.CachedEpm;
			EpmTargetPathSegment epmTargetPathSegment = null;
			if (cachedEpm != null)
			{
				epmTargetPathSegment = cachedEpm.EpmTargetTree.SyndicationRoot;
			}
			EpmTargetPathSegment epmTargetPathSegment2;
			string localName;
			if (base.ShouldReadElement(epmTargetPathSegment, base.XmlReader.LocalName, out epmTargetPathSegment2) && (localName = base.XmlReader.LocalName) != null)
			{
				if (<PrivateImplementationDetails>{7CC301FA-5567-46F5-BCB2-FD9E6592F3B5}.$$method0x6001049-1 == null)
				{
					<PrivateImplementationDetails>{7CC301FA-5567-46F5-BCB2-FD9E6592F3B5}.$$method0x6001049-1 = new Dictionary<string, int>(8)
					{
						{ "author", 0 },
						{ "contributor", 1 },
						{ "updated", 2 },
						{ "published", 3 },
						{ "rights", 4 },
						{ "source", 5 },
						{ "summary", 6 },
						{ "title", 7 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{7CC301FA-5567-46F5-BCB2-FD9E6592F3B5}.$$method0x6001049-1.TryGetValue(localName, out num))
				{
					switch (num)
					{
					case 0:
						this.ReadAuthorElement(entryState, epmTargetPathSegment2);
						return;
					case 1:
						this.ReadContributorElement(entryState, epmTargetPathSegment2);
						return;
					case 2:
					{
						AtomEntryMetadata atomEntryMetadata = entryState.AtomEntryMetadata;
						if (base.UseClientFormatBehavior)
						{
							if (this.ShouldReadSingletonElement(atomEntryMetadata.UpdatedString != null))
							{
								atomEntryMetadata.UpdatedString = base.ReadAtomDateConstructAsString();
								return;
							}
						}
						else if (this.ShouldReadSingletonElement(atomEntryMetadata.Updated != null))
						{
							atomEntryMetadata.Updated = base.ReadAtomDateConstruct();
							return;
						}
						break;
					}
					case 3:
					{
						AtomEntryMetadata atomEntryMetadata2 = entryState.AtomEntryMetadata;
						if (base.UseClientFormatBehavior)
						{
							if (this.ShouldReadSingletonElement(atomEntryMetadata2.PublishedString != null))
							{
								atomEntryMetadata2.PublishedString = base.ReadAtomDateConstructAsString();
								return;
							}
						}
						else if (this.ShouldReadSingletonElement(atomEntryMetadata2.Published != null))
						{
							atomEntryMetadata2.Published = base.ReadAtomDateConstruct();
							return;
						}
						break;
					}
					case 4:
						if (this.ShouldReadSingletonElement(entryState.AtomEntryMetadata.Rights != null))
						{
							entryState.AtomEntryMetadata.Rights = base.ReadAtomTextConstruct();
							return;
						}
						break;
					case 5:
						if (this.ShouldReadSingletonElement(entryState.AtomEntryMetadata.Source != null))
						{
							entryState.AtomEntryMetadata.Source = this.ReadAtomSourceInEntryContent();
							return;
						}
						break;
					case 6:
						if (this.ShouldReadSingletonElement(entryState.AtomEntryMetadata.Summary != null))
						{
							entryState.AtomEntryMetadata.Summary = base.ReadAtomTextConstruct();
							return;
						}
						break;
					case 7:
						if (this.ShouldReadSingletonElement(entryState.AtomEntryMetadata.Title != null))
						{
							entryState.AtomEntryMetadata.Title = base.ReadAtomTextConstruct();
							return;
						}
						break;
					}
				}
			}
			base.XmlReader.Skip();
		}

		/// <summary>
		/// Reads the atom:link element in the entry content.
		/// </summary>
		/// <param name="relation">The value of the rel attribute for the link element.</param>
		/// <param name="hrefStringValue">The value of the href attribute for the link element.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> instance storing the information about this link, or null if link info doesn't need to be stored.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:link) - the atom:link element to read.
		/// Post-Condition: XmlNodeType.Element (atom:link) - the atom:link element which was read.
		/// </remarks>
		// Token: 0x060010DD RID: 4317 RVA: 0x0003F138 File Offset: 0x0003D338
		internal AtomLinkMetadata ReadAtomLinkElementInEntryContent(string relation, string hrefStringValue)
		{
			AtomLinkMetadata atomLinkMetadata = null;
			if (base.ReadAtomMetadata)
			{
				atomLinkMetadata = new AtomLinkMetadata();
				atomLinkMetadata.Relation = relation;
				if (base.ReadAtomMetadata)
				{
					atomLinkMetadata.Href = ((hrefStringValue == null) ? null : base.ProcessUriFromPayload(hrefStringValue, base.XmlReader.XmlBaseUri));
				}
				while (base.XmlReader.MoveToNextAttribute())
				{
					string localName;
					if (base.XmlReader.NamespaceEquals(this.EmptyNamespace) && (localName = base.XmlReader.LocalName) != null)
					{
						if (!(localName == "type"))
						{
							if (!(localName == "hreflang"))
							{
								if (!(localName == "title"))
								{
									if (localName == "length")
									{
										if (base.ReadAtomMetadata)
										{
											string value = base.XmlReader.Value;
											int num;
											if (!int.TryParse(value, NumberStyles.Any, NumberFormatInfo.InvariantInfo, out num))
											{
												throw new ODataException(Strings.EpmSyndicationWriter_InvalidLinkLengthValue(value));
											}
											atomLinkMetadata.Length = new int?(num);
										}
									}
								}
								else
								{
									atomLinkMetadata.Title = base.XmlReader.Value;
								}
							}
							else
							{
								atomLinkMetadata.HrefLang = base.XmlReader.Value;
							}
						}
						else
						{
							atomLinkMetadata.MediaType = base.XmlReader.Value;
						}
					}
				}
			}
			base.XmlReader.MoveToElement();
			return atomLinkMetadata;
		}

		/// <summary>
		/// Reads the atom:category element in the entry content.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:category) - the atom:category element to read.
		/// Post-Condition: Any                                 - the node after the atom:category which was read.
		/// </remarks>
		// Token: 0x060010DE RID: 4318 RVA: 0x0003F298 File Offset: 0x0003D498
		internal void ReadAtomCategoryElementInEntryContent(IODataAtomReaderEntryState entryState)
		{
			ODataEntityPropertyMappingCache cachedEpm = entryState.CachedEpm;
			EpmTargetPathSegment epmTargetPathSegment = null;
			if (cachedEpm != null)
			{
				epmTargetPathSegment = cachedEpm.EpmTargetTree.SyndicationRoot;
			}
			bool flag;
			if (epmTargetPathSegment != null)
			{
				flag = epmTargetPathSegment.SubSegments.Any<EpmTargetPathSegment>((EpmTargetPathSegment segment) => string.CompareOrdinal(segment.SegmentName, "category") == 0);
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (base.ReadAtomMetadata || flag2)
			{
				AtomCategoryMetadata atomCategoryMetadata = this.ReadAtomCategoryElement();
				entryState.AtomEntryMetadata.AddCategory(atomCategoryMetadata);
				return;
			}
			base.XmlReader.Skip();
		}

		/// <summary>
		/// Reads the atom:category element.
		/// </summary>
		/// <returns>The ATOM category metadata read.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:category) - the atom:category element to read.
		/// Post-Condition: Any                                 - the node after the atom:category which was read.
		/// </remarks>
		// Token: 0x060010DF RID: 4319 RVA: 0x0003F318 File Offset: 0x0003D518
		internal AtomCategoryMetadata ReadAtomCategoryElement()
		{
			AtomCategoryMetadata atomCategoryMetadata = new AtomCategoryMetadata();
			while (base.XmlReader.MoveToNextAttribute())
			{
				string localName2;
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace))
				{
					string localName;
					if ((localName = base.XmlReader.LocalName) != null)
					{
						if (!(localName == "scheme"))
						{
							if (!(localName == "term"))
							{
								if (localName == "label")
								{
									atomCategoryMetadata.Label = base.XmlReader.Value;
								}
							}
							else
							{
								atomCategoryMetadata.Term = atomCategoryMetadata.Term ?? base.XmlReader.Value;
							}
						}
						else
						{
							atomCategoryMetadata.Scheme = atomCategoryMetadata.Scheme ?? base.XmlReader.Value;
						}
					}
				}
				else if (base.UseClientFormatBehavior && base.XmlReader.NamespaceEquals(this.AtomNamespace) && (localName2 = base.XmlReader.LocalName) != null)
				{
					if (!(localName2 == "scheme"))
					{
						if (localName2 == "term")
						{
							atomCategoryMetadata.Term = base.XmlReader.Value;
						}
					}
					else
					{
						atomCategoryMetadata.Scheme = base.XmlReader.Value;
					}
				}
			}
			base.XmlReader.Skip();
			return atomCategoryMetadata;
		}

		/// <summary>
		/// Reads the atom:source element in the entry content.
		/// </summary>
		/// <returns>The information in the source element as <see cref="T:Microsoft.Data.OData.Atom.AtomFeedMetadata" />.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:source) - the atom:source element to read.
		/// Post-Condition: Any                               - the node after the atom:source which was read.
		/// </remarks>
		// Token: 0x060010E0 RID: 4320 RVA: 0x0003F45C File Offset: 0x0003D65C
		internal AtomFeedMetadata ReadAtomSourceInEntryContent()
		{
			AtomFeedMetadata atomFeedMetadata = AtomMetadataReaderUtils.CreateNewAtomFeedMetadata();
			if (base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.Read();
				return atomFeedMetadata;
			}
			base.XmlReader.Read();
			while (base.XmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (base.XmlReader.NodeType != XmlNodeType.Element)
				{
					base.XmlReader.Skip();
				}
				else if (base.XmlReader.NamespaceEquals(this.AtomNamespace))
				{
					this.SourceMetadataDeserializer.ReadAtomElementAsFeedMetadata(atomFeedMetadata);
				}
				else
				{
					base.XmlReader.Skip();
				}
			}
			base.XmlReader.Read();
			return atomFeedMetadata;
		}

		/// <summary>
		/// Reads an author element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="epmTargetPathSegment">The EPM target path segment for the element to read, or null if no EPM for that element is defined.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:author) - the atom:author element to read.
		/// Post-Condition: Any                               - the node after the atom:author element which was read.
		/// </remarks>
		// Token: 0x060010E1 RID: 4321 RVA: 0x0003F4FB File Offset: 0x0003D6FB
		private void ReadAuthorElement(IODataAtomReaderEntryState entryState, EpmTargetPathSegment epmTargetPathSegment)
		{
			if (this.ShouldReadCollectionElement(entryState.AtomEntryMetadata.Authors.Any<AtomPersonMetadata>()))
			{
				entryState.AtomEntryMetadata.AddAuthor(base.ReadAtomPersonConstruct(epmTargetPathSegment));
				return;
			}
			base.XmlReader.Skip();
		}

		/// <summary>
		/// Reads a contributor element.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry being read.</param>
		/// <param name="epmTargetPathSegment">The EPM target path segment for the element to read, or null if no EPM for that element is defined.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:contributor) - the atom:contributor element to read.
		/// Post-Condition: Any                                    - the node after the atom:contributor element which was read.
		/// </remarks>
		// Token: 0x060010E2 RID: 4322 RVA: 0x0003F533 File Offset: 0x0003D733
		private void ReadContributorElement(IODataAtomReaderEntryState entryState, EpmTargetPathSegment epmTargetPathSegment)
		{
			if (this.ShouldReadCollectionElement(entryState.AtomEntryMetadata.Contributors.Any<AtomPersonMetadata>()))
			{
				entryState.AtomEntryMetadata.AddContributor(base.ReadAtomPersonConstruct(epmTargetPathSegment));
				return;
			}
			base.XmlReader.Skip();
		}

		/// <summary>
		/// Determines if a person element should be read or skipped.
		/// </summary>
		/// <param name="someAlreadyExist">true if some elements from the collection in question already exist; false if this is the first one.</param>
		/// <returns>true if the collection element should be read; false if it should be skipped.</returns>
		// Token: 0x060010E3 RID: 4323 RVA: 0x0003F56B File Offset: 0x0003D76B
		private bool ShouldReadCollectionElement(bool someAlreadyExist)
		{
			return base.ReadAtomMetadata || !someAlreadyExist;
		}

		/// <summary>
		/// Determines if we should read an element which is allowed to appear only once in ATOM.
		/// </summary>
		/// <param name="alreadyExists">true if we already found such element before; false if this is the first occurence.</param>
		/// <returns>true if the element should be processed; false if the element should be skipped.</returns>
		/// <remarks>The method may throw if multiple occurences of such element occure and they should be treated as an error.</remarks>
		// Token: 0x060010E4 RID: 4324 RVA: 0x0003F57B File Offset: 0x0003D77B
		private bool ShouldReadSingletonElement(bool alreadyExists)
		{
			if (!alreadyExists)
			{
				return true;
			}
			if (base.ReadAtomMetadata || base.AtomInputContext.UseDefaultFormatBehavior)
			{
				throw new ODataException(Strings.ODataAtomMetadataDeserializer_MultipleSingletonMetadataElements(base.XmlReader.LocalName, "entry"));
			}
			return false;
		}

		/// <summary>The empty namespace used for attributes in no namespace.</summary>
		// Token: 0x04000626 RID: 1574
		private readonly string EmptyNamespace;

		/// <summary>Schema namespace for Atom.</summary>
		// Token: 0x04000627 RID: 1575
		private readonly string AtomNamespace;

		/// <summary>
		/// Feed ATOM metadata deserializer for deserializing the atom:source element in an entry.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x04000628 RID: 1576
		private ODataAtomFeedMetadataDeserializer sourceMetadataDeserializer;
	}
}
