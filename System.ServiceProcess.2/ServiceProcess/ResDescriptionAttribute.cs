using System;
using System.ComponentModel;

namespace System.ServiceProcess
{
	// Token: 0x02000020 RID: 32
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060000ED RID: 237 RVA: 0x000058C5 File Offset: 0x00003AC5
		public ResDescriptionAttribute(string description)
			: base(description)
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00006076 File Offset: 0x00004276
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

		// Token: 0x040001C0 RID: 448
		private bool replaced;
	}
}
