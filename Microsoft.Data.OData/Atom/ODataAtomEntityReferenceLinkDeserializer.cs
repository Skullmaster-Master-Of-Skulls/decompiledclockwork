using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for entity reference links.
	/// </summary>
	// Token: 0x020001FA RID: 506
	internal sealed class ODataAtomEntityReferenceLinkDeserializer : ODataAtomDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x06000F6F RID: 3951 RVA: 0x00037788 File Offset: 0x00035988
		internal ODataAtomEntityReferenceLinkDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.ODataLinksElementName = nameTable.Add("links");
			this.ODataCountElementName = nameTable.Add("count");
			this.ODataNextElementName = nameTable.Add("next");
			this.ODataUriElementName = nameTable.Add("uri");
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		/// <remarks>
		/// Pre-Condition:  PayloadStart        - assumes that the XML reader has not been used yet.
		/// Post-Condtion:  XmlNodeType.None    - The reader must be at the end of the input.
		/// </remarks>
		// Token: 0x06000F70 RID: 3952 RVA: 0x000377EC File Offset: 0x000359EC
		internal ODataEntityReferenceLinks ReadEntityReferenceLinks()
		{
			base.ReadPayloadStart();
			if (!base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace) || !base.XmlReader.LocalNameEquals(this.ODataLinksElementName))
			{
				throw new ODataException(Strings.ODataAtomEntityReferenceLinkDeserializer_InvalidEntityReferenceLinksStartElement(base.XmlReader.LocalName, base.XmlReader.NamespaceURI));
			}
			ODataEntityReferenceLinks odataEntityReferenceLinks = this.ReadLinksElement();
			base.ReadPayloadEnd();
			return odataEntityReferenceLinks;
		}

		/// <summary>
		/// Reads a top-level entity reference link.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> instance representing the read entity reference link.</returns>
		/// <remarks>
		/// Pre-Condition:  PayloadStart        - assumes that the XML reader has not been used yet.
		/// Post-Condtion:  XmlNodeType.None    - The reader must be at the end of the input.
		/// </remarks>
		// Token: 0x06000F71 RID: 3953 RVA: 0x0003785C File Offset: 0x00035A5C
		internal ODataEntityReferenceLink ReadEntityReferenceLink()
		{
			base.ReadPayloadStart();
			if ((!base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace) && !base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace)) || !base.XmlReader.LocalNameEquals(this.ODataUriElementName))
			{
				throw new ODataException(Strings.ODataAtomEntityReferenceLinkDeserializer_InvalidEntityReferenceLinkStartElement(base.XmlReader.LocalName, base.XmlReader.NamespaceURI));
			}
			ODataEntityReferenceLink odataEntityReferenceLink = this.ReadUriElement();
			base.ReadPayloadEnd();
			return odataEntityReferenceLink;
		}

		/// <summary>
		/// Verifies that the specified element was not yet found in the entity reference links element.
		/// </summary>
		/// <param name="elementsFoundBitField">The bit field which stores which elements of an inner error were found so far.</param>
		/// <param name="elementFoundBitMask">The bit mask for the element to check.</param>
		/// <param name="elementNamespace">The namespace name of the element ot check (used for error reporting).</param>
		/// <param name="elementName">The name of the element to check (used for error reporting).</param>
		// Token: 0x06000F72 RID: 3954 RVA: 0x000378E1 File Offset: 0x00035AE1
		private static void VerifyEntityReferenceLinksElementNotFound(ref ODataAtomEntityReferenceLinkDeserializer.DuplicateEntityReferenceLinksElementBitMask elementsFoundBitField, ODataAtomEntityReferenceLinkDeserializer.DuplicateEntityReferenceLinksElementBitMask elementFoundBitMask, string elementNamespace, string elementName)
		{
			if ((elementsFoundBitField & elementFoundBitMask) == elementFoundBitMask)
			{
				throw new ODataException(Strings.ODataAtomEntityReferenceLinkDeserializer_MultipleEntityReferenceLinksElementsWithSameName(elementNamespace, elementName));
			}
			elementsFoundBitField |= elementFoundBitMask;
		}

		/// <summary>
		/// Reads all top-level entity reference links and the (optional) inline count and next link elements.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> instance representing the read entity reference links.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - The 'd:links' element.
		/// Post-Condtion:  any                 - The node after the 'd:links' end element (or empty 'd:links' element).
		/// </remarks>
		// Token: 0x06000F73 RID: 3955 RVA: 0x00037900 File Offset: 0x00035B00
		private ODataEntityReferenceLinks ReadLinksElement()
		{
			ODataEntityReferenceLinks odataEntityReferenceLinks = new ODataEntityReferenceLinks();
			List<ODataEntityReferenceLink> list = new List<ODataEntityReferenceLink>();
			ODataAtomEntityReferenceLinkDeserializer.DuplicateEntityReferenceLinksElementBitMask duplicateEntityReferenceLinksElementBitMask = ODataAtomEntityReferenceLinkDeserializer.DuplicateEntityReferenceLinksElementBitMask.None;
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.Read();
				for (;;)
				{
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							goto IL_016F;
						}
					}
					else if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace) && base.XmlReader.LocalNameEquals(this.ODataCountElementName) && base.Version >= ODataVersion.V2)
					{
						ODataAtomEntityReferenceLinkDeserializer.VerifyEntityReferenceLinksElementNotFound(ref duplicateEntityReferenceLinksElementBitMask, ODataAtomEntityReferenceLinkDeserializer.DuplicateEntityReferenceLinksElementBitMask.Count, base.XmlReader.ODataMetadataNamespace, "count");
						long num = (long)AtomValueUtils.ReadPrimitiveValue(base.XmlReader, EdmCoreModel.Instance.GetInt64(false));
						odataEntityReferenceLinks.Count = new long?(num);
						base.XmlReader.Read();
					}
					else
					{
						if (!base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace))
						{
							goto IL_016F;
						}
						if (base.XmlReader.LocalNameEquals(this.ODataUriElementName))
						{
							ODataEntityReferenceLink odataEntityReferenceLink = this.ReadUriElement();
							list.Add(odataEntityReferenceLink);
						}
						else
						{
							if (!base.XmlReader.LocalNameEquals(this.ODataNextElementName) || base.Version < ODataVersion.V2)
							{
								goto IL_016F;
							}
							ODataAtomEntityReferenceLinkDeserializer.VerifyEntityReferenceLinksElementNotFound(ref duplicateEntityReferenceLinksElementBitMask, ODataAtomEntityReferenceLinkDeserializer.DuplicateEntityReferenceLinksElementBitMask.NextLink, base.XmlReader.ODataNamespace, "next");
							Uri xmlBaseUri = base.XmlReader.XmlBaseUri;
							string text = base.XmlReader.ReadElementValue();
							odataEntityReferenceLinks.NextPageLink = base.ProcessUriFromPayload(text, xmlBaseUri);
						}
					}
					IL_017A:
					if (base.XmlReader.NodeType == XmlNodeType.EndElement)
					{
						break;
					}
					continue;
					IL_016F:
					base.XmlReader.Skip();
					goto IL_017A;
				}
			}
			base.XmlReader.Read();
			odataEntityReferenceLinks.Links = new ReadOnlyEnumerable<ODataEntityReferenceLink>(list);
			return odataEntityReferenceLinks;
		}

		/// <summary>
		/// Read an entity reference link.
		/// </summary>
		/// <returns>An instance of <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> which was read.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the 'd:uri' element to read.
		/// Post-Condition: Any                 - the node after the 'd:uri' element which was read.
		/// </remarks>
		// Token: 0x06000F74 RID: 3956 RVA: 0x00037AB4 File Offset: 0x00035CB4
		private ODataEntityReferenceLink ReadUriElement()
		{
			ODataEntityReferenceLink odataEntityReferenceLink = new ODataEntityReferenceLink();
			Uri xmlBaseUri = base.XmlReader.XmlBaseUri;
			string text = base.XmlReader.ReadElementValue();
			Uri uri = base.ProcessUriFromPayload(text, xmlBaseUri);
			odataEntityReferenceLink.Url = uri;
			ReaderValidationUtils.ValidateEntityReferenceLink(odataEntityReferenceLink);
			return odataEntityReferenceLink;
		}

		/// <summary>OData element name for the 'links' element</summary>
		// Token: 0x04000574 RID: 1396
		private readonly string ODataLinksElementName;

		/// <summary>OData element name for the 'count' element</summary>
		// Token: 0x04000575 RID: 1397
		private readonly string ODataCountElementName;

		/// <summary>OData element name for the 'next' element</summary>
		// Token: 0x04000576 RID: 1398
		private readonly string ODataNextElementName;

		/// <summary>OData element name for the 'uri' element</summary>
		// Token: 0x04000577 RID: 1399
		private readonly string ODataUriElementName;

		/// <summary>
		/// An enumeration of the various kinds of properties on an entity reference link collection.
		/// </summary>
		// Token: 0x020001FB RID: 507
		[Flags]
		private enum DuplicateEntityReferenceLinksElementBitMask
		{
			/// <summary>No duplicates.</summary>
			// Token: 0x04000579 RID: 1401
			None = 0,
			/// <summary>The 'm:count' element of the 'links' element.</summary>
			// Token: 0x0400057A RID: 1402
			Count = 1,
			/// <summary>The 'd:next' element of the 'links' element.</summary>
			// Token: 0x0400057B RID: 1403
			NextLink = 2
		}
	}
}
