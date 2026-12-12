using System;
using System.ComponentModel;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000004 RID: 4
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020E0 File Offset: 0x000010E0
		public SRDescriptionAttribute(string description)
			: base(description)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020E9 File Offset: 0x000010E9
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

		// Token: 0x04000022 RID: 34
		private bool replaced;
	}
}
