using System;

namespace System.Xml.Schema
{
	// Token: 0x0200022C RID: 556
	internal class Datatype_IDREF : Datatype_NCName
	{
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x000B739C File Offset: 0x000B559C
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Idref;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x000B73A0 File Offset: 0x000B55A0
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.IDREF;
			}
		}
	}
}
