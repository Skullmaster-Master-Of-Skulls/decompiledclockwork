using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// /// OData ATOM deserializer for service document.
	/// </summary>
	// Token: 0x0200021E RID: 542
	internal sealed class ODataAtomServiceDocumentDeserializer : ODataAtomDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x060010E6 RID: 4326 RVA: 0x0003F5B4 File Offset: 0x0003D7B4
		internal ODataAtomServiceDocumentDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.AtomPublishingServiceElementName = nameTable.Add("service");
			this.AtomPublishingWorkspaceElementName = nameTable.Add("workspace");
			this.AtomPublishingCollectionElementName = nameTable.Add("collection");
			this.AtomPublishingAcceptElementName = nameTable.Add("accept");
			this.AtomPublishingCategoriesElementName = nameTable.Add("categories");
			this.AtomHRefAttributeName = nameTable.Add("href");
			this.AtomPublishingNamespace = nameTable.Add("http://www.w3.org/2007/app");
			this.AtomNamespace = nameTable.Add("http://www.w3.org/2005/Atom");
			this.AtomTitleElementName = nameTable.Add("title");
			this.EmptyNamespace = nameTable.Add(string.Empty);
		}

		/// <summary>
		/// ATOM deserializer for ATOM metadata on service documents.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0003F67E File Offset: 0x0003D87E
		private ODataAtomServiceDocumentMetadataDeserializer ServiceDocumentMetadataDeserializer
		{
			get
			{
				if (this.serviceDocumentMetadataDeserializer == null)
				{
					this.serviceDocumentMetadataDeserializer = new ODataAtomServiceDocumentMetadataDeserializer(base.AtomInputContext);
				}
				return this.serviceDocumentMetadataDeserializer;
			}
		}

		/// <summary>
		/// Reads a service document.
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element - The start element of the service document.
		/// Post-Condtion:   XmlNodeType.None    - The reader must be at the end of the input.
		/// </remarks>   
		// Token: 0x060010E8 RID: 4328 RVA: 0x0003F6A0 File Offset: 0x0003D8A0
		internal ODataWorkspace ReadServiceDocument()
		{
			base.ReadPayloadStart();
			if (!base.XmlReader.NamespaceEquals(this.AtomPublishingNamespace) || !base.XmlReader.LocalNameEquals(this.AtomPublishingServiceElementName))
			{
				throw new ODataException(Strings.ODataAtomServiceDocumentDeserializer_ServiceDocumentRootElementWrongNameOrNamespace(base.XmlReader.LocalName, base.XmlReader.NamespaceURI));
			}
			ODataWorkspace odataWorkspace = null;
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.Read();
				odataWorkspace = this.ReadWorkspace();
			}
			if (odataWorkspace == null)
			{
				throw new ODataException(Strings.ODataAtomServiceDocumentDeserializer_MissingWorkspaceElement);
			}
			this.SkipToElementInAtomPublishingNamespace();
			if (base.XmlReader.NodeType != XmlNodeType.Element)
			{
				base.XmlReader.Read();
				base.ReadPayloadEnd();
				return odataWorkspace;
			}
			if (base.XmlReader.LocalNameEquals(this.AtomPublishingWorkspaceElementName))
			{
				throw new ODataException(Strings.ODataAtomServiceDocumentDeserializer_MultipleWorkspaceElementsFound);
			}
			throw new ODataException(Strings.ODataAtomServiceDocumentDeserializer_UnexpectedElementInServiceDocument(base.XmlReader.LocalName));
		}

		/// <summary>
		/// Reads a workspace of a service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the workspace of a service document.</returns>
		/// <remarks>
		/// Pre-Condition:  Any    - the next node after the service element.
		/// Post-Condition: Any    - The next node after the workspace element. 
		/// </remarks>
		// Token: 0x060010E9 RID: 4329 RVA: 0x0003F788 File Offset: 0x0003D988
		private ODataWorkspace ReadWorkspace()
		{
			bool enableAtomMetadataReading = base.AtomInputContext.MessageReaderSettings.EnableAtomMetadataReading;
			this.SkipToElementInAtomPublishingNamespace();
			if (base.XmlReader.NodeType == XmlNodeType.EndElement)
			{
				return null;
			}
			if (!base.XmlReader.LocalNameEquals(this.AtomPublishingWorkspaceElementName))
			{
				throw new ODataException(Strings.ODataAtomServiceDocumentDeserializer_UnexpectedElementInServiceDocument(base.XmlReader.LocalName));
			}
			List<ODataResourceCollectionInfo> list = new List<ODataResourceCollectionInfo>();
			AtomWorkspaceMetadata atomWorkspaceMetadata = null;
			if (enableAtomMetadataReading)
			{
				atomWorkspaceMetadata = new AtomWorkspaceMetadata();
			}
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.ReadStartElement();
				for (;;)
				{
					base.XmlReader.SkipInsignificantNodes();
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							base.XmlReader.Skip();
						}
					}
					else if (base.XmlReader.NamespaceEquals(this.AtomPublishingNamespace))
					{
						if (!base.XmlReader.LocalNameEquals(this.AtomPublishingCollectionElementName))
						{
							break;
						}
						ODataResourceCollectionInfo odataResourceCollectionInfo = this.ReadCollectionElement();
						list.Add(odataResourceCollectionInfo);
					}
					else if (enableAtomMetadataReading && base.XmlReader.NamespaceEquals(this.AtomNamespace))
					{
						if (base.XmlReader.LocalNameEquals(this.AtomTitleElementName))
						{
							this.ServiceDocumentMetadataDeserializer.ReadTitleElementInWorkspace(atomWorkspaceMetadata);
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
					if (base.XmlReader.NodeType == XmlNodeType.EndElement)
					{
						goto IL_0162;
					}
				}
				throw new ODataException(Strings.ODataAtomServiceDocumentDeserializer_UnexpectedElementInWorkspace(base.XmlReader.LocalName));
			}
			IL_0162:
			base.XmlReader.Read();
			ODataWorkspace odataWorkspace = new ODataWorkspace
			{
				Collections = new ReadOnlyEnumerable<ODataResourceCollectionInfo>(list)
			};
			if (enableAtomMetadataReading)
			{
				odataWorkspace.SetAnnotation<AtomWorkspaceMetadata>(atomWorkspaceMetadata);
			}
			return odataWorkspace;
		}

		/// <summary>
		/// Reads a resource collection element of a workspace of the service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataResourceCollectionInfo" /> representing the resource collection in a workspace of a service document.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the collection element inside the workspace.
		/// Post-Condition: Any    - The next node after the collection element. 
		/// </remarks>   
		// Token: 0x060010EA RID: 4330 RVA: 0x0003F928 File Offset: 0x0003DB28
		private ODataResourceCollectionInfo ReadCollectionElement()
		{
			ODataResourceCollectionInfo odataResourceCollectionInfo = new ODataResourceCollectionInfo();
			string attribute = base.XmlReader.GetAttribute(this.AtomHRefAttributeName, this.EmptyNamespace);
			ValidationUtils.ValidateResourceCollectionInfoUrl(attribute);
			odataResourceCollectionInfo.Url = base.ProcessUriFromPayload(attribute, base.XmlReader.XmlBaseUri);
			bool enableAtomMetadataReading = base.MessageReaderSettings.EnableAtomMetadataReading;
			AtomResourceCollectionMetadata atomResourceCollectionMetadata = null;
			if (enableAtomMetadataReading)
			{
				atomResourceCollectionMetadata = new AtomResourceCollectionMetadata();
			}
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.ReadStartElement();
				for (;;)
				{
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							base.XmlReader.Skip();
						}
					}
					else if (base.XmlReader.NamespaceEquals(this.AtomPublishingNamespace))
					{
						if (base.XmlReader.LocalNameEquals(this.AtomPublishingCategoriesElementName))
						{
							if (enableAtomMetadataReading)
							{
								this.ServiceDocumentMetadataDeserializer.ReadCategoriesElementInCollection(atomResourceCollectionMetadata);
							}
							else
							{
								base.XmlReader.Skip();
							}
						}
						else
						{
							if (!base.XmlReader.LocalNameEquals(this.AtomPublishingAcceptElementName))
							{
								break;
							}
							if (enableAtomMetadataReading)
							{
								this.ServiceDocumentMetadataDeserializer.ReadAcceptElementInCollection(atomResourceCollectionMetadata);
							}
							else
							{
								base.XmlReader.Skip();
							}
						}
					}
					else if (base.XmlReader.NamespaceEquals(this.AtomNamespace))
					{
						if (base.XmlReader.LocalNameEquals(this.AtomTitleElementName))
						{
							this.ServiceDocumentMetadataDeserializer.ReadTitleElementInCollection(atomResourceCollectionMetadata, odataResourceCollectionInfo);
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
					if (base.XmlReader.NodeType == XmlNodeType.EndElement)
					{
						goto IL_018B;
					}
				}
				throw new ODataException(Strings.ODataAtomServiceDocumentDeserializer_UnexpectedElementInResourceCollection(base.XmlReader.LocalName));
			}
			IL_018B:
			base.XmlReader.Read();
			if (enableAtomMetadataReading)
			{
				odataResourceCollectionInfo.SetAnnotation<AtomResourceCollectionMetadata>(atomResourceCollectionMetadata);
			}
			return odataResourceCollectionInfo;
		}

		/// <summary>
		/// Reads from the Xml reader skipping all nodes until an Element or an EndElement in the ATOM
		/// publishing namespace is found.
		/// </summary>
		// Token: 0x060010EB RID: 4331 RVA: 0x0003FAD8 File Offset: 0x0003DCD8
		private void SkipToElementInAtomPublishingNamespace()
		{
			for (;;)
			{
				XmlNodeType nodeType = base.XmlReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						return;
					}
					base.XmlReader.Skip();
				}
				else
				{
					if (base.XmlReader.NamespaceEquals(this.AtomPublishingNamespace))
					{
						break;
					}
					base.XmlReader.Skip();
				}
			}
		}

		/// <summary>The name of the top-level service document element.</summary>
		// Token: 0x0400062A RID: 1578
		private readonly string AtomPublishingServiceElementName;

		/// <summary>The name of the 'workspace' element of a service document.</summary>
		// Token: 0x0400062B RID: 1579
		private readonly string AtomPublishingWorkspaceElementName;

		/// <summary>href attribute name in Atom.</summary>
		// Token: 0x0400062C RID: 1580
		private readonly string AtomHRefAttributeName;

		/// <summary>The name of the 'collection' element of a service document.</summary>
		// Token: 0x0400062D RID: 1581
		private readonly string AtomPublishingCollectionElementName;

		/// <summary>The name of the 'categories' element of a service document.</summary>
		// Token: 0x0400062E RID: 1582
		private readonly string AtomPublishingCategoriesElementName;

		/// <summary>The name of the 'accept' element of a service document.</summary>
		// Token: 0x0400062F RID: 1583
		private readonly string AtomPublishingAcceptElementName;

		/// <summary>The Atom Publishing Protocol (APP) namespace.</summary>
		// Token: 0x04000630 RID: 1584
		private readonly string AtomPublishingNamespace;

		/// <summary>The ATOM namespace.</summary>
		// Token: 0x04000631 RID: 1585
		private readonly string AtomNamespace;

		/// <summary>The name of the 'title' element of a service document.</summary>
		// Token: 0x04000632 RID: 1586
		private readonly string AtomTitleElementName;

		/// <summary>The emtpy namespace used for attributes in no namespace.</summary>
		// Token: 0x04000633 RID: 1587
		private readonly string EmptyNamespace;

		/// <summary>
		/// ATOM deserializer for ATOM metadata on service documents.
		/// This is created on-demand only when needed, but then it's cached.
		/// </summary>
		// Token: 0x04000634 RID: 1588
		private ODataAtomServiceDocumentMetadataDeserializer serviceDocumentMetadataDeserializer;
	}
}
