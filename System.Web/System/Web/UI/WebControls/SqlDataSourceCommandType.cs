using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Describes the type of SQL command used by the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> and <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> controls when performing a database operation.</summary>
	// Token: 0x020004D2 RID: 1234
	public enum SqlDataSourceCommandType
	{
		/// <summary>The text contained in a corresponding text property is a SQL query or command.</summary>
		// Token: 0x040023BE RID: 9150
		Text,
		/// <summary>The text contained in a corresponding text property is the name of a stored procedure.</summary>
		// Token: 0x040023BF RID: 9151
		StoredProcedure
	}
}
