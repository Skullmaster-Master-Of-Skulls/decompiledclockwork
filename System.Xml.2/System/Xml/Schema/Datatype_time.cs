using System;

namespace System.Xml.Schema
{
	// Token: 0x02000218 RID: 536
	internal class Datatype_time : Datatype_dateTimeBase
	{
		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x000B6F39 File Offset: 0x000B5139
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Time;
			}
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x000B6F3D File Offset: 0x000B513D
		internal Datatype_time()
			: base(XsdDateTimeFlags.Time)
		{
		}
	}
}
