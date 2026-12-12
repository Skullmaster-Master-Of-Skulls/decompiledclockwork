using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021A RID: 538
	internal class Datatype_yearMonth : Datatype_dateTimeBase
	{
		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x000B6F53 File Offset: 0x000B5153
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYearMonth;
			}
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x000B6F57 File Offset: 0x000B5157
		internal Datatype_yearMonth()
			: base(XsdDateTimeFlags.GYearMonth)
		{
		}
	}
}
