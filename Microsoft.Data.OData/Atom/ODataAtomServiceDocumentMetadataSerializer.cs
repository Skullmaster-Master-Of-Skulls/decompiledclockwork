using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM serializer for ATOM metadata in a service document
	/// </summary>
	// Token: 0x020001C0 RID: 448
	internal sealed class ODataAtomServiceDocumentMetadataSerializer : ODataAtomMetadataSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x06000DE4 RID: 3556 RVA: 0x0003096F File Offset: 0x0002EB6F
		internal ODataAtomServiceDocumentMetadataSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
		}

		/// <summary>
		/// Writes the ATOM metadata for a single workspace element.
		/// </summary>
		/// <param name="workspace">The workspace element to get the metadata for and write it.</param>
		// Token: 0x06000DE5 RID: 3557 RVA: 0x00030978 File Offset: 0x0002EB78
		internal void WriteWorkspaceMetadata(ODataWorkspace workspace)
		{
			AtomWorkspaceMetadata annotation = workspace.GetAnnotation<AtomWorkspaceMetadata>();
			AtomTextConstruct atomTextConstruct = null;
			if (annotation != null)
			{
				atomTextConstruct = annotation.Title;
			}
			if (atomTextConstruct == null)
			{
				atomTextConstruct = new AtomTextConstruct
				{
					Text = "Default"
				};
			}
			if (base.UseServerFormatBehavior && atomTextConstruct.Kind == AtomTextConstructKind.Text)
			{
				base.WriteElementWithTextContent("atom", "title", "http://www.w3.org/2005/Atom", atomTextConstruct.Text);
				return;
			}
			base.WriteTextConstruct("atom", "title", "http://www.w3.org/2005/Atom", atomTextConstruct);
		}

		/// <summary>
		/// Writes the ATOM metadata for a single (resource) collection element.
		/// </summary>
		/// <param name="collection">The collection element to get the metadata for and write it.</param>
		// Token: 0x06000DE6 RID: 3558 RVA: 0x000309F0 File Offset: 0x0002EBF0
		internal void WriteResourceCollectionMetadata(ODataResourceCollectionInfo collection)
		{
			AtomResourceCollectionMetadata annotation = collection.GetAnnotation<AtomResourceCollectionMetadata>();
			AtomTextConstruct atomTextConstruct = null;
			if (annotation != null)
			{
				atomTextConstruct = annotation.Title;
			}
			if (collection.Name != null)
			{
				if (atomTextConstruct == null)
				{
					atomTextConstruct = new AtomTextConstruct
					{
						Text = collection.Name
					};
				}
				else if (string.CompareOrdinal(atomTextConstruct.Text, collection.Name) != 0)
				{
					throw new ODataException(Strings.ODataAtomServiceDocumentMetadataSerializer_ResourceCollectionNameAndTitleMismatch(collection.Name, atomTextConstruct.Text));
				}
			}
			if (base.UseServerFormatBehavior && atomTextConstruct.Kind == AtomTextConstructKind.Text)
			{
				base.WriteElementWithTextContent("atom", "title", "http://www.w3.org/2005/Atom", atomTextConstruct.Text);
			}
			else
			{
				base.WriteTextConstruct("atom", "title", "http://www.w3.org/2005/Atom", atomTextConstruct);
			}
			if (annotation != null)
			{
				string accept = annotation.Accept;
				if (accept != null)
				{
					base.WriteElementWithTextContent(string.Empty, "accept", "http://www.w3.org/2007/app", accept);
				}
				AtomCategoriesMetadata categories = annotation.Categories;
				if (categories != null)
				{
					base.XmlWriter.WriteStartElement(string.Empty, "categories", "http://www.w3.org/2007/app");
					Uri href = categories.Href;
					bool? @fixed = categories.Fixed;
					string scheme = categories.Scheme;
					IEnumerable<AtomCategoryMetadata> categories2 = categories.Categories;
					if (href != null)
					{
						if (@fixed != null || scheme != null || (categories2 != null && categories2.Any<AtomCategoryMetadata>()))
						{
							throw new ODataException(Strings.ODataAtomWriterMetadataUtils_CategoriesHrefWithOtherValues);
						}
						base.XmlWriter.WriteAttributeString("href", base.UriToUrlAttributeValue(href));
					}
					else
					{
						if (@fixed != null)
						{
							base.XmlWriter.WriteAttributeString("fixed", @fixed.Value ? "yes" : "no");
						}
						if (scheme != null)
						{
							base.XmlWriter.WriteAttributeString("scheme", scheme);
						}
						if (categories2 != null)
						{
							foreach (AtomCategoryMetadata atomCategoryMetadata in categories2)
							{
								base.WriteCategory("atom", atomCategoryMetadata.Term, atomCategoryMetadata.Scheme, atomCategoryMetadata.Label);
							}
						}
					}
					base.XmlWriter.WriteEndElement();
				}
			}
		}
	}
}
