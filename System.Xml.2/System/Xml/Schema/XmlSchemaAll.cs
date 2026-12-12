using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="all" /> element (compositor).</summary>
	// Token: 0x0200026B RID: 619
	public class XmlSchemaAll : XmlSchemaGroupBase
	{
		/// <summary>Gets the collection of <see langword="XmlSchemaElement" /> elements contained within the <see langword="all" /> compositor.</summary>
		/// <returns>The collection of elements contained in <see langword="XmlSchemaAll" />.</returns>
		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002563 RID: 9571 RVA: 0x000CCBC4 File Offset: 0x000CADC4
		[XmlElement("element", typeof(XmlSchemaElement))]
		public override XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06002564 RID: 9572 RVA: 0x000CCBCC File Offset: 0x000CADCC
		internal override bool IsEmpty
		{
			get
			{
				return base.IsEmpty || this.items.Count == 0;
			}
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000CCBE6 File Offset: 0x000CADE6
		internal override void SetItems(XmlSchemaObjectCollection newItems)
		{
			this.items = newItems;
		}

		// Token: 0x04001065 RID: 4197
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();
	}
}
