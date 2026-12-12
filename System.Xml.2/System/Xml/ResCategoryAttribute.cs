using System;
using System.ComponentModel;

namespace System.Xml
{
	// Token: 0x0200012B RID: 299
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060015E9 RID: 5609 RVA: 0x00061119 File Offset: 0x0005F319
		public ResCategoryAttribute(string category)
			: base(category)
		{
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00061122 File Offset: 0x0005F322
		protected override string GetLocalizedString(string value)
		{
			return Res.GetString(value);
		}
	}
}
