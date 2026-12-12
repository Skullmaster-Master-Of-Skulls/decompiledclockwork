using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumerates the supported HTTP methods <see cref="T:Telerik.Web.UI.RadClientDataSource" /> can use with a data service.
	/// </summary>
	// Token: 0x0200010D RID: 269
	public enum ClientDataSourceHttpMethod
	{
		/// <summary>
		/// A POST request will be used
		/// </summary>
		// Token: 0x040002C8 RID: 712
		Post,
		/// <summary>
		/// A GET request will be used
		/// </summary>
		// Token: 0x040002C9 RID: 713
		Get,
		/// <summary>
		/// A Put request will be used
		/// </summary>
		// Token: 0x040002CA RID: 714
		Put,
		/// <summary>
		/// A Delete request will be used
		/// </summary>
		// Token: 0x040002CB RID: 715
		Delete
	}
}
