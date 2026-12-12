using System;
using System.ComponentModel;

namespace System.Web.Services
{
	// Token: 0x02000013 RID: 19
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00002B87 File Offset: 0x00000D87
		public ResCategoryAttribute(string category)
			: base(category)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002B90 File Offset: 0x00000D90
		protected override string GetLocalizedString(string value)
		{
			return Res.GetString(value);
		}
	}
}
