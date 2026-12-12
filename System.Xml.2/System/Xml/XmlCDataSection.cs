using System;
using System.Xml.XPath;

namespace System.Xml
{
	/// <summary>Represents a CDATA section.</summary>
	// Token: 0x020000FC RID: 252
	public class XmlCDataSection : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlCDataSection" /> class.</summary>
		/// <param name="data">
		///       <see cref="T:System.String" /> that contains character data.</param>
		/// <param name="doc">
		///       <see cref="T:System.Xml.XmlDocument" /> object.</param>
		// Token: 0x06001173 RID: 4467 RVA: 0x00049996 File Offset: 0x00047B96
		protected internal XmlCDataSection(string data, XmlDocument doc)
			: base(data, doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For CDATA nodes, the name is <see langword="#cdata-section" />.</returns>
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001174 RID: 4468 RVA: 0x000499A0 File Offset: 0x00047BA0
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strCDataSectionName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For CDATA nodes, the local name is <see langword="#cdata-section" />.</returns>
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x000499AD File Offset: 0x00047BAD
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strCDataSectionName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>The node type. For CDATA nodes, the value is XmlNodeType.CDATA.</returns>
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001176 RID: 4470 RVA: 0x000499BA File Offset: 0x00047BBA
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.CDATA;
			}
		}

		/// <summary>Gets the parent of this node (for nodes that can have parents).</summary>
		/// <returns>The <see langword="XmlNode" /> that is the parent of the current node. If a node has just been created and not yet added to the tree, or if it has been removed from the tree, the parent is <see langword="null" />. For all other nodes, the value returned depends on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node. The following table describes the possible return values for the <see langword="ParentNode" /> property.</returns>
		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x000499C0 File Offset: 0x00047BC0
		public override XmlNode ParentNode
		{
			get
			{
				XmlNodeType nodeType = this.parentNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.Document)
					{
						return null;
					}
					if (nodeType - XmlNodeType.Whitespace > 1)
					{
						return this.parentNode;
					}
				}
				XmlNode xmlNode = this.parentNode.parentNode;
				while (xmlNode.IsText)
				{
					xmlNode = xmlNode.parentNode;
				}
				return xmlNode;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. Because CDATA nodes do not have children, regardless of the parameter setting, the cloned node will always include the data content. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x06001178 RID: 4472 RVA: 0x00049A14 File Offset: 0x00047C14
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateCDataSection(this.Data);
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06001179 RID: 4473 RVA: 0x00049A27 File Offset: 0x00047C27
		public override void WriteTo(XmlWriter w)
		{
			w.WriteCData(this.Data);
		}

		/// <summary>Saves the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x0600117A RID: 4474 RVA: 0x00049A35 File Offset: 0x00047C35
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x00049A37 File Offset: 0x00047C37
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Text;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x00049A3A File Offset: 0x00047C3A
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the text node that immediately precedes this node.</summary>
		/// <returns>Returns <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x00049A3D File Offset: 0x00047C3D
		public override XmlNode PreviousText
		{
			get
			{
				if (this.parentNode.IsText)
				{
					return this.parentNode;
				}
				return null;
			}
		}
	}
}
