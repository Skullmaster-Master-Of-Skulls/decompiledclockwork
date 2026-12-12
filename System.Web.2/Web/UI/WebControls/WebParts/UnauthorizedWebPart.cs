using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020006FF RID: 1791
	[ToolboxItem(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class UnauthorizedWebPart : ProxyWebPart
	{
		// Token: 0x0600576F RID: 22383 RVA: 0x00160E96 File Offset: 0x0015FE96
		public UnauthorizedWebPart(WebPart webPart)
			: base(webPart)
		{
		}

		// Token: 0x06005770 RID: 22384 RVA: 0x00160E9F File Offset: 0x0015FE9F
		public UnauthorizedWebPart(string originalID, string originalTypeName, string originalPath, string genericWebPartID)
			: base(originalID, originalTypeName, originalPath, genericWebPartID)
		{
		}
	}
}
