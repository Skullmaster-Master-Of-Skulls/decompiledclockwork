using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.ObjectDataSource.Selecting" /> event of the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control.</summary>
	// Token: 0x0200048D RID: 1165
	public class ObjectDataSourceSelectingEventArgs : ObjectDataSourceMethodEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs" /> class.</summary>
		/// <param name="inputParameters">An <see cref="T:System.Collections.IDictionary" /> of <see cref="T:System.Web.UI.WebControls.Parameter" /> objects.</param>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that specifies which additional data-related operations the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> should perform on a results set, such as sorting the data or returning a specific subset of data. </param>
		/// <param name="executingSelectCount">
		///       <see langword="true" /> to indicate the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> is retrieving the number of rows of data, in addition to the data itself; otherwise, <see langword="false" />.</param>
		// Token: 0x060039AC RID: 14764 RVA: 0x000BAAAD File Offset: 0x000B8CAD
		public ObjectDataSourceSelectingEventArgs(IOrderedDictionary inputParameters, DataSourceSelectArguments arguments, bool executingSelectCount)
			: base(inputParameters)
		{
			this._arguments = arguments;
			this._executingSelectCount = executingSelectCount;
		}

		/// <summary>Provides a mechanism that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> object can use to request data-related operations when data is retrieved.</summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that specifies which additional data-related operations the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> should perform on a results set.</returns>
		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060039AD RID: 14765 RVA: 0x000BAAC4 File Offset: 0x000B8CC4
		public DataSourceSelectArguments Arguments
		{
			get
			{
				return this._arguments;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> is retrieving a row count during a data retrieval operation.</summary>
		/// <returns>
		///     <see langword="true" />, if data source paging is enabled and the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> is retrieving a row count; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x060039AE RID: 14766 RVA: 0x000BAACC File Offset: 0x000B8CCC
		public bool ExecutingSelectCount
		{
			get
			{
				return this._executingSelectCount;
			}
		}

		// Token: 0x040022B9 RID: 8889
		private DataSourceSelectArguments _arguments;

		// Token: 0x040022BA RID: 8890
		private bool _executingSelectCount;
	}
}
