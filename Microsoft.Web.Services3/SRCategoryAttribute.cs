using System;
using System.ComponentModel;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000005 RID: 5
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class SRCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002111 File Offset: 0x00001111
		public SRCategoryAttribute(string category)
			: base(category)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000211A File Offset: 0x0000111A
		protected override string GetLocalizedString(string value)
		{
			return SR.GetString(value);
		}
	}
}
