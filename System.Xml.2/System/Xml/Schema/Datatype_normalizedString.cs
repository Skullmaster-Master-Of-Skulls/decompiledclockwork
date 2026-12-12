using System;

namespace System.Xml.Schema
{
	// Token: 0x02000223 RID: 547
	internal class Datatype_normalizedString : Datatype_string
	{
		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x000B72DC File Offset: 0x000B54DC
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NormalizedString;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x000B72E0 File Offset: 0x000B54E0
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Replace;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06002207 RID: 8711 RVA: 0x000B72E3 File Offset: 0x000B54E3
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}
	}
}
