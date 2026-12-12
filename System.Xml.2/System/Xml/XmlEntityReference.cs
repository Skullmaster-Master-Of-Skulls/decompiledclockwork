using System;

namespace System.Xml
{
	/// <summary>Represents an entity reference node.</summary>
	// Token: 0x0200010D RID: 269
	public class XmlEntityReference : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlEntityReference" /> class.</summary>
		/// <param name="name">The name of the entity reference; see the <see cref="P:System.Xml.XmlEntityReference.Name" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x060012E2 RID: 4834 RVA: 0x0004E340 File Offset: 0x0004C540
		protected internal XmlEntityReference(string name, XmlDocument doc)
			: base(doc)
		{
			if (!doc.IsLoading && name.Length > 0 && name[0] == '#')
			{
				throw new ArgumentException(Res.GetString("Xdom_InvalidCharacter_EntityReference"));
			}
			this.name = doc.NameTable.Add(name);
			doc.fEntRefNodesPresent = true;
		}

		/// <summary>Gets the name of the node.</summary>
		/// <returns>The name of the entity referenced.</returns>
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060012E3 RID: 4835 RVA: 0x0004E399 File Offset: 0x0004C599
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For <see langword="XmlEntityReference" /> nodes, this property returns the name of the entity referenced.</returns>
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x0004E3A1 File Offset: 0x0004C5A1
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The value of the node. For <see langword="XmlEntityReference" /> nodes, this property returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">Node is read-only. </exception>
		/// <exception cref="T:System.InvalidOperationException">Setting the property. </exception>
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0004E3A9 File Offset: 0x0004C5A9
		// (set) Token: 0x060012E6 RID: 4838 RVA: 0x0004E3AC File Offset: 0x0004C5AC
		public override string Value
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("Xdom_EntRef_SetVal"));
			}
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>The node type. For <see langword="XmlEntityReference" /> nodes, the value is XmlNodeType.EntityReference.</returns>
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060012E7 RID: 4839 RVA: 0x0004E3BD File Offset: 0x0004C5BD
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.EntityReference;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. For <see langword="XmlEntityReference" /> nodes, this method always returns an entity reference node with no children. The replacement text is set when the node is inserted into a parent. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x060012E8 RID: 4840 RVA: 0x0004E3C0 File Offset: 0x0004C5C0
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateEntityReference(this.name);
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.Because <see langword="XmlEntityReference" /> nodes are read-only, this property always returns <see langword="true" />.</returns>
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x0004E3E0 File Offset: 0x0004C5E0
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x0004E3E3 File Offset: 0x0004C5E3
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0004E3E8 File Offset: 0x0004C5E8
		internal override void SetParent(XmlNode node)
		{
			base.SetParent(node);
			if (this.LastNode == null && node != null && node != this.OwnerDocument)
			{
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.ExpandEntityReference(this);
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0004E41D File Offset: 0x0004C61D
		internal override void SetParentForLoad(XmlNode node)
		{
			this.SetParent(node);
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x0004E426 File Offset: 0x0004C626
		// (set) Token: 0x060012EE RID: 4846 RVA: 0x0004E42E File Offset: 0x0004C62E
		internal override XmlLinkedNode LastNode
		{
			get
			{
				return this.lastChild;
			}
			set
			{
				this.lastChild = value;
			}
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0004E438 File Offset: 0x0004C638
		internal override bool IsValidChildType(XmlNodeType type)
		{
			switch (type)
			{
			case XmlNodeType.Element:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.EntityReference:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				return true;
			}
			return false;
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060012F0 RID: 4848 RVA: 0x0004E48A File Offset: 0x0004C68A
		public override void WriteTo(XmlWriter w)
		{
			w.WriteEntityRef(this.name);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060012F1 RID: 4849 RVA: 0x0004E498 File Offset: 0x0004C698
		public override void WriteContentTo(XmlWriter w)
		{
			foreach (object obj in this)
			{
				XmlNode xmlNode = (XmlNode)obj;
				xmlNode.WriteTo(w);
			}
		}

		/// <summary>Gets the base Uniform Resource Identifier (URI) of the current node.</summary>
		/// <returns>The location from which the node was loaded.</returns>
		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x0004E4EC File Offset: 0x0004C6EC
		public override string BaseURI
		{
			get
			{
				return this.OwnerDocument.BaseURI;
			}
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0004E4FC File Offset: 0x0004C6FC
		private string ConstructBaseURI(string baseURI, string systemId)
		{
			if (baseURI == null)
			{
				return systemId;
			}
			int num = baseURI.LastIndexOf('/') + 1;
			string text = baseURI;
			if (num > 0 && num < baseURI.Length)
			{
				text = baseURI.Substring(0, num);
			}
			else if (num == 0)
			{
				text += "\\";
			}
			return text + systemId.Replace('\\', '/');
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060012F4 RID: 4852 RVA: 0x0004E554 File Offset: 0x0004C754
		internal string ChildBaseURI
		{
			get
			{
				XmlEntity entityNode = this.OwnerDocument.GetEntityNode(this.name);
				if (entityNode == null)
				{
					return string.Empty;
				}
				if (entityNode.SystemId != null && entityNode.SystemId.Length > 0)
				{
					return this.ConstructBaseURI(entityNode.BaseURI, entityNode.SystemId);
				}
				return entityNode.BaseURI;
			}
		}

		// Token: 0x04000543 RID: 1347
		private string name;

		// Token: 0x04000544 RID: 1348
		private XmlLinkedNode lastChild;
	}
}
