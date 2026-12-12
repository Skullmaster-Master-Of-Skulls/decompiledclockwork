using System;
using System.ComponentModel;

namespace System.Configuration
{
	// Token: 0x020000A6 RID: 166
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x0600069B RID: 1691 RVA: 0x0001F3FA File Offset: 0x0001D5FA
		public SRDescriptionAttribute(string description)
			: base(description)
		{
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0001F403 File Offset: 0x0001D603
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = SR.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x0400037B RID: 891
		private bool replaced;
	}
}
