using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x02000114 RID: 276
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x0600113F RID: 4415 RVA: 0x0002E16E File Offset: 0x0002C36E
		public SRCategoryAttribute(string category)
			: base(category)
		{
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00030582 File Offset: 0x0002E782
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
