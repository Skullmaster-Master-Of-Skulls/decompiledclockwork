using System;

namespace System.Xml.Schema
{
	// Token: 0x02000228 RID: 552
	internal class Datatype_NMTOKEN : Datatype_token
	{
		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x000B7324 File Offset: 0x000B5524
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NmToken;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x000B7328 File Offset: 0x000B5528
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.NMTOKEN;
			}
		}
	}
}
