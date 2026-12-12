using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021C RID: 540
	internal class Datatype_monthDay : Datatype_dateTimeBase
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000B6F6E File Offset: 0x000B516E
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonthDay;
			}
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x000B6F72 File Offset: 0x000B5172
		internal Datatype_monthDay()
			: base(XsdDateTimeFlags.GMonthDay)
		{
		}
	}
}
