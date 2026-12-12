using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000151 RID: 337
	internal class EnumMapping : PrimitiveMapping
	{
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001776 RID: 6006 RVA: 0x000676CF File Offset: 0x000658CF
		// (set) Token: 0x06001777 RID: 6007 RVA: 0x000676D7 File Offset: 0x000658D7
		internal bool IsFlags
		{
			get
			{
				return this.isFlags;
			}
			set
			{
				this.isFlags = value;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001778 RID: 6008 RVA: 0x000676E0 File Offset: 0x000658E0
		// (set) Token: 0x06001779 RID: 6009 RVA: 0x000676E8 File Offset: 0x000658E8
		internal ConstantMapping[] Constants
		{
			get
			{
				return this.constants;
			}
			set
			{
				this.constants = value;
			}
		}

		// Token: 0x04000AE2 RID: 2786
		private ConstantMapping[] constants;

		// Token: 0x04000AE3 RID: 2787
		private bool isFlags;
	}
}
