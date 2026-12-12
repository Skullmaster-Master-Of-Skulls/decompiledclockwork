using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200014F RID: 335
	internal class NullableMapping : TypeMapping
	{
		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x0600176A RID: 5994 RVA: 0x000675FF File Offset: 0x000657FF
		// (set) Token: 0x0600176B RID: 5995 RVA: 0x00067607 File Offset: 0x00065807
		internal TypeMapping BaseMapping
		{
			get
			{
				return this.baseMapping;
			}
			set
			{
				this.baseMapping = value;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x0600176C RID: 5996 RVA: 0x00067610 File Offset: 0x00065810
		internal override string DefaultElementName
		{
			get
			{
				return this.BaseMapping.DefaultElementName;
			}
		}

		// Token: 0x04000ADD RID: 2781
		private TypeMapping baseMapping;
	}
}
