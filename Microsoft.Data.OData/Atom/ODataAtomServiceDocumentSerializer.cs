using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM serializer for service documents.
	/// </summary>
	// Token: 0x020001C1 RID: 449
	internal sealed class ODataAtomServiceDocumentSerializer : ODataAtomSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x06000DE7 RID: 3559 RVA: 0x00030C0C File Offset: 0x0002EE0C
		internal ODataAtomServiceDocumentSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
			this.atomServiceDocumentMetadataSerializer = new ODataAtomServiceDocumentMetadataSerializer(atomOutputContext);
		}

		/// <summary>
		/// Writes a service document in ATOM/XML format.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x06000DE8 RID: 3560 RVA: 0x00030C24 File Offset: 0x0002EE24
		internal void WriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			IEnumerable<ODataResourceCollectionInfo> collections = defaultWorkspace.Collections;
			base.WritePayloadStart();
			base.XmlWriter.WriteStartElement(string.Empty, "service", "http://www.w3.org/2007/app");
			if (base.MessageWriterSettings.BaseUri != null)
			{
				base.XmlWriter.WriteAttributeString("base", "http://www.w3.org/XML/1998/namespace", base.MessageWriterSettings.BaseUri.AbsoluteUri);
			}
			base.XmlWriter.WriteAttributeString("xmlns", "http://www.w3.org/2000/xmlns/", "http://www.w3.org/2007/app");
			base.XmlWriter.WriteAttributeString("atom", "http://www.w3.org/2000/xmlns/", "http://www.w3.org/2005/Atom");
			base.XmlWriter.WriteStartElement(string.Empty, "workspace", "http://www.w3.org/2007/app");
			this.atomServiceDocumentMetadataSerializer.WriteWorkspaceMetadata(defaultWorkspace);
			if (collections != null)
			{
				foreach (ODataResourceCollectionInfo odataResourceCollectionInfo in collections)
				{
					ValidationUtils.ValidateResourceCollectionInfo(odataResourceCollectionInfo);
					base.XmlWriter.WriteStartElement(string.Empty, "collection", "http://www.w3.org/2007/app");
					base.XmlWriter.WriteAttributeString("href", base.UriToUrlAttributeValue(odataResourceCollectionInfo.Url));
					this.atomServiceDocumentMetadataSerializer.WriteResourceCollectionMetadata(odataResourceCollectionInfo);
					base.XmlWriter.WriteEndElement();
				}
			}
			base.XmlWriter.WriteEndElement();
			base.XmlWriter.WriteEndElement();
			base.WritePayloadEnd();
		}

		/// <summary>
		/// The serializer for service document ATOM metadata.
		/// </summary>
		// Token: 0x040004AD RID: 1197
		private readonly ODataAtomServiceDocumentMetadataSerializer atomServiceDocumentMetadataSerializer;
	}
}
