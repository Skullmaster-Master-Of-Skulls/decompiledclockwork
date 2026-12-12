using System;

namespace System.Xml
{
	/// <summary>Represents a notation declaration, such as &lt;!NOTATION... &gt;.</summary>
	// Token: 0x0200011B RID: 283
	public class XmlNotation : XmlNode
	{
		// Token: 0x0600140C RID: 5132 RVA: 0x00053A07 File Offset: 0x00051C07
		internal XmlNotation(string name, string publicId, string systemId, XmlDocument doc)
			: base(doc)
		{
			this.name = doc.NameTable.Add(name);
			this.publicId = publicId;
			this.systemId = systemId;
		}

		/// <summary>Gets the name of the current node.</summary>
		/// <returns>The name of the notation.</returns>
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x00053A32 File Offset: 0x00051C32
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the name of the current node without the namespace prefix.</summary>
		/// <returns>For <see langword="XmlNotation" /> nodes, this property returns the name of the notation.</returns>
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x00053A3A File Offset: 0x00051C3A
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>The node type. For <see langword="XmlNotation" /> nodes, the value is XmlNodeType.Notation.</returns>
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x00053A42 File Offset: 0x00051C42
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Notation;
			}
		}

		/// <summary>Creates a duplicate of this node. Notation nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlNotation" /> object throws an exception.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself.</param>
		/// <returns>Returns a <see cref="T:System.Xml.XmlNode" /> copy of the node from which the method is called.</returns>
		/// <exception cref="T:System.InvalidOperationException">Notation nodes cannot be cloned. Calling this method on an <see cref="T:System.Xml.XmlNotation" /> object throws an exception.</exception>
		// Token: 0x06001410 RID: 5136 RVA: 0x00053A46 File Offset: 0x00051C46
		public override XmlNode CloneNode(bool deep)
		{
			throw new InvalidOperationException(Res.GetString("Xdom_Node_Cloning"));
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.Because <see langword="XmlNotation" /> nodes are read-only, this property always returns <see langword="true" />.</returns>
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x00053A57 File Offset: 0x00051C57
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the value of the public identifier on the notation declaration.</summary>
		/// <returns>The public identifier on the notation. If there is no public identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x00053A5A File Offset: 0x00051C5A
		public string PublicId
		{
			get
			{
				return this.publicId;
			}
		}

		/// <summary>Gets the value of the system identifier on the notation declaration.</summary>
		/// <returns>The system identifier on the notation. If there is no system identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x00053A62 File Offset: 0x00051C62
		public string SystemId
		{
			get
			{
				return this.systemId;
			}
		}

		/// <summary>Gets the markup representing this node and all its children.</summary>
		/// <returns>For <see langword="XmlNotation" /> nodes, String.Empty is returned.</returns>
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x00053A6A File Offset: 0x00051C6A
		public override string OuterXml
		{
			get
			{
				return string.Empty;
			}
		}

		/// <summary>Gets the markup representing the children of this node.</summary>
		/// <returns>For <see langword="XmlNotation" /> nodes, String.Empty is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">Attempting to set the property. </exception>
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x00053A71 File Offset: 0x00051C71
		// (set) Token: 0x06001416 RID: 5142 RVA: 0x00053A78 File Offset: 0x00051C78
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

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />. This method has no effect on <see langword="XmlNotation" /> nodes.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06001417 RID: 5143 RVA: 0x00053A89 File Offset: 0x00051C89
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. This method has no effect on <see langword="XmlNotation" /> nodes.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06001418 RID: 5144 RVA: 0x00053A8B File Offset: 0x00051C8B
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x04000583 RID: 1411
		private string publicId;

		// Token: 0x04000584 RID: 1412
		private string systemId;

		// Token: 0x04000585 RID: 1413
		private string name;
	}
}
