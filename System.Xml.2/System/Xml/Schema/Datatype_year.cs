using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021B RID: 539
	internal class Datatype_year : Datatype_dateTimeBase
	{
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x000B6F60 File Offset: 0x000B5160
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYear;
			}
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x000B6F64 File Offset: 0x000B5164
		internal Datatype_year()
			: base(XsdDateTimeFlags.GYear)
		{
		}
	}
}
