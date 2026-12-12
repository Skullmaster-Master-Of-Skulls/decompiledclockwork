using System;
using System.ComponentModel;

namespace System.Configuration
{
	// Token: 0x020000A7 RID: 167
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x0001F42B File Offset: 0x0001D62B
		public SRCategoryAttribute(string category)
			: base(category)
		{
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001F434 File Offset: 0x0001D634
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
