using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000705 RID: 1797
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WebPartCancelEventArgs : CancelEventArgs
	{
		// Token: 0x060057A8 RID: 22440 RVA: 0x001613AD File Offset: 0x001603AD
		public WebPartCancelEventArgs(WebPart webPart)
		{
			this._webPart = webPart;
		}

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x060057A9 RID: 22441 RVA: 0x001613BC File Offset: 0x001603BC
		// (set) Token: 0x060057AA RID: 22442 RVA: 0x001613C4 File Offset: 0x001603C4
		public WebPart WebPart
		{
			get
			{
				return this._webPart;
			}
			set
			{
				this._webPart = value;
			}
		}

		// Token: 0x04002FAD RID: 12205
		private WebPart _webPart;
	}
}
