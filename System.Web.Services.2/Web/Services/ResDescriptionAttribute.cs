using System;
using System.ComponentModel;

namespace System.Web.Services
{
	// Token: 0x02000012 RID: 18
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00002B2E File Offset: 0x00000D2E
		public ResDescriptionAttribute(string description)
			: base(description)
		{
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002B5F File Offset: 0x00000D5F
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = Res.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04000058 RID: 88
		private bool replaced;
	}
}
