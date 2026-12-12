using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an item which is rendered when <see cref="T:Telerik.Web.UI.RadDataForm" />'s data source is empty
	/// </summary>
	// Token: 0x020001F8 RID: 504
	public class RadDataFormEmptyDataItem : RadDataFormItem
	{
		/// <summary>
		/// Creates new instance of RadDataFormEmptyDataItem
		/// </summary>
		// Token: 0x060011AA RID: 4522 RVA: 0x000404DF File Offset: 0x0003E6DF
		public RadDataFormEmptyDataItem(RadDataForm ownerView)
			: base(RadDataFormItemType.EmptyDataItem, ownerView)
		{
		}
	}
}
