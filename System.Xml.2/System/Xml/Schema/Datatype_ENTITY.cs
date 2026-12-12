using System;

namespace System.Xml.Schema
{
	// Token: 0x0200022D RID: 557
	internal class Datatype_ENTITY : Datatype_NCName
	{
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000B73AB File Offset: 0x000B55AB
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Entity;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x000B73AF File Offset: 0x000B55AF
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ENTITY;
			}
		}
	}
}
