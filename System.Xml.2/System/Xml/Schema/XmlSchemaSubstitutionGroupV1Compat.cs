using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020002B4 RID: 692
	internal class XmlSchemaSubstitutionGroupV1Compat : XmlSchemaSubstitutionGroup
	{
		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x000D212B File Offset: 0x000D032B
		[XmlIgnore]
		internal XmlSchemaChoice Choice
		{
			get
			{
				return this.choice;
			}
		}

		// Token: 0x0400115B RID: 4443
		private XmlSchemaChoice choice = new XmlSchemaChoice();
	}
}
