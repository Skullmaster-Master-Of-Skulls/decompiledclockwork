using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Exposes the common properties of data-bound-controls that display multiple rows. </summary>
	// Token: 0x0200043E RID: 1086
	public interface IDataBoundListControl : IDataBoundControl
	{
		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.DataKey" /> objects that represent the data key value of each row in a data-bound control.</summary>
		/// <returns>A collection of data-key objects that contains the data-key value of each row in a data-bound control.</returns>
		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06003487 RID: 13447
		DataKeyArray DataKeys { get; }

		/// <summary>Gets the object that contains the data-key value for the selected row in a data-bound control.</summary>
		/// <returns>The object that contains the data-key value for the selected row in a data-bound control.</returns>
		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06003488 RID: 13448
		DataKey SelectedDataKey { get; }

		/// <summary>Gets or sets the index of the selected row in a data-bound control.</summary>
		/// <returns>The index of the selected row in a data-bound control.</returns>
		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06003489 RID: 13449
		// (set) Token: 0x0600348A RID: 13450
		int SelectedIndex { get; set; }

		/// <summary>Gets or sets the names of the data fields whose values are appended to the <see cref="P:System.Web.UI.Control.ClientID" /> property value to uniquely identify each instance of a data-bound control.</summary>
		/// <returns>An array of data field names.</returns>
		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x0600348B RID: 13451
		// (set) Token: 0x0600348C RID: 13452
		string[] ClientIDRowSuffix { get; set; }

		/// <summary>Gets or sets a value that indicates whether the selection of a row is based on index or on data-key values.</summary>
		/// <returns>
		///     <see langword="true" /> if the row selection is based on data-key values; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x0600348D RID: 13453
		// (set) Token: 0x0600348E RID: 13454
		bool EnablePersistedSelection { get; set; }
	}
}
