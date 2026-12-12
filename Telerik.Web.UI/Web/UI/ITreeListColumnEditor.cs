using System;
using System.Collections;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the common interface of a column editor in <see cref="T:Telerik.Web.UI.RadTreeList" />.
	/// </summary>
	// Token: 0x02000959 RID: 2393
	public interface ITreeListColumnEditor
	{
		/// <summary>
		/// Initialize controls and add to the provided container control for the specified <see cref="T:Telerik.Web.UI.TreeListEditableItem" />.
		/// </summary>
		// Token: 0x06005B1E RID: 23326
		void Initialize(TreeListEditableItem editItem, Control container);

		/// <summary>
		/// Set the specified edit values to the controls in this editor.
		/// </summary>
		// Token: 0x06005B1F RID: 23327
		void SetValues(IEnumerable values);

		/// <summary>
		/// Get the collection of edited values from this editor.
		/// </summary>
		// Token: 0x06005B20 RID: 23328
		IEnumerable GetValues();
	}
}
