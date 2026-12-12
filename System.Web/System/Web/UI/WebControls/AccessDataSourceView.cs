using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Supports the <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> control and provides an interface for data-bound controls to perform data retrieval using Structured Query Language (SQL) against a Microsoft Access database.</summary>
	// Token: 0x0200036F RID: 879
	public class AccessDataSourceView : SqlDataSourceView
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.AccessDataSourceView" /> class setting the specified <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> control as the owner of the current view.</summary>
		/// <param name="owner">The data source control with which the <see cref="T:System.Web.UI.WebControls.AccessDataSourceView" /> is associated. </param>
		/// <param name="name">A unique name for the data source view, within the scope of the data source control that owns it. </param>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" />. </param>
		// Token: 0x06002885 RID: 10373 RVA: 0x00082D7D File Offset: 0x00080F7D
		public AccessDataSourceView(AccessDataSource owner, string name, HttpContext context)
			: base(owner, name, context)
		{
			this._owner = owner;
		}

		/// <summary>Retrieves data from the underlying data storage using the SQL string in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectCommand" /> property and any parameters in the <see cref="P:System.Web.UI.WebControls.SqlDataSourceView.SelectParameters" /> collection.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that is used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> of data rows.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.AccessDataSource.DataFile" /> property is <see langword="null" /> or an empty string ("").</exception>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="arguments" /> passed to the <see cref="M:System.Web.UI.WebControls.AccessDataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method specify that the data source should perform some additional work while retrieving data to enable paging or sorting through the retrieved data, but the data source control does not support the requested capability.</exception>
		// Token: 0x06002886 RID: 10374 RVA: 0x00082D8F File Offset: 0x00080F8F
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			if (string.IsNullOrEmpty(this._owner.DataFile))
			{
				throw new InvalidOperationException(SR.GetString("AccessDataSourceView_SelectRequiresDataFile", new object[] { this._owner.ID }));
			}
			return base.ExecuteSelect(arguments);
		}

		// Token: 0x04001DFC RID: 7676
		private AccessDataSource _owner;
	}
}
