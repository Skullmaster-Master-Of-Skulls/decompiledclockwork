using System;
using System.ComponentModel;

namespace System.Web
{
	// Token: 0x0200010B RID: 267
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class WebCategoryAttribute : CategoryAttribute
	{
		// Token: 0x0600109A RID: 4250 RVA: 0x0002E16E File Offset: 0x0002C36E
		internal WebCategoryAttribute(string category)
			: base(category)
		{
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0002E177 File Offset: 0x0002C377
		public override object TypeId
		{
			get
			{
				return typeof(CategoryAttribute);
			}
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0002E184 File Offset: 0x0002C384
		protected override string GetLocalizedString(string value)
		{
			string text = base.GetLocalizedString(value);
			if (text == null)
			{
				text = SR.GetString("Category_" + value);
			}
			return text;
		}
	}
}
