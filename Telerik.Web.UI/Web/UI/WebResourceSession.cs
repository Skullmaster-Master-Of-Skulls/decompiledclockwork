using System;
using System.Web.SessionState;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This class should be used in the HTTP Handler declaration for Telerik.Web.UI.WebResource if you need access to the Session object
	/// </summary>
	// Token: 0x020011C7 RID: 4551
	public class WebResourceSession : WebResource, IRequiresSessionState
	{
	}
}
