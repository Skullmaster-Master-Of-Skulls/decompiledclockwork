using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an editable item
	/// </summary>
	// Token: 0x020001F4 RID: 500
	public class RadDataFormEditableItem : RadDataFormDataItem
	{
		/// <summary>
		/// Creates instance of RadDataFormEditableItem
		/// </summary>
		/// <param name="ownerDataForm"><see cref="T:Telerik.Web.UI.RadDataForm" /> instance which owns the item</param>
		/// <param name="displayIndex">index at which the item is located on the current page</param>
		// Token: 0x060011A4 RID: 4516 RVA: 0x00040498 File Offset: 0x0003E698
		public RadDataFormEditableItem(RadDataForm ownerDataForm, int displayIndex)
			: this(ownerDataForm, displayIndex, RadDataFormItemType.EditItem)
		{
			base.DisplayIndex = displayIndex;
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000404AA File Offset: 0x0003E6AA
		internal RadDataFormEditableItem(RadDataForm ownerDataForm, int displayIndex, RadDataFormItemType itemType)
			: base(ownerDataForm, displayIndex, itemType)
		{
			base.DisplayIndex = displayIndex;
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:Telerik.Web.UI.RadDataForm" /> item is in edit mode at the
		/// moment.
		/// </summary>
		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x000404BC File Offset: 0x0003E6BC
		public override bool IsInEditMode
		{
			get
			{
				return true;
			}
		}
	}
}
