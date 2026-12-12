using System;

namespace System.Xml.Schema
{
	// Token: 0x02000226 RID: 550
	internal class Datatype_tokenV1Compat : Datatype_normalizedStringV1Compat
	{
		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000B730C File Offset: 0x000B550C
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Token;
			}
		}
	}
}
