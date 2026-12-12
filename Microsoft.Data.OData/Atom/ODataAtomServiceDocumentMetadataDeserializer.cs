using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for ATOM metadata in a service document
	/// </summary>
	// Token: 0x020001E4 RID: 484
	internal sealed class ODataAtomServiceDocumentMetadataDeserializer : ODataAtomMetadataDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x06000F01 RID: 3841 RVA: 0x00035850 File Offset: 0x00033A50
		internal ODataAtomServiceDocumentMetadataDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.AtomNamespace = nameTable.Add("http://www.w3.org/2005/Atom");
			this.AtomCategoryElementName = nameTable.Add("category");
			this.AtomHRefAttributeName = nameTable.Add("href");
			this.AtomPublishingFixedAttributeName = nameTable.Add("fixed");
			this.AtomCategorySchemeAttributeName = nameTable.Add("scheme");
			this.AtomCategoryTermAttributeName = nameTable.Add("term");
			this.AtomCategoryLabelAttributeName = nameTable.Add("label");
			this.EmptyNamespace = nameTable.Add(string.Empty);
		}

		/// <summary>
		/// Reads an atom:title element and adds the new information to <paramref name="workspaceMetadata" />.
		/// </summary>
		/// <param name="workspaceMetadata">The non-null workspace metadata object to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - The start of the atom:title element.
		/// Post-Condition: Any                 - The next node after the atom:title element. 
		/// </remarks>
		// Token: 0x06000F02 RID: 3842 RVA: 0x000358F8 File Offset: 0x00033AF8
		internal void ReadTitleElementInWorkspace(AtomWorkspaceMetadata workspaceMetadata)
		{
			if (workspaceMetadata.Title != null)
			{
				throw new ODataException(Strings.ODataAtomServiceDocumentMetadataDeserializer_MultipleTitleElementsFound("workspace"));
			}
			workspaceMetadata.Title = base.ReadTitleElement();
		}

		/// <summary>
		/// Reads an atom:title element and adds the new information to <paramref name="collectionInfo" /> and (if ATOM metadata reading is on) <paramref name="collectionMetadata" />.
		/// </summary>
		/// <param name="collectionMetadata">The collection metadata object to augment, or null if metadata reading is not on.</param>
		/// <param name="collectionInfo">The non-null collection info object being populated.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - The start of the title element.
		/// Post-Condition: Any                 - The next node after the title element. 
		/// </remarks>
		// Token: 0x06000F03 RID: 3843 RVA: 0x00035920 File Offset: 0x00033B20
		internal void ReadTitleElementInCollection(AtomResourceCollectionMetadata collectionMetadata, ODataResourceCollectionInfo collectionInfo)
		{
			if (collectionInfo.Name != null)
			{
				throw new ODataException(Strings.ODataAtomServiceDocumentMetadataDeserializer_MultipleTitleElementsFound("collection"));
			}
			AtomTextConstruct atomTextConstruct = base.ReadTitleElement();
			collectionInfo.Name = atomTextConstruct.Text;
			if (base.ReadAtomMetadata)
			{
				collectionMetadata.Title = atomTextConstruct;
			}
		}

		/// <summary>
		/// Reads an app:categories element as well as each atom:category element contained within it, and adds the new information to <paramref name="collectionMetadata" />.
		/// </summary>
		/// <param name="collectionMetadata">The non-null collection metadata object to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - The start of the app:categories element.
		/// Post-Condition: Any                 - The next node after the app:categories element. 
		/// </remarks>
		// Token: 0x06000F04 RID: 3844 RVA: 0x00035968 File Offset: 0x00033B68
		internal void ReadCategoriesElementInCollection(AtomResourceCollectionMetadata collectionMetadata)
		{
			AtomCategoriesMetadata atomCategoriesMetadata = new AtomCategoriesMetadata();
			List<AtomCategoryMetadata> list = new List<AtomCategoryMetadata>();
			while (base.XmlReader.MoveToNextAttribute())
			{
				string value = base.XmlReader.Value;
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace))
				{
					if (base.XmlReader.LocalNameEquals(this.AtomHRefAttributeName))
					{
						atomCategoriesMetadata.Href = base.ProcessUriFromPayload(value, base.XmlReader.XmlBaseUri);
					}
					else if (base.XmlReader.LocalNameEquals(this.AtomPublishingFixedAttributeName))
					{
						if (string.CompareOrdinal(value, "yes") == 0)
						{
							atomCategoriesMetadata.Fixed = new bool?(true);
						}
						else
						{
							if (string.CompareOrdinal(value, "no") != 0)
							{
								throw new ODataException(Strings.ODataAtomServiceDocumentMetadataDeserializer_InvalidFixedAttributeValue(value));
							}
							atomCategoriesMetadata.Fixed = new bool?(false);
						}
					}
					else if (base.XmlReader.LocalNameEquals(this.AtomCategorySchemeAttributeName))
					{
						atomCategoriesMetadata.Scheme = value;
					}
				}
			}
			base.XmlReader.MoveToElement();
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.ReadStartElement();
				do
				{
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							base.XmlReader.Skip();
						}
					}
					else if (base.XmlReader.NamespaceEquals(this.AtomNamespace) && base.XmlReader.LocalNameEquals(this.AtomCategoryElementName))
					{
						list.Add(this.ReadCategoryElementInCollection());
					}
				}
				while (base.XmlReader.NodeType != XmlNodeType.EndElement);
			}
			base.XmlReader.Read();
			atomCategoriesMetadata.Categories = new ReadOnlyEnumerable<AtomCategoryMetadata>(list);
			collectionMetadata.Categories = atomCategoriesMetadata;
		}

		/// <summary>
		/// Reads an "app:accept" element and adds the new information to <paramref name="collectionMetadata" />.
		/// </summary>
		/// <param name="collectionMetadata">The non-null collection metadata object to augment.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - The start of the app:accept element.
		/// Post-Condition: Any                 - The next node after the app:accept element. 
		/// </remarks>
		// Token: 0x06000F05 RID: 3845 RVA: 0x00035AFC File Offset: 0x00033CFC
		internal void ReadAcceptElementInCollection(AtomResourceCollectionMetadata collectionMetadata)
		{
			if (collectionMetadata.Accept != null)
			{
				throw new ODataException(Strings.ODataAtomServiceDocumentMetadataDeserializer_MultipleAcceptElementsFoundInCollection);
			}
			collectionMetadata.Accept = base.XmlReader.ReadElementValue();
		}

		/// <summary>
		/// Reads an "atom:category" element and returns the data as an <seealso cref="T:Microsoft.Data.OData.Atom.AtomCategoryMetadata" /> object.
		/// </summary>
		/// <returns>An <seealso cref="T:Microsoft.Data.OData.Atom.AtomCategoryMetadata" /> object with its properties filled in according to what was found in the XML.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - The start of the atom:category element.
		/// Post-Condition: Any                 - The next node after the atom:category element.
		/// </remarks>
		// Token: 0x06000F06 RID: 3846 RVA: 0x00035B24 File Offset: 0x00033D24
		private AtomCategoryMetadata ReadCategoryElementInCollection()
		{
			AtomCategoryMetadata atomCategoryMetadata = new AtomCategoryMetadata();
			while (base.XmlReader.MoveToNextAttribute())
			{
				string value = base.XmlReader.Value;
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace))
				{
					if (base.XmlReader.LocalNameEquals(this.AtomCategoryTermAttributeName))
					{
						atomCategoryMetadata.Term = value;
					}
					else if (base.XmlReader.LocalNameEquals(this.AtomCategorySchemeAttributeName))
					{
						atomCategoryMetadata.Scheme = value;
					}
					else if (base.XmlReader.LocalNameEquals(this.AtomCategoryLabelAttributeName))
					{
						atomCategoryMetadata.Label = value;
					}
				}
			}
			return atomCategoryMetadata;
		}

		/// <summary>Schema namespace for Atom.</summary>
		// Token: 0x04000527 RID: 1319
		private readonly string AtomNamespace;

		/// <summary>The name of the 'category' element in a service document.</summary>
		// Token: 0x04000528 RID: 1320
		private readonly string AtomCategoryElementName;

		/// <summary>The name of the 'href' attribute in an 'app:categories' element.</summary>
		// Token: 0x04000529 RID: 1321
		private readonly string AtomHRefAttributeName;

		/// <summary>The name of the 'fixed' attribute in an 'app:categories' element.</summary>
		// Token: 0x0400052A RID: 1322
		private readonly string AtomPublishingFixedAttributeName;

		/// <summary>The name of the 'scheme' attribute in an 'app:categories' or 'atom:category' element.</summary>
		// Token: 0x0400052B RID: 1323
		private readonly string AtomCategorySchemeAttributeName;

		/// <summary>The name of the 'term' attribute in an 'atom:category' element.</summary>
		// Token: 0x0400052C RID: 1324
		private readonly string AtomCategoryTermAttributeName;

		/// <summary>The name of the 'label' attribute in an 'atom:category' element.</summary>
		// Token: 0x0400052D RID: 1325
		private readonly string AtomCategoryLabelAttributeName;

		/// <summary>The empty namespace</summary>
		// Token: 0x0400052E RID: 1326
		private readonly string EmptyNamespace;
	}
}
