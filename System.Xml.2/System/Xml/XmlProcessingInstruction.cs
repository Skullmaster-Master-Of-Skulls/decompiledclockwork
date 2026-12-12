using System;
using System.Xml.XPath;

namespace System.Xml
{
	/// <summary>Represents a processing instruction, which XML defines to keep processor-specific information in the text of the document.</summary>
	// Token: 0x0200011C RID: 284
	public class XmlProcessingInstruction : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlProcessingInstruction" /> class.</summary>
		/// <param name="target">The target of the processing instruction; see the <see cref="P:System.Xml.XmlProcessingInstruction.Target" /> property.</param>
		/// <param name="data">The content of the instruction; see the <see cref="P:System.Xml.XmlProcessingInstruction.Data" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06001419 RID: 5145 RVA: 0x00053A8D File Offset: 0x00051C8D
		protected internal XmlProcessingInstruction(string target, string data, XmlDocument doc)
			: base(doc)
		{
			this.target = target;
			this.data = data;
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For processing instruction nodes, this property returns the target of the processing instruction.</returns>
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x00053AA4 File Offset: 0x00051CA4
		public override string Name
		{
			get
			{
				if (this.target != null)
				{
					return this.target;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For processing instruction nodes, this property returns the target of the processing instruction.</returns>
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x0600141B RID: 5147 RVA: 0x00053ABA File Offset: 0x00051CBA
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The entire content of the processing instruction, excluding the target.</returns>
		/// <exception cref="T:System.ArgumentException">Node is read-only. </exception>
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x00053AC2 File Offset: 0x00051CC2
		// (set) Token: 0x0600141D RID: 5149 RVA: 0x00053ACA File Offset: 0x00051CCA
		public override string Value
		{
			get
			{
				return this.data;
			}
			set
			{
				this.Data = value;
			}
		}

		/// <summary>Gets the target of the processing instruction.</summary>
		/// <returns>The target of the processing instruction.</returns>
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x00053AD3 File Offset: 0x00051CD3
		public string Target
		{
			get
			{
				return this.target;
			}
		}

		/// <summary>Gets or sets the content of the processing instruction, excluding the target.</summary>
		/// <returns>The content of the processing instruction, excluding the target.</returns>
		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x00053ADB File Offset: 0x00051CDB
		// (set) Token: 0x06001420 RID: 5152 RVA: 0x00053AE4 File Offset: 0x00051CE4
		public string Data
		{
			get
			{
				return this.data;
			}
			set
			{
				XmlNode parentNode = this.ParentNode;
				XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this.data, value, XmlNodeChangedAction.Change);
				if (eventArgs != null)
				{
					this.BeforeEvent(eventArgs);
				}
				this.data = value;
				if (eventArgs != null)
				{
					this.AfterEvent(eventArgs);
				}
			}
		}

		/// <summary>Gets or sets the concatenated values of the node and all its children.</summary>
		/// <returns>The concatenated values of the node and all its children.</returns>
		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001421 RID: 5153 RVA: 0x00053B25 File Offset: 0x00051D25
		// (set) Token: 0x06001422 RID: 5154 RVA: 0x00053B2D File Offset: 0x00051D2D
		public override string InnerText
		{
			get
			{
				return this.data;
			}
			set
			{
				this.Data = value;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For <see langword="XmlProcessingInstruction" /> nodes, this value is XmlNodeType.ProcessingInstruction.</returns>
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001423 RID: 5155 RVA: 0x00053B36 File Offset: 0x00051D36
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.ProcessingInstruction;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. </param>
		/// <returns>The duplicate node.</returns>
		// Token: 0x06001424 RID: 5156 RVA: 0x00053B39 File Offset: 0x00051D39
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateProcessingInstruction(this.target, this.data);
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06001425 RID: 5157 RVA: 0x00053B52 File Offset: 0x00051D52
		public override void WriteTo(XmlWriter w)
		{
			w.WriteProcessingInstruction(this.target, this.data);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. Because ProcessingInstruction nodes do not have children, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06001426 RID: 5158 RVA: 0x00053B66 File Offset: 0x00051D66
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x00053B68 File Offset: 0x00051D68
		internal override string XPLocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x00053B70 File Offset: 0x00051D70
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.ProcessingInstruction;
			}
		}

		// Token: 0x04000586 RID: 1414
		private string target;

		// Token: 0x04000587 RID: 1415
		private string data;
	}
}
