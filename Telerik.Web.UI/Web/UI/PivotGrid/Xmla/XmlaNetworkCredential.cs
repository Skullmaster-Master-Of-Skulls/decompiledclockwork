using System;
using System.Net;

namespace Telerik.Web.UI.PivotGrid.Xmla
{
	/// <summary>
	/// Provides credentials used for XMLA service calls.  
	/// </summary>
	// Token: 0x02000D9C RID: 3484
	public class XmlaNetworkCredential : NetworkCredential
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Xmla.XmlaNetworkCredential" /> class.
		/// </summary>
		// Token: 0x060081D9 RID: 33241 RVA: 0x001DA168 File Offset: 0x001D8368
		public XmlaNetworkCredential()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Xmla.XmlaNetworkCredential" /> class.
		/// </summary>
		/// <param name="username">The username.</param>
		/// <param name="password">The password.</param>
		// Token: 0x060081DA RID: 33242 RVA: 0x001DA170 File Offset: 0x001D8370
		public XmlaNetworkCredential(string username, string password)
			: base(username, password)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Xmla.XmlaNetworkCredential" /> class.
		/// </summary>
		/// <param name="username">The username.</param>
		/// <param name="password">The password.</param>
		/// <param name="domain">The domain.</param>
		// Token: 0x060081DB RID: 33243 RVA: 0x001DA17A File Offset: 0x001D837A
		public XmlaNetworkCredential(string username, string password, string domain)
			: base(username, password, domain)
		{
		}
	}
}
