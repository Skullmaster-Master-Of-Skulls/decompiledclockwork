using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200014E RID: 334
	internal class PrimitiveMapping : TypeMapping
	{
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x000675E6 File Offset: 0x000657E6
		// (set) Token: 0x06001768 RID: 5992 RVA: 0x000675EE File Offset: 0x000657EE
		internal override bool IsList
		{
			get
			{
				return this.isList;
			}
			set
			{
				this.isList = value;
			}
		}

		// Token: 0x04000ADC RID: 2780
		private bool isList;
	}
}
