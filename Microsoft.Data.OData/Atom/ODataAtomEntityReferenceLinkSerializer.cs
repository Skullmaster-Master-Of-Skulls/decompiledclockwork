using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM serializer for entity reference links.
	/// </summary>
	// Token: 0x020000F3 RID: 243
	internal sealed class ODataAtomEntityReferenceLinkSerializer : ODataAtomSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x06000626 RID: 1574 RVA: 0x00015EFE File Offset: 0x000140FE
		internal ODataAtomEntityReferenceLinkSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
		}

		/// <summary>
		/// Writes a single Uri in response to a $links query.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write out.</param>
		// Token: 0x06000627 RID: 1575 RVA: 0x00015F07 File Offset: 0x00014107
		internal void WriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink)
		{
			base.WritePayloadStart();
			this.WriteEntityReferenceLink(entityReferenceLink, true);
			base.WritePayloadEnd();
		}

		/// <summary>
		/// Writes a set of links (Uris) in response to a $links query; includes optional count and next-page-link information.
		/// </summary>
		/// <param name="entityReferenceLinks">The entity reference links to write.</param>
		// Token: 0x06000628 RID: 1576 RVA: 0x00015F20 File Offset: 0x00014120
		internal void WriteEntityReferenceLinks(ODataEntityReferenceLinks entityReferenceLinks)
		{
			base.WritePayloadStart();
			base.XmlWriter.WriteStartElement(string.Empty, "links", base.MessageWriterSettings.WriterBehavior.ODataNamespace);
			base.XmlWriter.WriteAttributeString("xmlns", base.MessageWriterSettings.WriterBehavior.ODataNamespace);
			if (entityReferenceLinks.Count != null)
			{
				base.WriteCount(entityReferenceLinks.Count.Value, true);
			}
			IEnumerable<ODataEntityReferenceLink> links = entityReferenceLinks.Links;
			if (links != null)
			{
				foreach (ODataEntityReferenceLink odataEntityReferenceLink in links)
				{
					WriterValidationUtils.ValidateEntityReferenceLinkNotNull(odataEntityReferenceLink);
					this.WriteEntityReferenceLink(odataEntityReferenceLink, false);
				}
			}
			if (entityReferenceLinks.NextPageLink != null)
			{
				string text = base.UriToUrlAttributeValue(entityReferenceLinks.NextPageLink);
				base.XmlWriter.WriteElementString(string.Empty, "next", base.MessageWriterSettings.WriterBehavior.ODataNamespace, text);
			}
			base.XmlWriter.WriteEndElement();
			base.WritePayloadEnd();
		}

		/// <summary>
		/// Writes a single Uri in response to a $links query.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write out.</param>
		/// <param name="isTopLevel">
		/// A flag indicating whether the link is written as top-level element or not; 
		/// this controls whether to include namespace declarations etc.
		/// </param>
		// Token: 0x06000629 RID: 1577 RVA: 0x00016044 File Offset: 0x00014244
		private void WriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink, bool isTopLevel)
		{
			WriterValidationUtils.ValidateEntityReferenceLink(entityReferenceLink);
			string text = ((base.UseClientFormatBehavior && isTopLevel) ? "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata" : base.MessageWriterSettings.WriterBehavior.ODataNamespace);
			base.XmlWriter.WriteStartElement(string.Empty, "uri", text);
			if (isTopLevel)
			{
				base.XmlWriter.WriteAttributeString("xmlns", text);
			}
			base.XmlWriter.WriteString(base.UriToUrlAttributeValue(entityReferenceLink.Url));
			base.XmlWriter.WriteEndElement();
		}
	}
}
