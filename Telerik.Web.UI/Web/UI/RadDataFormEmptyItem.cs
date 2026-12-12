using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// <see cref="T:Telerik.Web.UI.RadDataFormItem" /> representing empty item which will be shown when no records
	/// are returned as DataSource for <see cref="T:Telerik.Web.UI.RadDataForm" />.
	/// </summary>
	// Token: 0x020001F7 RID: 503
	public class RadDataFormEmptyItem : RadDataFormItem
	{
		// Token: 0x060011A9 RID: 4521 RVA: 0x000404D5 File Offset: 0x0003E6D5
		public RadDataFormEmptyItem(RadDataForm ownerView)
			: base(RadDataFormItemType.EmptyItem, ownerView)
		{
		}
	}
}
