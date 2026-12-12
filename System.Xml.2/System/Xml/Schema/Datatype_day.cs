using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021D RID: 541
	internal class Datatype_day : Datatype_dateTimeBase
	{
		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000B6F7C File Offset: 0x000B517C
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GDay;
			}
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x000B6F80 File Offset: 0x000B5180
		internal Datatype_day()
			: base(XsdDateTimeFlags.GDay)
		{
		}
	}
}
