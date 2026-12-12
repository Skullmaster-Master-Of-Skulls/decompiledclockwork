using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000158 RID: 344
	internal class SpecialMapping : TypeMapping
	{
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x00068341 File Offset: 0x00066541
		// (set) Token: 0x060017DE RID: 6110 RVA: 0x00068349 File Offset: 0x00066549
		internal bool NamedAny
		{
			get
			{
				return this.namedAny;
			}
			set
			{
				this.namedAny = value;
			}
		}

		// Token: 0x04000B08 RID: 2824
		private bool namedAny;
	}
}
