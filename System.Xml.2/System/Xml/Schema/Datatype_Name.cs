using System;

namespace System.Xml.Schema
{
	// Token: 0x02000229 RID: 553
	internal class Datatype_Name : Datatype_token
	{
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x000B7333 File Offset: 0x000B5533
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Name;
			}
		}
	}
}
