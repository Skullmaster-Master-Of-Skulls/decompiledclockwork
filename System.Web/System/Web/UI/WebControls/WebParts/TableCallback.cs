using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>References the method to call when retrieving table data from a provider.</summary>
	/// <param name="tableData">The data to retrieve from the provider.</param>
	// Token: 0x0200056C RID: 1388
	// (Invoke) Token: 0x06004674 RID: 18036
	public delegate void TableCallback(ICollection tableData);
}
