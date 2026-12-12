using System;

namespace System.Xml
{
	/// <summary>Gets the node immediately preceding or following this node.</summary>
	// Token: 0x02000110 RID: 272
	public abstract class XmlLinkedNode : XmlNode
	{
		// Token: 0x060012FA RID: 4858 RVA: 0x0004E607 File Offset: 0x0004C807
		internal XmlLinkedNode()
		{
			this.next = null;
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0004E616 File Offset: 0x0004C816
		internal XmlLinkedNode(XmlDocument doc)
			: base(doc)
		{
			this.next = null;
		}

		/// <summary>Gets the node immediately preceding this node.</summary>
		/// <returns>The preceding <see cref="T:System.Xml.XmlNode" /> or <see langword="null" /> if one does not exist.</returns>
		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x0004E628 File Offset: 0x0004C828
		public override XmlNode PreviousSibling
		{
			get
			{
				XmlNode parentNode = this.ParentNode;
				if (parentNode != null)
				{
					XmlNode xmlNode;
					XmlNode nextSibling;
					for (xmlNode = parentNode.FirstChild; xmlNode != null; xmlNode = nextSibling)
					{
						nextSibling = xmlNode.NextSibling;
						if (nextSibling == this)
						{
							break;
						}
					}
					return xmlNode;
				}
				return null;
			}
		}

		/// <summary>Gets the node immediately following this node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> immediately following this node or <see langword="null" /> if one does not exist.</returns>
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x0004E65C File Offset: 0x0004C85C
		public override XmlNode NextSibling
		{
			get
			{
				XmlNode parentNode = this.ParentNode;
				if (parentNode != null && this.next != parentNode.FirstChild)
				{
					return this.next;
				}
				return null;
			}
		}

		// Token: 0x0400054A RID: 1354
		internal XmlLinkedNode next;
	}
}
