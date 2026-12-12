using System;
using System.Web.SessionState;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This is the default dialog handler class for Telerik dialogs. It requires Session State to be enabled
	/// </summary>
	// Token: 0x02001034 RID: 4148
	public class DialogHandler : DialogHandlerNoSession, IRequiresSessionState
	{
	}
}
