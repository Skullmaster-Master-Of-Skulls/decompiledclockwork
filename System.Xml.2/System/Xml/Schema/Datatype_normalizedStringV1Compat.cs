using System;

namespace System.Xml.Schema
{
	// Token: 0x02000224 RID: 548
	internal class Datatype_normalizedStringV1Compat : Datatype_string
	{
		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x000B72EE File Offset: 0x000B54EE
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NormalizedString;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600220A RID: 8714 RVA: 0x000B72F2 File Offset: 0x000B54F2
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}
	}
}
