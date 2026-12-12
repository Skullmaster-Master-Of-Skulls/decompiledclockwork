using System;
using System.Xml.Schema;

namespace System.Xml
{
	/// <summary>Represents the document type declaration.</summary>
	// Token: 0x02000104 RID: 260
	public class XmlDocumentType : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlDocumentType" /> class.</summary>
		/// <param name="name">The qualified name; see the <see cref="P:System.Xml.XmlDocumentType.Name" /> property.</param>
		/// <param name="publicId">The public identifier; see the <see cref="P:System.Xml.XmlDocumentType.PublicId" /> property.</param>
		/// <param name="systemId">The system identifier; see the <see cref="P:System.Xml.XmlDocumentType.SystemId" /> property.</param>
		/// <param name="internalSubset">The DTD internal subset; see the <see cref="P:System.Xml.XmlDocumentType.InternalSubset" /> property.</param>
		/// <param name="doc">The parent document.</param>
		// Token: 0x06001248 RID: 4680 RVA: 0x0004C0C0 File Offset: 0x0004A2C0
		protected internal XmlDocumentType(string name, string publicId, string systemId, string internalSubset, XmlDocument doc)
			: base(doc)
		{
			this.name = name;
			this.publicId = publicId;
			this.systemId = systemId;
			this.namespaces = true;
			this.internalSubset = internalSubset;
			if (!doc.IsLoading)
			{
				doc.IsLoading = true;
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.ParseDocumentType(this);
				doc.IsLoading = false;
			}
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For DocumentType nodes, this property returns the name of the document type.</returns>
		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x0004C11F File Offset: 0x0004A31F
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For DocumentType nodes, this property returns the name of the document type.</returns>
		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x0004C127 File Offset: 0x0004A327
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For DocumentType nodes, this value is XmlNodeType.DocumentType.</returns>
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x0004C12F File Offset: 0x0004A32F
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.DocumentType;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. For document type nodes, the cloned node always includes the subtree, regardless of the parameter setting. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x0600124C RID: 4684 RVA: 0x0004C133 File Offset: 0x0004A333
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateDocumentType(this.name, this.publicId, this.systemId, this.internalSubset);
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.Because DocumentType nodes are read-only, this property always returns <see langword="true" />.</returns>
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x0004C158 File Offset: 0x0004A358
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.XmlEntity" /> nodes declared in the document type declaration.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNamedNodeMap" /> containing the <see langword="XmlEntity" /> nodes. The returned <see langword="XmlNamedNodeMap" /> is read-only.</returns>
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x0004C15B File Offset: 0x0004A35B
		public XmlNamedNodeMap Entities
		{
			get
			{
				if (this.entities == null)
				{
					this.entities = new XmlNamedNodeMap(this);
				}
				return this.entities;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.XmlNotation" /> nodes present in the document type declaration.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNamedNodeMap" /> containing the <see langword="XmlNotation" /> nodes. The returned <see langword="XmlNamedNodeMap" /> is read-only.</returns>
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x0004C177 File Offset: 0x0004A377
		public XmlNamedNodeMap Notations
		{
			get
			{
				if (this.notations == null)
				{
					this.notations = new XmlNamedNodeMap(this);
				}
				return this.notations;
			}
		}

		/// <summary>Gets the value of the public identifier on the DOCTYPE declaration.</summary>
		/// <returns>The public identifier on the DOCTYPE. If there is no public identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x0004C193 File Offset: 0x0004A393
		public string PublicId
		{
			get
			{
				return this.publicId;
			}
		}

		/// <summary>Gets the value of the system identifier on the DOCTYPE declaration.</summary>
		/// <returns>The system identifier on the DOCTYPE. If there is no system identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x0004C19B File Offset: 0x0004A39B
		public string SystemId
		{
			get
			{
				return this.systemId;
			}
		}

		/// <summary>Gets the value of the document type definition (DTD) internal subset on the DOCTYPE declaration.</summary>
		/// <returns>The DTD internal subset on the DOCTYPE. If there is no DTD internal subset, String.Empty is returned.</returns>
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x0004C1A3 File Offset: 0x0004A3A3
		public string InternalSubset
		{
			get
			{
				return this.internalSubset;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x0004C1AB File Offset: 0x0004A3AB
		// (set) Token: 0x06001254 RID: 4692 RVA: 0x0004C1B3 File Offset: 0x0004A3B3
		internal bool ParseWithNamespaces
		{
			get
			{
				return this.namespaces;
			}
			set
			{
				this.namespaces = value;
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06001255 RID: 4693 RVA: 0x0004C1BC File Offset: 0x0004A3BC
		public override void WriteTo(XmlWriter w)
		{
			w.WriteDocType(this.name, this.publicId, this.systemId, this.internalSubset);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. For <see langword="XmlDocumentType" /> nodes, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06001256 RID: 4694 RVA: 0x0004C1DC File Offset: 0x0004A3DC
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x0004C1DE File Offset: 0x0004A3DE
		// (set) Token: 0x06001258 RID: 4696 RVA: 0x0004C1E6 File Offset: 0x0004A3E6
		internal SchemaInfo DtdSchemaInfo
		{
			get
			{
				return this.schemaInfo;
			}
			set
			{
				this.schemaInfo = value;
			}
		}

		// Token: 0x04000509 RID: 1289
		private string name;

		// Token: 0x0400050A RID: 1290
		private string publicId;

		// Token: 0x0400050B RID: 1291
		private string systemId;

		// Token: 0x0400050C RID: 1292
		private string internalSubset;

		// Token: 0x0400050D RID: 1293
		private bool namespaces;

		// Token: 0x0400050E RID: 1294
		private XmlNamedNodeMap entities;

		// Token: 0x0400050F RID: 1295
		private XmlNamedNodeMap notations;

		// Token: 0x04000510 RID: 1296
		private SchemaInfo schemaInfo;
	}
}
