using System;

namespace System.Xml.Schema
{
	// Token: 0x02000200 RID: 512
	internal class XsdSimpleValue
	{
		// Token: 0x06002110 RID: 8464 RVA: 0x000B4AA8 File Offset: 0x000B2CA8
		public XsdSimpleValue(XmlSchemaSimpleType st, object value)
		{
			this.xmlType = st;
			this.typedValue = value;
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x000B4ABE File Offset: 0x000B2CBE
		public XmlSchemaSimpleType XmlType
		{
			get
			{
				return this.xmlType;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002112 RID: 8466 RVA: 0x000B4AC6 File Offset: 0x000B2CC6
		public object TypedValue
		{
			get
			{
				return this.typedValue;
			}
		}

		// Token: 0x04000DE8 RID: 3560
		private XmlSchemaSimpleType xmlType;

		// Token: 0x04000DE9 RID: 3561
		private object typedValue;
	}
}
