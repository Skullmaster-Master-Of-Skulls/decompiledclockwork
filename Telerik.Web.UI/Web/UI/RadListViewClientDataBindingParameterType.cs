using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumerates the different formats parameters sent to data services can take.
	/// </summary>
	// Token: 0x02000BBF RID: 3007
	public enum RadListViewClientDataBindingParameterType
	{
		/// <summary>
		/// Parameter will be converted to a JSON list
		/// </summary>
		// Token: 0x04001F39 RID: 7993
		List,
		/// <summary>
		/// Parameter will be converted to an SQL-style string
		/// </summary>
		// Token: 0x04001F3A RID: 7994
		Sql,
		/// <summary>
		/// Parameter will be converted to Dynamic LINQ-style string
		/// </summary>
		// Token: 0x04001F3B RID: 7995
		Linq,
		/// <summary>
		/// Parameter will be converted to OData-style string
		/// </summary>
		// Token: 0x04001F3C RID: 7996
		OData
	}
}
