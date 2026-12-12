using System;
using System.Data.Common;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.SqlDataSource.Selecting" /> event of the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
	// Token: 0x020004D6 RID: 1238
	public class SqlDataSourceSelectingEventArgs : SqlDataSourceCommandEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceSelectingEventArgs" /> class, using the specified <see cref="T:System.Data.Common.DbCommand" /> object and any <see cref="T:System.Web.UI.DataSourceSelectArguments" /> passed to the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> method.</summary>
		/// <param name="command">An <see cref="T:System.Data.Common.DbCommand" /> object that represents the cancelable <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> query.</param>
		/// <param name="arguments">The <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object passed to the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> method.</param>
		// Token: 0x06003D8D RID: 15757 RVA: 0x000C61A2 File Offset: 0x000C43A2
		public SqlDataSourceSelectingEventArgs(DbCommand command, DataSourceSelectArguments arguments)
			: base(command)
		{
			this._arguments = arguments;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object passed to the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> method.</summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object, or <see langword="null" /> if no <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object is specified during <see cref="T:System.Web.UI.WebControls.SqlDataSourceSelectingEventArgs" /> creation.</returns>
		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06003D8E RID: 15758 RVA: 0x000C61B2 File Offset: 0x000C43B2
		public DataSourceSelectArguments Arguments
		{
			get
			{
				return this._arguments;
			}
		}

		// Token: 0x040023C4 RID: 9156
		private DataSourceSelectArguments _arguments;
	}
}
