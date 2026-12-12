using System;

namespace System.Xml
{
	/// <summary>Represents an entity declaration, such as &lt;!ENTITY... &gt;.</summary>
	// Token: 0x0200010C RID: 268
	public class XmlEntity : XmlNode
	{
		// Token: 0x060012CC RID: 4812 RVA: 0x0004E1F8 File Offset: 0x0004C3F8
		internal XmlEntity(string name, string strdata, string publicId, string systemId, string notationName, XmlDocument doc)
			: base(doc)
		{
			this.name = doc.NameTable.Add(name);
			this.publicId = publicId;
			this.systemId = systemId;
			this.notationName = notationName;
			this.unparsedReplacementStr = strdata;
			this.childrenFoliating = false;
		}

		/// <summary>Creates a duplicate of this node. Entity nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlEntity" /> object throws an exception.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself.</param>
		/// <returns>Returns a copy of the <see cref="T:System.Xml.XmlNode" /> from which the method is called.</returns>
		/// <exception cref="T:System.InvalidOperationException">Entity nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlEntity" /> object throws an exception.</exception>
		// Token: 0x060012CD RID: 4813 RVA: 0x0004E245 File Offset: 0x0004C445
		public override XmlNode CloneNode(bool deep)
		{
			throw new InvalidOperationException(Res.GetString("Xdom_Node_Cloning"));
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.Because <see langword="XmlEntity" /> nodes are read-only, this property always returns <see langword="true" />.</returns>
		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x0004E256 File Offset: 0x0004C456
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the name of the node.</summary>
		/// <returns>The name of the entity.</returns>
		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060012CF RID: 4815 RVA: 0x0004E259 File Offset: 0x0004C459
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the name of the node without the namespace prefix.</summary>
		/// <returns>For <see langword="XmlEntity" /> nodes, this property returns the name of the entity.</returns>
		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0004E261 File Offset: 0x0004C461
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the concatenated values of the entity node and all its children.</summary>
		/// <returns>The concatenated values of the node and all its children.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x0004E269 File Offset: 0x0004C469
		// (set) Token: 0x060012D2 RID: 4818 RVA: 0x0004E271 File Offset: 0x0004C471
		public override string InnerText
		{
			get
			{
				return base.InnerText;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("Xdom_Ent_Innertext"));
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x0004E282 File Offset: 0x0004C482
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x0004E288 File Offset: 0x0004C488
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x0004E2BF File Offset: 0x0004C4BF
		internal override XmlLinkedNode LastNode
		{
			get
			{
				if (this.lastChild == null && !this.childrenFoliating)
				{
					this.childrenFoliating = true;
					XmlLoader xmlLoader = new XmlLoader();
					xmlLoader.ExpandEntity(this);
				}
				return this.lastChild;
			}
			set
			{
				this.lastChild = value;
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0004E2C8 File Offset: 0x0004C4C8
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return type == XmlNodeType.Text || type == XmlNodeType.Element || type == XmlNodeType.ProcessingInstruction || type == XmlNodeType.Comment || type == XmlNodeType.CDATA || type == XmlNodeType.Whitespace || type == XmlNodeType.SignificantWhitespace || type == XmlNodeType.EntityReference;
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>The node type. For <see langword="XmlEntity" /> nodes, the value is XmlNodeType.Entity.</returns>
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x0004E2EE File Offset: 0x0004C4EE
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Entity;
			}
		}

		/// <summary>Gets the value of the public identifier on the entity declaration.</summary>
		/// <returns>The public identifier on the entity. If there is no public identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x0004E2F1 File Offset: 0x0004C4F1
		public string PublicId
		{
			get
			{
				return this.publicId;
			}
		}

		/// <summary>Gets the value of the system identifier on the entity declaration.</summary>
		/// <returns>The system identifier on the entity. If there is no system identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x0004E2F9 File Offset: 0x0004C4F9
		public string SystemId
		{
			get
			{
				return this.systemId;
			}
		}

		/// <summary>Gets the name of the optional NDATA attribute on the entity declaration.</summary>
		/// <returns>The name of the NDATA attribute. If there is no NDATA, <see langword="null" /> is returned.</returns>
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x0004E301 File Offset: 0x0004C501
		public string NotationName
		{
			get
			{
				return this.notationName;
			}
		}

		/// <summary>Gets the markup representing this node and all its children.</summary>
		/// <returns>For <see langword="XmlEntity" /> nodes, String.Empty is returned.</returns>
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x0004E309 File Offset: 0x0004C509
		public override string OuterXml
		{
			get
			{
				return string.Empty;
			}
		}

		/// <summary>Gets the markup representing the children of this node.</summary>
		/// <returns>For <see langword="XmlEntity" /> nodes, String.Empty is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x0004E310 File Offset: 0x0004C510
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x0004E317 File Offset: 0x0004C517
		public override string InnerXml
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("Xdom_Set_InnerXml"));
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />. For <see langword="XmlEntity" /> nodes, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060012DE RID: 4830 RVA: 0x0004E328 File Offset: 0x0004C528
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. For <see langword="XmlEntity" /> nodes, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060012DF RID: 4831 RVA: 0x0004E32A File Offset: 0x0004C52A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		/// <summary>Gets the base Uniform Resource Identifier (URI) of the current node.</summary>
		/// <returns>The location from which the node was loaded.</returns>
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x0004E32C File Offset: 0x0004C52C
		public override string BaseURI
		{
			get
			{
				return this.baseURI;
			}
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0004E334 File Offset: 0x0004C534
		internal void SetBaseURI(string inBaseURI)
		{
			this.baseURI = inBaseURI;
		}

		// Token: 0x0400053B RID: 1339
		private string publicId;

		// Token: 0x0400053C RID: 1340
		private string systemId;

		// Token: 0x0400053D RID: 1341
		private string notationName;

		// Token: 0x0400053E RID: 1342
		private string name;

		// Token: 0x0400053F RID: 1343
		private string unparsedReplacementStr;

		// Token: 0x04000540 RID: 1344
		private string baseURI;

		// Token: 0x04000541 RID: 1345
		private XmlLinkedNode lastChild;

		// Token: 0x04000542 RID: 1346
		private bool childrenFoliating;
	}
}
