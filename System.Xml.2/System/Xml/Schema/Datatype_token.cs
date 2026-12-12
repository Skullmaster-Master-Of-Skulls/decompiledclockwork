using System;

namespace System.Xml.Schema
{
	// Token: 0x02000225 RID: 549
	internal class Datatype_token : Datatype_normalizedString
	{
		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600220C RID: 8716 RVA: 0x000B72FD File Offset: 0x000B54FD
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Token;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x000B7301 File Offset: 0x000B5501
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}
	}
}
