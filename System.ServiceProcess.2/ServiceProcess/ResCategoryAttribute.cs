using System;
using System.ComponentModel;

namespace System.ServiceProcess
{
	// Token: 0x02000021 RID: 33
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060000EF RID: 239 RVA: 0x0000609E File Offset: 0x0000429E
		public ResCategoryAttribute(string category)
			: base(category)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000060A7 File Offset: 0x000042A7
		protected override string GetLocalizedString(string value)
		{
			return Res.GetString(value);
		}
	}
}
