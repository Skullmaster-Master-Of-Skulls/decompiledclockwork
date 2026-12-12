using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadAutoCompleteBox.DataSourceSelect" /> event of the <see cref="T:Telerik.Web.UI.RadAutoCompleteBox" /> control.
	/// </summary>
	// Token: 0x02000190 RID: 400
	public class AutoCompleteBoxDataSourceSelectEventArgs : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.AutoCompleteBoxDataSourceSelectEventArgs" /> class.
		/// </summary>
		/// <param name="dataSource">The data source of the <see cref="T:Telerik.Web.UI.RadAutoCompleteBox" /> control.</param>
		/// <param name="filterString">The text value of the <see cref="T:Telerik.Web.UI.RadAutoCompleteBox" /> control.</param>
		// Token: 0x06000DAB RID: 3499 RVA: 0x00034072 File Offset: 0x00032272
		public AutoCompleteBoxDataSourceSelectEventArgs(IDataSource dataSource, string filterString)
		{
			this._dataSource = dataSource;
			this._filterString = filterString;
		}

		/// <summary>
		/// Gets the DataSource of the  <see cref="T:Telerik.Web.UI.RadAutoCompleteBox" /> control when the event is raised.
		/// </summary>
		/// <value>The DataSource of the <see cref="T:Telerik.Web.UI.RadAutoCompleteBox" /> control when the event is raised.</value>
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00034088 File Offset: 0x00032288
		public IDataSource DataSource
		{
			get
			{
				return this._dataSource;
			}
		}

		/// <summary>
		/// Gets the text value of the <see cref="T:Telerik.Web.UI.RadAutoCompleteBox" /> control when the event is raised.
		/// </summary>
		/// <value>The text value of the <see cref="T:Telerik.Web.UI.RadAutoCompleteBox" /> control when the event is raised.</value>
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00034090 File Offset: 0x00032290
		public string FilterString
		{
			get
			{
				return this._filterString;
			}
		}

		// Token: 0x040003EE RID: 1006
		private IDataSource _dataSource;

		// Token: 0x040003EF RID: 1007
		private string _filterString;
	}
}
