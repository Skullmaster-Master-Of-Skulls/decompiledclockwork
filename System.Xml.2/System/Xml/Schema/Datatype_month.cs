using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021E RID: 542
	internal class Datatype_month : Datatype_dateTimeBase
	{
		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000B6F8A File Offset: 0x000B518A
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonth;
			}
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x000B6F8E File Offset: 0x000B518E
		internal Datatype_month()
			: base(XsdDateTimeFlags.GMonth)
		{
		}
	}
}
