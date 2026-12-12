using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200014C RID: 332
	internal abstract class Mapping
	{
		// Token: 0x06001750 RID: 5968 RVA: 0x000674E9 File Offset: 0x000656E9
		internal Mapping()
		{
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x000674F1 File Offset: 0x000656F1
		protected Mapping(Mapping mapping)
		{
			this.isSoap = mapping.isSoap;
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001752 RID: 5970 RVA: 0x00067505 File Offset: 0x00065705
		// (set) Token: 0x06001753 RID: 5971 RVA: 0x0006750D File Offset: 0x0006570D
		internal bool IsSoap
		{
			get
			{
				return this.isSoap;
			}
			set
			{
				this.isSoap = value;
			}
		}

		// Token: 0x04000AD4 RID: 2772
		private bool isSoap;
	}
}
