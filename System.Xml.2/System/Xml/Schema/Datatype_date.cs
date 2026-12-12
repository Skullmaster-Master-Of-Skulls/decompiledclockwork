using System;

namespace System.Xml.Schema
{
	// Token: 0x02000219 RID: 537
	internal class Datatype_date : Datatype_dateTimeBase
	{
		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x000B6F46 File Offset: 0x000B5146
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Date;
			}
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x000B6F4A File Offset: 0x000B514A
		internal Datatype_date()
			: base(XsdDateTimeFlags.Date)
		{
		}
	}
}
