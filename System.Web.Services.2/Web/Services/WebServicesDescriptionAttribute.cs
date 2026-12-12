using System;
using System.ComponentModel;

namespace System.Web.Services
{
	// Token: 0x02000010 RID: 16
	[AttributeUsage(AttributeTargets.All)]
	internal class WebServicesDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00002B2E File Offset: 0x00000D2E
		internal WebServicesDescriptionAttribute(string description)
			: base(description)
		{
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002B37 File Offset: 0x00000D37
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

		// Token: 0x04000054 RID: 84
		private bool replaced;
	}
}
