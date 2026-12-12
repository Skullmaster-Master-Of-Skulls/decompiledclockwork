using System;
using System.Collections;

namespace System.Web.Mvc
{
	/// <summary>Represents a list that lets users select one item.</summary>
	// Token: 0x020001E9 RID: 489
	public class SelectList : MultiSelectList
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.SelectList" /> class by using the specified items for the list.</summary>
		/// <param name="items">The items.</param>
		// Token: 0x06000EB3 RID: 3763 RVA: 0x00026E11 File Offset: 0x00025011
		public SelectList(IEnumerable items)
			: this(items, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.SelectList" /> class by using the specified items for the list and a selected value.</summary>
		/// <param name="items">The items.</param>
		/// <param name="selectedValue">The selected value.</param>
		// Token: 0x06000EB4 RID: 3764 RVA: 0x00026E1B File Offset: 0x0002501B
		public SelectList(IEnumerable items, object selectedValue)
			: this(items, null, null, selectedValue)
		{
		}

		/// <summary>Initializes a new instance of the SelectList class by using the specified items for the list, the selected value, and the disabled values.</summary>
		/// <param name="items">The items used to build each <see cref="T:System.Web.Mvc.SelectListItem" /> of the list.</param>
		/// <param name="selectedValue">The selected value. Used to match the Selected property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="disabledValues">The disabled values. Used to match the Disabled property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		// Token: 0x06000EB5 RID: 3765 RVA: 0x00026E27 File Offset: 0x00025027
		public SelectList(IEnumerable items, object selectedValue, IEnumerable disabledValues)
			: this(items, null, null, selectedValue, disabledValues)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.SelectList" /> class by using the specified items for the list, the data value field, and the data text field.</summary>
		/// <param name="items">The items.</param>
		/// <param name="dataValueField">The data value field.</param>
		/// <param name="dataTextField">The data text field.</param>
		// Token: 0x06000EB6 RID: 3766 RVA: 0x00026E34 File Offset: 0x00025034
		public SelectList(IEnumerable items, string dataValueField, string dataTextField)
			: this(items, dataValueField, dataTextField, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.SelectList" /> class by using the specified items for the list, the data value field, the data text field, and a selected value.</summary>
		/// <param name="items">The items.</param>
		/// <param name="dataValueField">The data value field.</param>
		/// <param name="dataTextField">The data text field.</param>
		/// <param name="selectedValue">The selected value.</param>
		// Token: 0x06000EB7 RID: 3767 RVA: 0x00026E40 File Offset: 0x00025040
		public SelectList(IEnumerable items, string dataValueField, string dataTextField, object selectedValue)
			: base(items, dataValueField, dataTextField, SelectList.ToEnumerable(selectedValue))
		{
			this.SelectedValue = selectedValue;
		}

		/// <summary>Initializes a new instance of the SelectList class by using the specified items for the list, the data value field, the data text field, the data group field, and the selected value.</summary>
		/// <param name="items">The items used to build each <see cref="T:System.Web.Mvc.SelectListItem" /> of the list.</param>
		/// <param name="dataValueField">The data value field. Used to match the Value property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="dataTextField">The data text field. Used to match the Text property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="dataGroupField">The data group field. Used to match the Group property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="selectedValue">The selected value. Used to match the Selected property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		// Token: 0x06000EB8 RID: 3768 RVA: 0x00026E5A File Offset: 0x0002505A
		public SelectList(IEnumerable items, string dataValueField, string dataTextField, string dataGroupField, object selectedValue)
			: base(items, dataValueField, dataTextField, dataGroupField, SelectList.ToEnumerable(selectedValue))
		{
			this.SelectedValue = selectedValue;
		}

		/// <summary>Initializes a new instance of the SelectList class by using the specified items for the list, the data value field, the data text field, the selected value, and the disabled values.</summary>
		/// <param name="items">The items used to build each <see cref="T:System.Web.Mvc.SelectListItem" /> of the list.</param>
		/// <param name="dataValueField">The data value field. Used to match the Value property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="dataTextField">The data text field. Used to match the Text property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="selectedValue">The selected value. Used to match the Selected property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="disabledValues">The disabled values. Used to match the Disabled property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		// Token: 0x06000EB9 RID: 3769 RVA: 0x00026E76 File Offset: 0x00025076
		public SelectList(IEnumerable items, string dataValueField, string dataTextField, object selectedValue, IEnumerable disabledValues)
			: base(items, dataValueField, dataTextField, SelectList.ToEnumerable(selectedValue), disabledValues)
		{
			this.SelectedValue = selectedValue;
		}

		/// <summary>Initializes a new instance of the SelectList class by using the specified items for the list, the data value field, the data text field, the data group field, the selected value, and the disabled values.</summary>
		/// <param name="items">The items used to build each <see cref="T:System.Web.Mvc.SelectListItem" /> of the list.</param>
		/// <param name="dataValueField">The data value field. Used to match the Value property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="dataTextField">The data text field. Used to match the Text property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="dataGroupField">The data group field. Used to match the Group property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="selectedValue">The selected value. Used to match the Selected property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="disabledValues">The disabled values. Used to match the Disabled property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		// Token: 0x06000EBA RID: 3770 RVA: 0x00026E92 File Offset: 0x00025092
		public SelectList(IEnumerable items, string dataValueField, string dataTextField, string dataGroupField, object selectedValue, IEnumerable disabledValues)
			: base(items, dataValueField, dataTextField, dataGroupField, SelectList.ToEnumerable(selectedValue), disabledValues)
		{
			this.SelectedValue = selectedValue;
		}

		/// <summary>Initializes a new instance of the SelectList class by using the specified items for the list, the data value field, the data text field, the data group field. the selected value, the disabled values, and the disabled groups.</summary>
		/// <param name="items">The items used to build each <see cref="T:System.Web.Mvc.SelectListItem" /> of the list.</param>
		/// <param name="dataValueField">The data value field. Used to match the Value property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="dataTextField">The data text field. Used to match the Text property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="dataGroupField">The data group field. Used to match the Group property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="selectedValue">The selected value. Used to match the Selected property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="disabledValues">The disabled values. Used to match the Disabled property of the corresponding <see cref="T:System.Web.Mvc.SelectListItem" />.</param>
		/// <param name="disabledGroups">The disabled groups. Used to match the Disabled property of the corresponding <see cref="T:System.Web.Mvc.SelectListGroup" />.</param>
		// Token: 0x06000EBB RID: 3771 RVA: 0x00026EB0 File Offset: 0x000250B0
		public SelectList(IEnumerable items, string dataValueField, string dataTextField, string dataGroupField, object selectedValue, IEnumerable disabledValues, IEnumerable disabledGroups)
			: base(items, dataValueField, dataTextField, dataGroupField, SelectList.ToEnumerable(selectedValue), disabledValues, disabledGroups)
		{
			this.SelectedValue = selectedValue;
		}

		/// <summary>Gets the list value that was selected by the user.</summary>
		/// <returns>The selected value.</returns>
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00026ED0 File Offset: 0x000250D0
		// (set) Token: 0x06000EBD RID: 3773 RVA: 0x00026ED8 File Offset: 0x000250D8
		public object SelectedValue { get; private set; }

		// Token: 0x06000EBE RID: 3774 RVA: 0x00026EE4 File Offset: 0x000250E4
		private static IEnumerable ToEnumerable(object selectedValue)
		{
			if (selectedValue == null)
			{
				return null;
			}
			return new object[] { selectedValue };
		}
	}
}
