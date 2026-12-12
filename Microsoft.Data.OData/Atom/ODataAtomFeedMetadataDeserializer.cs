using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for ATOM metadata on feeds.
	/// </summary>
	// Token: 0x020001E2 RID: 482
	internal sealed class ODataAtomFeedMetadataDeserializer : ODataAtomMetadataDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		/// <param name="inSourceElement">Whether this deserializer is reading feed metadata for a source element (true) or a feed element (false).</param>
		// Token: 0x06000EE7 RID: 3815 RVA: 0x00034F54 File Offset: 0x00033154
		internal ODataAtomFeedMetadataDeserializer(ODataAtomInputContext atomInputContext, bool inSourceElement)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.EmptyNamespace = nameTable.Add(string.Empty);
			this.InSourceElement = inSourceElement;
		}

		/// <summary>
		/// Whether this deserializer is reading feed metadata for a source element (true) or a feed element (false).
		/// </summary>
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00034F8C File Offset: 0x0003318C
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x00034F94 File Offset: 0x00033194
		private bool InSourceElement { get; set; }

		/// <summary>
		/// Reads an element in the ATOM namespace in feed or source content.
		/// </summary>
		/// <param name="atomFeedMetadata">The atom feed metadata object to store metadata details in.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:*) - the ATOM element to read.
		/// Post-Condition: Any                          - the node after the ATOM element which was read.
		///
		/// If the the property InSourceElement is true (i.e., we're reading within source content), then the value 
		/// of the atom:id element will be stored in the feed metadata as SourceId, otherwise it will be ignored.
		/// </remarks>
		// Token: 0x06000EEA RID: 3818 RVA: 0x00034FA0 File Offset: 0x000331A0
		internal void ReadAtomElementAsFeedMetadata(AtomFeedMetadata atomFeedMetadata)
		{
			string localName;
			switch (localName = base.XmlReader.LocalName)
			{
			case "author":
				this.ReadAuthorElement(atomFeedMetadata);
				return;
			case "category":
				this.ReadCategoryElement(atomFeedMetadata);
				return;
			case "contributor":
				this.ReadContributorElement(atomFeedMetadata);
				return;
			case "generator":
				this.ReadGeneratorElement(atomFeedMetadata);
				return;
			case "icon":
				this.ReadIconElement(atomFeedMetadata);
				return;
			case "id":
				if (this.InSourceElement)
				{
					this.ReadIdElementAsSourceId(atomFeedMetadata);
					return;
				}
				base.XmlReader.Skip();
				return;
			case "link":
				this.ReadLinkElementIntoLinksCollection(atomFeedMetadata);
				return;
			case "logo":
				this.ReadLogoElement(atomFeedMetadata);
				return;
			case "rights":
				this.ReadRightsElement(atomFeedMetadata);
				return;
			case "subtitle":
				this.ReadSubtitleElement(atomFeedMetadata);
				return;
			case "title":
				this.ReadTitleElement(atomFeedMetadata);
				return;
			case "updated":
				this.ReadUpdatedElement(atomFeedMetadata);
				return;
			}
			base.XmlReader.Skip();
		}

		/// <summary>
		/// Reads the atom:link element and returns a new ATOM link metadata object.
		/// </summary>
		/// <param name="relation">The value of the rel attribute for the link element.</param>
		/// <param name="hrefStringValue">The value of the href attribute for the link element.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> instance storing the information about this link.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:link) - the atom:link element to read.
		/// Post-Condition: Any                             - the node after the ATOM element which was read.
		/// </remarks>
		// Token: 0x06000EEB RID: 3819 RVA: 0x00035138 File Offset: 0x00033338
		internal AtomLinkMetadata ReadAtomLinkElementInFeed(string relation, string hrefStringValue)
		{
			AtomLinkMetadata atomLinkMetadata = new AtomLinkMetadata
			{
				Relation = relation,
				Href = ((hrefStringValue == null) ? null : base.ProcessUriFromPayload(hrefStringValue, base.XmlReader.XmlBaseUri))
			};
			while (base.XmlReader.MoveToNextAttribute())
			{
				string localName;
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace) && (localName = base.XmlReader.LocalName) != null)
				{
					if (<PrivateImplementationDetails>{7CC301FA-5567-46F5-BCB2-FD9E6592F3B5}.$$method0x6000e5f-1 == null)
					{
						<PrivateImplementationDetails>{7CC301FA-5567-46F5-BCB2-FD9E6592F3B5}.$$method0x6000e5f-1 = new Dictionary<string, int>(6)
						{
							{ "type", 0 },
							{ "hreflang", 1 },
							{ "title", 2 },
							{ "length", 3 },
							{ "rel", 4 },
							{ "href", 5 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{7CC301FA-5567-46F5-BCB2-FD9E6592F3B5}.$$method0x6000e5f-1.TryGetValue(localName, out num))
					{
						switch (num)
						{
						case 0:
							atomLinkMetadata.MediaType = base.XmlReader.Value;
							break;
						case 1:
							atomLinkMetadata.HrefLang = base.XmlReader.Value;
							break;
						case 2:
							atomLinkMetadata.Title = base.XmlReader.Value;
							break;
						case 3:
						{
							string value = base.XmlReader.Value;
							int num2;
							if (!int.TryParse(value, NumberStyles.Any, NumberFormatInfo.InvariantInfo, out num2))
							{
								throw new ODataException(Strings.EpmSyndicationWriter_InvalidLinkLengthValue(value));
							}
							atomLinkMetadata.Length = new int?(num2);
							break;
						}
						case 4:
							if (atomLinkMetadata.Relation == null)
							{
								atomLinkMetadata.Relation = base.XmlReader.Value;
							}
							break;
						case 5:
							if (atomLinkMetadata.Href == null)
							{
								atomLinkMetadata.Href = base.ProcessUriFromPayload(base.XmlReader.Value, base.XmlReader.XmlBaseUri);
							}
							break;
						}
					}
				}
			}
			base.XmlReader.Skip();
			return atomLinkMetadata;
		}

		/// <summary>
		/// Reads an atom:author element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:author) - the atom:author element to read.
		/// Post-Condition: Any                               - the node after the atom:author element which was read.
		/// </remarks>
		// Token: 0x06000EEC RID: 3820 RVA: 0x0003531A File Offset: 0x0003351A
		private void ReadAuthorElement(AtomFeedMetadata atomFeedMetadata)
		{
			atomFeedMetadata.AddAuthor(base.ReadAtomPersonConstruct(null));
		}

		/// <summary>
		/// Reads an atom:category element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:category) - the atom:category element to read.
		/// Post-Condition: Any                                 - the node after the atom:category which was read.
		/// </remarks>
		// Token: 0x06000EED RID: 3821 RVA: 0x0003532C File Offset: 0x0003352C
		private void ReadCategoryElement(AtomFeedMetadata atomFeedMetadata)
		{
			AtomCategoryMetadata atomCategoryMetadata = new AtomCategoryMetadata();
			while (base.XmlReader.MoveToNextAttribute())
			{
				string localName;
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace) && (localName = base.XmlReader.LocalName) != null)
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
							atomCategoryMetadata.Term = base.XmlReader.Value;
						}
					}
					else
					{
						atomCategoryMetadata.Scheme = base.XmlReader.Value;
					}
				}
			}
			atomFeedMetadata.AddCategory(atomCategoryMetadata);
			base.XmlReader.Skip();
		}

		/// <summary>
		/// Reads an atom:contributor element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:contributor) - the atom:contributor element to read.
		/// Post-Condition: Any                                    - the node after the atom:contributor element which was read.
		/// </remarks>
		// Token: 0x06000EEE RID: 3822 RVA: 0x000353E8 File Offset: 0x000335E8
		private void ReadContributorElement(AtomFeedMetadata atomFeedMetadata)
		{
			atomFeedMetadata.AddContributor(base.ReadAtomPersonConstruct(null));
		}

		/// <summary>
		/// Reads an atom:generator element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:generator) - the atom:generator element to read.
		/// Post-Condition: Any                                  - the node after the atom:generator element which was read.
		/// </remarks>
		// Token: 0x06000EEF RID: 3823 RVA: 0x000353F8 File Offset: 0x000335F8
		private void ReadGeneratorElement(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.Generator);
			AtomGeneratorMetadata atomGeneratorMetadata = new AtomGeneratorMetadata();
			while (base.XmlReader.MoveToNextAttribute())
			{
				string localName;
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace) && (localName = base.XmlReader.LocalName) != null)
				{
					if (!(localName == "uri"))
					{
						if (localName == "version")
						{
							atomGeneratorMetadata.Version = base.XmlReader.Value;
						}
					}
					else
					{
						atomGeneratorMetadata.Uri = base.ProcessUriFromPayload(base.XmlReader.Value, base.XmlReader.XmlBaseUri);
					}
				}
			}
			base.XmlReader.MoveToElement();
			if (base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.Skip();
			}
			else
			{
				atomGeneratorMetadata.Name = base.XmlReader.ReadElementValue();
			}
			atomFeedMetadata.Generator = atomGeneratorMetadata;
		}

		/// <summary>
		/// Reads an atom:icon element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:icon) - the atom:icon element to read.
		/// Post-Condition: Any                             - the node after the atom:icon element which was read.
		/// </remarks>
		// Token: 0x06000EF0 RID: 3824 RVA: 0x000354D7 File Offset: 0x000336D7
		private void ReadIconElement(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.Icon);
			atomFeedMetadata.Icon = this.ReadUriValuedElement();
		}

		/// <summary>
		/// Reads an atom:id element in a source element.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:icon) - the atom:icon element to read.
		/// Post-Condition: Any                             - the node after the atom:icon element which was read.
		/// </remarks>
		// Token: 0x06000EF1 RID: 3825 RVA: 0x000354F1 File Offset: 0x000336F1
		private void ReadIdElementAsSourceId(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.SourceId);
			atomFeedMetadata.SourceId = base.XmlReader.ReadElementValue();
		}

		/// <summary>
		/// Reads an atom:link element into the Links collection of feed metadata (i.e., links that are not special to the OData protocol).
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:link) - the atom:link element to read.
		/// Post-Condition: Any                             - the node after the atom:link element which was read.
		/// </remarks>
		// Token: 0x06000EF2 RID: 3826 RVA: 0x00035510 File Offset: 0x00033710
		private void ReadLinkElementIntoLinksCollection(AtomFeedMetadata atomFeedMetadata)
		{
			AtomLinkMetadata atomLinkMetadata = this.ReadAtomLinkElementInFeed(null, null);
			atomFeedMetadata.AddLink(atomLinkMetadata);
		}

		/// <summary>
		/// Reads an atom:logo element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:logo) - the atom:logo element to read.
		/// Post-Condition: Any                             - the node after the atom:logo element which was read.
		/// </remarks>
		// Token: 0x06000EF3 RID: 3827 RVA: 0x0003552D File Offset: 0x0003372D
		private void ReadLogoElement(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.Logo);
			atomFeedMetadata.Logo = this.ReadUriValuedElement();
		}

		/// <summary>
		/// Reads an atom:rights element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:rights) - the atom:rights element to read.
		/// Post-Condition: Any                               - the node after the atom:rights element which was read.
		/// </remarks>
		// Token: 0x06000EF4 RID: 3828 RVA: 0x00035547 File Offset: 0x00033747
		private void ReadRightsElement(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.Rights);
			atomFeedMetadata.Rights = base.ReadAtomTextConstruct();
		}

		/// <summary>
		/// Reads an atom:subtitle element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:subtitle) - the atom:subtitle element to read.
		/// Post-Condition: Any                                 - the node after the atom:subtitle element which was read.
		/// </remarks>
		// Token: 0x06000EF5 RID: 3829 RVA: 0x00035561 File Offset: 0x00033761
		private void ReadSubtitleElement(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.Subtitle);
			atomFeedMetadata.Subtitle = base.ReadAtomTextConstruct();
		}

		/// <summary>
		/// Reads an atom:title element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:title) - the atom:title element to read.
		/// Post-Condition: Any                              - the node after the atom:title element which was read.
		/// </remarks>
		// Token: 0x06000EF6 RID: 3830 RVA: 0x0003557B File Offset: 0x0003377B
		private void ReadTitleElement(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.Title);
			atomFeedMetadata.Title = base.ReadAtomTextConstruct();
		}

		/// <summary>
		/// Reads an atom:updated element in a feed.
		/// </summary>
		/// <param name="atomFeedMetadata">The feed metadata to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:updated) - the atom:updated element to read.
		/// Post-Condition: Any                                - the node after the atom:updated element which was read.
		/// </remarks>
		// Token: 0x06000EF7 RID: 3831 RVA: 0x00035595 File Offset: 0x00033795
		private void ReadUpdatedElement(AtomFeedMetadata atomFeedMetadata)
		{
			this.VerifyNotPreviouslyDefined(atomFeedMetadata.Updated);
			atomFeedMetadata.Updated = base.ReadAtomDateConstruct();
		}

		/// <summary>
		/// Reads an atom:* element whose value is a URI.
		/// </summary>
		/// <returns>The <see cref="T:System.Uri" /> which was read.</returns>
		// Token: 0x06000EF8 RID: 3832 RVA: 0x000355B4 File Offset: 0x000337B4
		private Uri ReadUriValuedElement()
		{
			string text = base.XmlReader.ReadElementValue();
			return base.ProcessUriFromPayload(text, base.XmlReader.XmlBaseUri);
		}

		/// <summary>
		/// Fails with the appropriate exception message if the given value is not null.
		/// </summary>
		/// <param name="metadataValue">The metadata value to ensure is null.</param>
		// Token: 0x06000EF9 RID: 3833 RVA: 0x000355E0 File Offset: 0x000337E0
		private void VerifyNotPreviouslyDefined(object metadataValue)
		{
			if (metadataValue != null)
			{
				string text = (this.InSourceElement ? "source" : "feed");
				throw new ODataException(Strings.ODataAtomMetadataDeserializer_MultipleSingletonMetadataElements(base.XmlReader.LocalName, text));
			}
		}

		/// <summary>The empty namespace used for attributes in no namespace.</summary>
		// Token: 0x04000523 RID: 1315
		private readonly string EmptyNamespace;
	}
}
