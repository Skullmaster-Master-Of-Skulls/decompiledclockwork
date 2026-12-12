using System;

namespace System.Xml.Schema
{
	// Token: 0x0200022B RID: 555
	internal class Datatype_ID : Datatype_NCName
	{
		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x000B738D File Offset: 0x000B558D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Id;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x000B7391 File Offset: 0x000B5591
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ID;
			}
		}
	}
}
