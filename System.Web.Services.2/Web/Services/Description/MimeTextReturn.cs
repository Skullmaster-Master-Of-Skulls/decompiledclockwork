using System;

namespace System.Web.Services.Description
{
	// Token: 0x02000047 RID: 71
	internal class MimeTextReturn : MimeReturn
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00007319 File Offset: 0x00005519
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00007321 File Offset: 0x00005521
		internal MimeTextBinding TextBinding
		{
			get
			{
				return this.textBinding;
			}
			set
			{
				this.textBinding = value;
			}
		}

		// Token: 0x04000272 RID: 626
		private MimeTextBinding textBinding;
	}
}
