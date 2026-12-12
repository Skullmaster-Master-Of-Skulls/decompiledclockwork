using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies whether a <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> or <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> control retrieves data as a <see cref="T:System.Data.IDataReader" /> or <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x020004D5 RID: 1237
	public enum SqlDataSourceMode
	{
		/// <summary>Retrieves data from the underlying data storage as an <see cref="T:System.Data.IDataReader" /></summary>
		// Token: 0x040023C2 RID: 9154
		DataReader,
		/// <summary>Retrieves data from the underlying data storage into a <see cref="T:System.Data.DataSet" /> structure.</summary>
		// Token: 0x040023C3 RID: 9155
		DataSet
	}
}
